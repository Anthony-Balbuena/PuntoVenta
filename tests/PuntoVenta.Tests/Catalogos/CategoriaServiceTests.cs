using System.ComponentModel.DataAnnotations;
using PuntoVenta.Application.Abstractions;
using PuntoVenta.Application.Catalogos;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Repositories;

namespace PuntoVenta.Tests.Catalogos;

public sealed class CategoriaServiceTests
{
    [Fact]
    public async Task GetAllAsync_maps_existing_categories()
    {
        var repository = new FakeCategoriaRepository();
        repository.Categorias.Add(new Categoria { Id = 3, Nombre = "Abarrotes", Descripcion = "Productos básicos" });
        var service = new CategoriaService(repository, new FakeUnitOfWork());

        var result = await service.GetAllAsync();

        var category = Assert.Single(result);
        Assert.Equal(3, category.Id);
        Assert.Equal("Abarrotes", category.Nombre);
        Assert.Equal("Productos básicos", category.Descripcion);
    }

    [Fact]
    public async Task GetByIdAsync_returns_null_when_category_does_not_exist()
    {
        var service = new CategoriaService(new FakeCategoriaRepository(), new FakeUnitOfWork());

        var result = await service.GetByIdAsync(99);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_adds_category_and_saves_once()
    {
        var repository = new FakeCategoriaRepository();
        var unitOfWork = new FakeUnitOfWork();
        var service = new CategoriaService(repository, unitOfWork);

        var id = await service.CreateAsync(new CategoriaFormModel
        {
            Nombre = "Bebidas",
            Descripcion = "Bebidas frías y calientes"
        });

        var category = Assert.Single(repository.Categorias);
        Assert.Equal(1, id);
        Assert.Equal("Bebidas", category.Nombre);
        Assert.Equal("Bebidas frías y calientes", category.Descripcion);
        Assert.Equal(1, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task UpdateAsync_changes_existing_category_and_saves_once()
    {
        var category = new Categoria { Id = 7, Nombre = "Antes", Descripcion = "Descripción anterior" };
        var repository = new FakeCategoriaRepository(category);
        var unitOfWork = new FakeUnitOfWork();
        var service = new CategoriaService(repository, unitOfWork);

        var updated = await service.UpdateAsync(7, new CategoriaFormModel
        {
            Nombre = "Después",
            Descripcion = "Descripción nueva"
        });

        Assert.True(updated);
        Assert.Equal("Después", category.Nombre);
        Assert.Equal("Descripción nueva", category.Descripcion);
        Assert.Equal(1, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task UpdateAsync_returns_false_and_does_not_save_when_category_is_missing()
    {
        var unitOfWork = new FakeUnitOfWork();
        var service = new CategoriaService(new FakeCategoriaRepository(), unitOfWork);

        var updated = await service.UpdateAsync(99, new CategoriaFormModel { Nombre = "Bebidas" });

        Assert.False(updated);
        Assert.Equal(0, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task DeleteAsync_blocks_categories_with_products_without_mutating_storage()
    {
        var category = new Categoria { Id = 5, Nombre = "Abarrotes" };
        var repository = new FakeCategoriaRepository(category) { HasProducts = true };
        var unitOfWork = new FakeUnitOfWork();
        var service = new CategoriaService(repository, unitOfWork);

        var result = await service.DeleteAsync(5);

        Assert.Equal(CategoriaDeleteResult.HasProducts, result);
        Assert.False(repository.WasRemoved);
        Assert.Same(category, Assert.Single(repository.Categorias));
        Assert.Equal(0, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task DeleteAsync_removes_unreferenced_category_and_saves_once()
    {
        var category = new Categoria { Id = 5, Nombre = "Temporal" };
        var repository = new FakeCategoriaRepository(category);
        var unitOfWork = new FakeUnitOfWork();
        var service = new CategoriaService(repository, unitOfWork);

        var result = await service.DeleteAsync(5);

        Assert.Equal(CategoriaDeleteResult.Deleted, result);
        Assert.True(repository.WasRemoved);
        Assert.Empty(repository.Categorias);
        Assert.Equal(1, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task DeleteAsync_returns_not_found_without_saving_when_category_is_missing()
    {
        var repository = new FakeCategoriaRepository();
        var unitOfWork = new FakeUnitOfWork();
        var service = new CategoriaService(repository, unitOfWork);

        var result = await service.DeleteAsync(99);

        Assert.Equal(CategoriaDeleteResult.NotFound, result);
        Assert.False(repository.WasRemoved);
        Assert.Equal(0, unitOfWork.SaveCount);
    }

    [Fact]
    public void FormModel_requires_name_with_a_spanish_message()
    {
        var model = new CategoriaFormModel { Nombre = "" };
        var validationResults = new List<ValidationResult>();

        var valid = Validator.TryValidateObject(
            model,
            new ValidationContext(model),
            validationResults,
            validateAllProperties: true);

        Assert.False(valid);
        Assert.Contains(validationResults, result => result.ErrorMessage == "El nombre de la categoría es obligatorio.");
    }

    [Fact]
    public void FormModel_rejects_name_longer_than_database_limit_with_a_spanish_message()
    {
        var model = new CategoriaFormModel { Nombre = new string('a', 101) };
        var validationResults = new List<ValidationResult>();

        var valid = Validator.TryValidateObject(
            model,
            new ValidationContext(model),
            validationResults,
            validateAllProperties: true);

        Assert.False(valid);
        Assert.Contains(validationResults, result =>
            result.ErrorMessage == "El nombre no puede superar los 100 caracteres.");
    }

    [Fact]
    public void FormModel_accepts_name_at_the_100_character_limit()
    {
        var model = new CategoriaFormModel { Nombre = new string('a', 100) };
        var validationResults = new List<ValidationResult>();

        var valid = Validator.TryValidateObject(
            model,
            new ValidationContext(model),
            validationResults,
            validateAllProperties: true);

        Assert.True(valid);
        Assert.Empty(validationResults);
    }

    private sealed class FakeCategoriaRepository(params Categoria[] categories) : ICategoriaRepository
    {
        public List<Categoria> Categorias { get; } = [.. categories];
        public bool HasProducts { get; init; }
        public bool WasRemoved { get; private set; }

        public Task<IReadOnlyList<Categoria>> GetAllAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<Categoria>>(Categorias.AsReadOnly());

        public Task<Categoria?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
            Task.FromResult(Categorias.FirstOrDefault(category => category.Id == id));

        public Task<bool> HasProductsAsync(int categoriaId, CancellationToken cancellationToken = default) =>
            Task.FromResult(HasProducts);

        public Task AddAsync(Categoria categoria, CancellationToken cancellationToken = default)
        {
            categoria.Id = categoria.Id == 0 ? 1 : categoria.Id;
            Categorias.Add(categoria);
            return Task.CompletedTask;
        }

        public void Remove(Categoria categoria)
        {
            WasRemoved = true;
            Categorias.Remove(categoria);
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
