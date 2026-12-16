using System.ComponentModel.DataAnnotations;
using PuntoVenta.Application.Abstractions;
using PuntoVenta.Application.Catalogos;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Repositories;

namespace PuntoVenta.Tests.Catalogos;

public sealed class ClienteServiceTests
{
    [Fact]
    public async Task GetAllAsync_maps_existing_clients()
    {
        var repository = new FakeClienteRepository();
        repository.Clientes.Add(new Cliente
        {
            Id = 3,
            Nombre = "Ana Pérez",
            CedulaORnc = "001-1234567-8",
            Telefono = "809-555-0101",
            Correo = "ana@example.com"
        });
        var service = new ClienteService(repository, new FakeUnitOfWork());

        var result = await service.GetAllAsync();

        var client = Assert.Single(result);
        Assert.Equal(3, client.Id);
        Assert.Equal("Ana Pérez", client.Nombre);
        Assert.Equal("001-1234567-8", client.CedulaORnc);
        Assert.Equal("809-555-0101", client.Telefono);
        Assert.Equal("ana@example.com", client.Correo);
    }

    [Fact]
    public async Task GetByIdAsync_returns_null_when_client_does_not_exist()
    {
        var service = new ClienteService(new FakeClienteRepository(), new FakeUnitOfWork());

        var result = await service.GetByIdAsync(99);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_adds_client_and_saves_once()
    {
        var repository = new FakeClienteRepository();
        var unitOfWork = new FakeUnitOfWork();
        var service = new ClienteService(repository, unitOfWork);

        var id = await service.CreateAsync(new ClienteFormModel
        {
            Nombre = "Ana Pérez",
            CedulaORnc = "001-1234567-8",
            Telefono = "809-555-0101",
            Correo = "ana@example.com"
        });

        var client = Assert.Single(repository.Clientes);
        Assert.Equal(1, id);
        Assert.Equal("Ana Pérez", client.Nombre);
        Assert.Equal("001-1234567-8", client.CedulaORnc);
        Assert.Equal("809-555-0101", client.Telefono);
        Assert.Equal("ana@example.com", client.Correo);
        Assert.Equal(1, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task UpdateAsync_changes_existing_client_and_saves_once()
    {
        var client = new Cliente
        {
            Id = 7,
            Nombre = "Nombre anterior",
            CedulaORnc = "000-0000000-0",
            Telefono = "800-000-0000",
            Correo = "old@example.com"
        };
        var repository = new FakeClienteRepository(client);
        var unitOfWork = new FakeUnitOfWork();
        var service = new ClienteService(repository, unitOfWork);

        var updated = await service.UpdateAsync(7, new ClienteFormModel
        {
            Nombre = "Ana Pérez",
            CedulaORnc = "001-1234567-8",
            Telefono = "809-555-0101",
            Correo = "ana@example.com"
        });

        Assert.True(updated);
        Assert.Equal("Ana Pérez", client.Nombre);
        Assert.Equal("001-1234567-8", client.CedulaORnc);
        Assert.Equal("809-555-0101", client.Telefono);
        Assert.Equal("ana@example.com", client.Correo);
        Assert.Equal(1, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task UpdateAsync_returns_false_and_does_not_save_when_client_is_missing()
    {
        var unitOfWork = new FakeUnitOfWork();
        var service = new ClienteService(new FakeClienteRepository(), unitOfWork);

        var updated = await service.UpdateAsync(99, new ClienteFormModel { Nombre = "Ana Pérez" });

        Assert.False(updated);
        Assert.Equal(0, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task DeleteAsync_blocks_clients_with_sales_without_mutating_storage()
    {
        var client = new Cliente { Id = 5, Nombre = "Ana Pérez" };
        var repository = new FakeClienteRepository(client) { HasSales = true };
        var unitOfWork = new FakeUnitOfWork();
        var service = new ClienteService(repository, unitOfWork);

        var result = await service.DeleteAsync(5);

        Assert.Equal(ClienteDeleteResult.HasSales, result);
        Assert.False(repository.WasRemoved);
        Assert.Same(client, Assert.Single(repository.Clientes));
        Assert.Equal(0, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task DeleteAsync_removes_client_without_sales_and_saves_once()
    {
        var client = new Cliente { Id = 5, Nombre = "Ana Pérez" };
        var repository = new FakeClienteRepository(client);
        var unitOfWork = new FakeUnitOfWork();
        var service = new ClienteService(repository, unitOfWork);

        var result = await service.DeleteAsync(5);

        Assert.Equal(ClienteDeleteResult.Deleted, result);
        Assert.True(repository.WasRemoved);
        Assert.Empty(repository.Clientes);
        Assert.Equal(1, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task DeleteAsync_returns_not_found_without_saving_when_client_is_missing()
    {
        var repository = new FakeClienteRepository();
        var unitOfWork = new FakeUnitOfWork();
        var service = new ClienteService(repository, unitOfWork);

        var result = await service.DeleteAsync(99);

        Assert.Equal(ClienteDeleteResult.NotFound, result);
        Assert.False(repository.WasRemoved);
        Assert.Equal(0, unitOfWork.SaveCount);
    }

    [Fact]
    public void FormModel_requires_name_with_a_spanish_message()
    {
        var results = Validate(new ClienteFormModel { Nombre = "" });

        Assert.Contains(results, result => result.ErrorMessage == "El nombre del cliente es obligatorio.");
    }

    [Fact]
    public void FormModel_rejects_name_over_the_database_limit_with_a_spanish_message()
    {
        var results = Validate(new ClienteFormModel { Nombre = new string('a', 151) });

        Assert.Contains(results, result => result.ErrorMessage == "El nombre no puede superar los 150 caracteres.");
    }

    [Fact]
    public void FormModel_accepts_name_at_the_database_limit()
    {
        var results = Validate(new ClienteFormModel { Nombre = new string('a', 150) });

        Assert.Empty(results);
    }

    [Fact]
    public void FormModel_rejects_optional_fields_over_database_limits_with_spanish_messages()
    {
        var results = Validate(new ClienteFormModel
        {
            Nombre = "Ana Pérez",
            CedulaORnc = new string('1', 21),
            Telefono = new string('2', 21),
            Correo = new string('a', 255) + "@example.com"
        });

        Assert.Contains(results, result => result.ErrorMessage == "La cédula o RNC no puede superar los 20 caracteres.");
        Assert.Contains(results, result => result.ErrorMessage == "El teléfono no puede superar los 20 caracteres.");
        Assert.Contains(results, result => result.ErrorMessage == "El correo no puede superar los 254 caracteres.");
    }

    [Fact]
    public void FormModel_rejects_invalid_email_with_a_spanish_message()
    {
        var results = Validate(new ClienteFormModel { Nombre = "Ana Pérez", Correo = "correo-invalido" });

        Assert.Contains(results, result => result.ErrorMessage == "El correo electrónico no tiene un formato válido.");
    }

    [Fact]
    public void FormModel_accepts_blank_optional_fields()
    {
        var results = Validate(new ClienteFormModel { Nombre = "Ana Pérez" });

        Assert.Empty(results);
    }

    private static List<ValidationResult> Validate(ClienteFormModel model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);
        return results;
    }

    private sealed class FakeClienteRepository(params Cliente[] clients) : IClienteRepository
    {
        public List<Cliente> Clientes { get; } = [.. clients];
        public bool HasSales { get; init; }
        public bool WasRemoved { get; private set; }

        public Task<IReadOnlyList<Cliente>> GetAllAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<Cliente>>(Clientes.AsReadOnly());

        public Task<Cliente?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
            Task.FromResult(Clientes.FirstOrDefault(client => client.Id == id));

        public Task<bool> HasSalesAsync(int clienteId, CancellationToken cancellationToken = default) =>
            Task.FromResult(HasSales);

        public Task AddAsync(Cliente cliente, CancellationToken cancellationToken = default)
        {
            cliente.Id = cliente.Id == 0 ? 1 : cliente.Id;
            Clientes.Add(cliente);
            return Task.CompletedTask;
        }

        public void Remove(Cliente cliente)
        {
            WasRemoved = true;
            Clientes.Remove(cliente);
        }
    }

    private sealed class FakeUnitOfWork : IUnitOfWork
    {
        public int SaveCount { get; private set; }

        public Task<IAppTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default) =>
            Task.FromException<IAppTransaction>(new NotSupportedException());

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveCount++;
            return Task.FromResult(1);
        }
    }
}
