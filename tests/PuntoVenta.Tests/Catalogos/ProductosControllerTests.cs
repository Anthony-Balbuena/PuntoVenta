using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using PuntoVenta.Application.Abstractions;
using PuntoVenta.Application.Catalogos;
using PuntoVenta.Web.Controllers;

namespace PuntoVenta.Tests.Catalogos;

public sealed class ProductosControllerTests
{
    [Fact]
    public async Task Index_forwards_name_search_and_returns_service_results()
    {
        var product = new ProductoFormModel
        {
            Id = 3,
            Nombre = "Arroz",
            Precio = 2.50m,
            Stock = 10,
            CategoriaId = 4,
            CategoriaNombre = "Abarrotes"
        };
        var service = new FakeProductoService { Products = [product] };
        var controller = CreateController(service, new FakeCategoriaService());

        var result = await controller.Index("arroz");

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal("arroz", service.SearchTerm);
        Assert.Same(product, Assert.Single(Assert.IsAssignableFrom<IReadOnlyList<ProductoFormModel>>(view.Model)));
    }

    [Fact]
    public async Task Create_invalid_model_returns_view_without_saving_and_repopulates_categories()
    {
        var service = new FakeProductoService();
        var controller = CreateController(service, new FakeCategoriaService());
        controller.ModelState.AddModelError(nameof(ProductoFormModel.Nombre), "El nombre es obligatorio.");

        var result = await controller.Create(new ProductoFormModel { CategoriaId = 1 });

        Assert.IsType<ViewResult>(result);
        Assert.False(service.CreateCalled);
        AssertCategoryOptions(controller);
    }

    [Fact]
    public async Task Create_rejects_category_that_does_not_exist_without_saving()
    {
        var service = new FakeProductoService();
        var controller = CreateController(service, new FakeCategoriaService());
        var model = new ProductoFormModel
        {
            Nombre = "Arroz",
            Precio = 2.50m,
            Stock = 10,
            CategoriaId = 99
        };

        var result = await controller.Create(model);

        Assert.IsType<ViewResult>(result);
        Assert.False(service.CreateCalled);
        Assert.Contains(controller.ModelState[nameof(ProductoFormModel.CategoriaId)]!.Errors,
            error => error.ErrorMessage == "La categoría seleccionada no existe.");
        AssertCategoryOptions(controller);
    }

    [Fact]
    public async Task Create_valid_product_saves_and_redirects_to_index()
    {
        var service = new FakeProductoService();
        var controller = CreateController(service, new FakeCategoriaService());
        var model = ValidModel();

        var result = await controller.Create(model);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(ProductosController.Index), redirect.ActionName);
        Assert.True(service.CreateCalled);
        Assert.Same(model, service.CreatedModel);
    }

    [Fact]
    public async Task Details_returns_not_found_when_product_is_missing()
    {
        var service = new FakeProductoService { Product = null };
        var controller = CreateController(service, new FakeCategoriaService());

        var result = await controller.Details(99);

        Assert.IsType<NotFoundResult>(result);
        Assert.Equal(99, service.LastRequestedId);
    }

    [Fact]
    public async Task Edit_rejects_route_id_mismatch_without_updating()
    {
        var service = new FakeProductoService();
        var controller = CreateController(service, new FakeCategoriaService());
        var model = ValidModel();
        model.Id = 6;

        var result = await controller.Edit(5, model);

        Assert.IsType<BadRequestResult>(result);
        Assert.False(service.UpdateCalled);
    }

    [Fact]
    public async Task Edit_rejects_missing_rowversion_without_updating()
    {
        var service = new FakeProductoService();
        var controller = CreateController(service, new FakeCategoriaService());
        var model = ValidModel();
        model.Id = 5;
        model.RowVersion = [];

        var result = await controller.Edit(5, model);

        Assert.IsType<ViewResult>(result);
        Assert.False(service.UpdateCalled);
        Assert.Contains(controller.ModelState[nameof(ProductoFormModel.RowVersion)]!.Errors,
            error => error.ErrorMessage == "No se recibió la versión original del producto; vuelva a cargarlo.");
        AssertCategoryOptions(controller);
    }

    [Fact]
    public async Task Edit_returns_validation_view_when_rowversion_binding_leaves_null()
    {
        var service = new FakeProductoService();
        var controller = CreateController(service, new FakeCategoriaService());
        controller.ModelState.AddModelError(nameof(ProductoFormModel.RowVersion), "El valor no es válido.");
        var model = ValidModel();
        model.Id = 5;
        model.RowVersion = null!;

        var result = await controller.Edit(5, model);

        Assert.IsType<ViewResult>(result);
        Assert.False(service.UpdateCalled);
        Assert.Contains(controller.ModelState[nameof(ProductoFormModel.RowVersion)]!.Errors,
            error => error.ErrorMessage == "No se recibió la versión original del producto; vuelva a cargarlo.");
        AssertCategoryOptions(controller);
    }

    [Fact]
    public async Task Edit_rejects_rowversion_with_wrong_length_without_updating()
    {
        var service = new FakeProductoService();
        var controller = CreateController(service, new FakeCategoriaService());
        var model = ValidModel();
        model.Id = 5;
        model.RowVersion = [1, 2, 3, 4, 5, 6, 7];

        var result = await controller.Edit(5, model);

        Assert.IsType<ViewResult>(result);
        Assert.False(service.UpdateCalled);
        Assert.Contains(controller.ModelState[nameof(ProductoFormModel.RowVersion)]!.Errors,
            error => error.ErrorMessage == "No se recibió la versión original del producto; vuelva a cargarlo.");
        AssertCategoryOptions(controller);
    }

    [Fact]
    public async Task Edit_handles_concurrency_conflict_and_repopulates_categories()
    {
        var service = new FakeProductoService { ThrowConcurrency = true };
        var controller = CreateController(service, new FakeCategoriaService());
        var model = ValidModel();
        model.Id = 5;

        var result = await controller.Edit(5, model);

        Assert.IsType<ViewResult>(result);
        Assert.True(service.UpdateCalled);
        Assert.Contains(controller.ModelState[string.Empty]!.Errors,
            error => error.ErrorMessage == "El producto fue modificado por otra operación. Recargue la página y revise los cambios antes de guardar nuevamente.");
        AssertCategoryOptions(controller);
    }

    [Fact]
    public async Task DeleteConfirmed_with_sales_shows_clear_message_and_redirects()
    {
        var service = new FakeProductoService { DeleteResult = ProductoDeleteResult.HasSales };
        var controller = CreateController(service, new FakeCategoriaService());

        var result = await controller.DeleteConfirmed(5);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(ProductosController.Index), redirect.ActionName);
        Assert.Equal(
            "No se puede eliminar el producto porque ya aparece en una venta.",
            controller.TempData["Error"]);
        Assert.True(service.DeleteCalled);
    }

    private static ProductoFormModel ValidModel() => new()
    {
        Id = 5,
        Nombre = "Arroz",
        Precio = 2.50m,
        Stock = 10,
        CategoriaId = 1,
        RowVersion = [1, 2, 3, 4, 5, 6, 7, 8]
    };

    private static void AssertCategoryOptions(ProductosController controller)
    {
        var options = Assert.IsAssignableFrom<IEnumerable<SelectListItem>>(controller.ViewData["Categorias"]);
        Assert.Contains(options, option => option.Value == "1" && option.Text == "Abarrotes");
    }

    private static ProductosController CreateController(
        FakeProductoService productoService,
        FakeCategoriaService categoriaService)
    {
        var controller = new ProductosController(productoService, categoriaService)
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), new FakeTempDataProvider())
        };
        return controller;
    }

    private sealed class FakeProductoService : IProductoService
    {
        public IReadOnlyList<ProductoFormModel> Products { get; init; } = [];
        public ProductoFormModel? Product { get; init; } = ValidModel();
        public ProductoDeleteResult DeleteResult { get; init; } = ProductoDeleteResult.Deleted;
        public bool ThrowConcurrency { get; init; }
        public bool CreateCalled { get; private set; }
        public bool UpdateCalled { get; private set; }
        public bool DeleteCalled { get; private set; }
        public string? SearchTerm { get; private set; }
        public int? LastRequestedId { get; private set; }
        public ProductoFormModel? CreatedModel { get; private set; }

        public Task<IReadOnlyList<ProductoFormModel>> GetAllAsync(
            string? searchTerm = null,
            CancellationToken cancellationToken = default)
        {
            SearchTerm = searchTerm;
            return Task.FromResult(Products);
        }

        public Task<ProductoFormModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            LastRequestedId = id;
            return Task.FromResult(Product);
        }

        public Task<int> CreateAsync(ProductoFormModel model, CancellationToken cancellationToken = default)
        {
            CreateCalled = true;
            CreatedModel = model;
            return Task.FromResult(1);
        }

        public Task<bool> UpdateAsync(int id, ProductoFormModel model, CancellationToken cancellationToken = default)
        {
            UpdateCalled = true;
            if (ThrowConcurrency)
            {
                throw new ConflictoConcurrenciaException("conflict", new InvalidOperationException());
            }

            return Task.FromResult(true);
        }

        public Task<ProductoDeleteResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            DeleteCalled = true;
            return Task.FromResult(DeleteResult);
        }
    }

    private sealed class FakeCategoriaService : ICategoriaService
    {
        public IReadOnlyList<CategoriaFormModel> Categories { get; init; } =
            [new CategoriaFormModel { Id = 1, Nombre = "Abarrotes" }];

        public Task<IReadOnlyList<CategoriaFormModel>> GetAllAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(Categories);

        public Task<CategoriaFormModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
            Task.FromResult(Categories.FirstOrDefault(category => category.Id == id));

        public Task<int> CreateAsync(CategoriaFormModel model, CancellationToken cancellationToken = default) =>
            Task.FromResult(1);

        public Task<bool> UpdateAsync(int id, CategoriaFormModel model, CancellationToken cancellationToken = default) =>
            Task.FromResult(true);

        public Task<CategoriaDeleteResult> DeleteAsync(int id, CancellationToken cancellationToken = default) =>
            Task.FromResult(CategoriaDeleteResult.Deleted);
    }

    private sealed class FakeTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();

        public void SaveTempData(HttpContext context, IDictionary<string, object> values)
        {
        }
    }
}
