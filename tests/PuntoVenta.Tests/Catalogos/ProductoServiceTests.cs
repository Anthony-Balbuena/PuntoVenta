using System.ComponentModel.DataAnnotations;
using PuntoVenta.Application.Abstractions;
using PuntoVenta.Application.Catalogos;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Repositories;

namespace PuntoVenta.Tests.Catalogos;

public sealed class ProductoServiceTests
{
    [Fact]
    public async Task GetAllAsync_maps_products_and_forwards_name_search()
    {
        var product = new Producto
        {
            Id = 3,
            Nombre = "Arroz",
            Precio = 2.50m,
            Stock = 10,
            CategoriaId = 4,
            Categoria = new Categoria { Id = 4, Nombre = "Abarrotes" },
            RowVersion = [1, 2, 3]
        };
        var repository = new FakeProductoRepository(product);
        var service = new ProductoService(repository, new FakeUnitOfWork());

        var result = await service.GetAllAsync("arroz");

        var item = Assert.Single(result);
        Assert.Equal("arroz", repository.SearchTerm);
        Assert.Equal(3, item.Id);
        Assert.Equal("Arroz", item.Nombre);
        Assert.Equal(2.50m, item.Precio);
        Assert.Equal(10, item.Stock);
        Assert.Equal(4, item.CategoriaId);
        Assert.Equal("Abarrotes", item.CategoriaNombre);
    }

    [Fact]
    public async Task GetByIdAsync_returns_null_when_product_does_not_exist()
    {
        var service = new ProductoService(new FakeProductoRepository(), new FakeUnitOfWork());

        var result = await service.GetByIdAsync(99);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_adds_product_and_saves_once()
    {
        var repository = new FakeProductoRepository();
        var unitOfWork = new FakeUnitOfWork();
        var service = new ProductoService(repository, unitOfWork);

        var id = await service.CreateAsync(new ProductoFormModel
        {
            Nombre = "Arroz",
            Precio = 2.50m,
            Stock = 10,
            CategoriaId = 4
        });

        var product = Assert.Single(repository.Productos);
        Assert.Equal(1, id);
        Assert.Equal("Arroz", product.Nombre);
        Assert.Equal(2.50m, product.Precio);
        Assert.Equal(10, product.Stock);
        Assert.Equal(4, product.CategoriaId);
        Assert.Equal(1, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task UpdateAsync_updates_tracked_product_and_sets_original_rowversion()
    {
        byte[] originalRowVersion = [1, 2, 3, 4, 5, 6, 7, 8];
        var product = new Producto
        {
            Id = 7,
            Nombre = "Nombre anterior",
            Precio = 1m,
            Stock = 2,
            CategoriaId = 3,
            RowVersion = [4, 5, 6]
        };
        var repository = new FakeProductoRepository(product);
        var unitOfWork = new FakeUnitOfWork();
        var service = new ProductoService(repository, unitOfWork);

        var updated = await service.UpdateAsync(7, new ProductoFormModel
        {
            Id = 7,
            Nombre = "Arroz",
            Precio = 2.50m,
            Stock = 10,
            CategoriaId = 4,
            RowVersion = originalRowVersion
        });

        Assert.True(updated);
        Assert.Equal("Arroz", product.Nombre);
        Assert.Equal(2.50m, product.Precio);
        Assert.Equal(10, product.Stock);
        Assert.Equal(4, product.CategoriaId);
        Assert.Equal(originalRowVersion, repository.OriginalRowVersion);
        Assert.Equal(1, unitOfWork.SaveCount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    public async Task UpdateAsync_rejects_rowversion_with_wrong_length_before_mutating(int rowVersionLength)
    {
        var product = new Producto { Id = 7, Nombre = "Nombre anterior", CategoriaId = 3 };
        var repository = new FakeProductoRepository(product);
        var unitOfWork = new FakeUnitOfWork();
        var service = new ProductoService(repository, unitOfWork);
        var model = new ProductoFormModel
        {
            Id = 7,
            Nombre = "Arroz",
            Precio = 2.50m,
            Stock = 10,
            CategoriaId = 4,
            RowVersion = new byte[rowVersionLength]
        };

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => service.UpdateAsync(7, model));

        Assert.Equal(nameof(model.RowVersion), exception.ParamName);
        Assert.Equal("Nombre anterior", product.Nombre);
        Assert.Null(repository.OriginalRowVersion);
        Assert.Equal(0, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task UpdateAsync_rejects_null_rowversion_before_mutating()
    {
        var product = new Producto { Id = 7, Nombre = "Nombre anterior", CategoriaId = 3 };
        var repository = new FakeProductoRepository(product);
        var unitOfWork = new FakeUnitOfWork();
        var service = new ProductoService(repository, unitOfWork);
        var model = new ProductoFormModel
        {
            Id = 7,
            Nombre = "Arroz",
            CategoriaId = 4,
            RowVersion = null!
        };

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => service.UpdateAsync(7, model));

        Assert.Equal(nameof(model.RowVersion), exception.ParamName);
        Assert.Equal("Nombre anterior", product.Nombre);
        Assert.Null(repository.OriginalRowVersion);
        Assert.Equal(0, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task UpdateAsync_returns_false_without_saving_when_product_is_missing()
    {
        var repository = new FakeProductoRepository();
        var unitOfWork = new FakeUnitOfWork();
        var service = new ProductoService(repository, unitOfWork);

        var updated = await service.UpdateAsync(99, new ProductoFormModel
        {
            Id = 99,
            Nombre = "Arroz",
            CategoriaId = 1,
            RowVersion = [1]
        });

        Assert.False(updated);
        Assert.Null(repository.OriginalRowVersion);
        Assert.Equal(0, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task DeleteAsync_blocks_products_with_sales_without_mutating_storage()
    {
        var product = new Producto { Id = 5, Nombre = "Arroz", CategoriaId = 1 };
        var repository = new FakeProductoRepository(product) { HasSales = true };
        var unitOfWork = new FakeUnitOfWork();
        var service = new ProductoService(repository, unitOfWork);

        var result = await service.DeleteAsync(5);

        Assert.Equal(ProductoDeleteResult.HasSales, result);
        Assert.False(repository.WasRemoved);
        Assert.Same(product, Assert.Single(repository.Productos));
        Assert.Equal(0, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task DeleteAsync_removes_product_without_sales_and_saves_once()
    {
        var product = new Producto { Id = 5, Nombre = "Temporal", CategoriaId = 1 };
        var repository = new FakeProductoRepository(product);
        var unitOfWork = new FakeUnitOfWork();
        var service = new ProductoService(repository, unitOfWork);

        var result = await service.DeleteAsync(5);

        Assert.Equal(ProductoDeleteResult.Deleted, result);
        Assert.True(repository.WasRemoved);
        Assert.Empty(repository.Productos);
        Assert.Equal(1, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task DeleteAsync_returns_not_found_without_saving_when_product_is_missing()
    {
        var repository = new FakeProductoRepository();
        var unitOfWork = new FakeUnitOfWork();
        var service = new ProductoService(repository, unitOfWork);

        var result = await service.DeleteAsync(99);

        Assert.Equal(ProductoDeleteResult.NotFound, result);
        Assert.False(repository.WasRemoved);
        Assert.Equal(0, unitOfWork.SaveCount);
    }

    [Fact]
    public void FormModel_requires_name_with_a_spanish_message()
    {
        var results = Validate(new ProductoFormModel { Nombre = "" });

        Assert.Contains(results, result => result.ErrorMessage == "El nombre del producto es obligatorio.");
    }

    [Fact]
    public void FormModel_rejects_name_over_the_database_limit_with_a_spanish_message()
    {
        var results = Validate(new ProductoFormModel { Nombre = new string('a', 151) });

        Assert.Contains(results, result => result.ErrorMessage == "El nombre no puede superar los 150 caracteres.");
    }

    [Fact]
    public void FormModel_accepts_name_at_the_database_limit()
    {
        var results = Validate(new ProductoFormModel { Nombre = new string('a', 150), CategoriaId = 1 });

        Assert.Empty(results);
    }

    [Fact]
    public void FormModel_rejects_price_with_more_than_two_decimal_places_with_a_spanish_message()
    {
        var results = Validate(new ProductoFormModel
        {
            Nombre = "Arroz",
            Precio = 1.001m,
            CategoriaId = 1
        });

        Assert.Contains(results, result => result.ErrorMessage == "El precio admite un máximo de dos decimales.");
    }

    [Fact]
    public void FormModel_rejects_negative_price_with_a_spanish_message()
    {
        var results = Validate(new ProductoFormModel { Nombre = "Arroz", Precio = -0.01m, CategoriaId = 1 });

        Assert.Contains(results, result => result.ErrorMessage == "El precio debe ser cero o mayor y no superar el máximo permitido.");
    }

    [Fact]
    public void FormModel_rejects_price_over_database_precision()
    {
        var results = Validate(new ProductoFormModel
        {
            Nombre = "Arroz",
            Precio = 10000000000000000m,
            CategoriaId = 1
        });

        Assert.Contains(results, result => result.ErrorMessage == "El precio debe ser cero o mayor y no superar el máximo permitido.");
    }

    [Fact]
    public void FormModel_rejects_negative_stock_with_a_spanish_message()
    {
        var results = Validate(new ProductoFormModel { Nombre = "Arroz", Stock = -1, CategoriaId = 1 });

        Assert.Contains(results, result => result.ErrorMessage == "El stock no puede ser negativo.");
    }

    [Fact]
    public void FormModel_requires_a_selected_category_with_a_spanish_message()
    {
        var results = Validate(new ProductoFormModel { Nombre = "Arroz", CategoriaId = 0 });

        Assert.Contains(results, result => result.ErrorMessage == "Seleccione una categoría válida.");
    }

    private static List<ValidationResult> Validate(ProductoFormModel model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);
        return results;
    }

    private sealed class FakeProductoRepository(params Producto[] products) : IProductoRepository
    {
        public List<Producto> Productos { get; } = [.. products];
        public string? SearchTerm { get; private set; }
        public bool HasSales { get; init; }
        public bool WasRemoved { get; private set; }
        public byte[]? OriginalRowVersion { get; private set; }

        public Task<IReadOnlyList<Producto>> GetAllAsync(
            string? searchTerm,
            CancellationToken cancellationToken = default)
        {
            SearchTerm = searchTerm;
            return Task.FromResult<IReadOnlyList<Producto>>(Productos.AsReadOnly());
        }

        public Task<Producto?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
            Task.FromResult(Productos.FirstOrDefault(product => product.Id == id));

        public Task<IReadOnlyList<Producto>> GetByIdsAsync(
            IReadOnlyCollection<int> ids,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<Producto>>(Productos.Where(product => ids.Contains(product.Id)).ToArray());

        public Task<bool> HasSalesAsync(int productoId, CancellationToken cancellationToken = default) =>
            Task.FromResult(HasSales);

        public void SetOriginalRowVersion(Producto producto, byte[] originalRowVersion) =>
            OriginalRowVersion = originalRowVersion.ToArray();

        public Task AddAsync(Producto producto, CancellationToken cancellationToken = default)
        {
            producto.Id = producto.Id == 0 ? 1 : producto.Id;
            Productos.Add(producto);
            return Task.CompletedTask;
        }

        public void Remove(Producto producto)
        {
            WasRemoved = true;
            Productos.Remove(producto);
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
