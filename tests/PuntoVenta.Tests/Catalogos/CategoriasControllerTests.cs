using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using PuntoVenta.Application.Catalogos;
using PuntoVenta.Web.Controllers;

namespace PuntoVenta.Tests.Catalogos;

public sealed class CategoriasControllerTests
{
    [Fact]
    public async Task Delete_when_category_has_products_shows_clear_error_and_redirects_to_list()
    {
        var controller = new CategoriasController(new FakeCategoriaService(CategoriaDeleteResult.HasProducts))
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), new FakeTempDataProvider())
        };

        var result = await controller.DeleteConfirmed(5, CancellationToken.None);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(CategoriasController.Index), redirect.ActionName);
        Assert.Equal(
            "No se puede eliminar la categoría porque tiene productos asociados.",
            controller.TempData["ErrorMessage"]);
        Assert.Null(controller.TempData["SuccessMessage"]);
    }

    [Fact]
    public async Task Create_with_invalid_model_returns_form_without_persisting()
    {
        var service = new FakeCategoriaService(CategoriaDeleteResult.Deleted);
        var controller = new CategoriasController(service);
        controller.ModelState.AddModelError(nameof(CategoriaFormModel.Nombre), "Nombre requerido.");

        var result = await controller.Create(new CategoriaFormModel(), CancellationToken.None);

        Assert.IsType<ViewResult>(result);
        Assert.Equal(0, service.CreateCount);
    }

    [Fact]
    public async Task Edit_with_invalid_model_returns_form_without_persisting()
    {
        var service = new FakeCategoriaService(CategoriaDeleteResult.Deleted);
        var controller = new CategoriasController(service);
        controller.ModelState.AddModelError(nameof(CategoriaFormModel.Nombre), "Nombre requerido.");

        var result = await controller.Edit(5, new CategoriaFormModel { Id = 5 }, CancellationToken.None);

        Assert.IsType<ViewResult>(result);
        Assert.Equal(0, service.UpdateCount);
    }

    private sealed class FakeCategoriaService(CategoriaDeleteResult deleteResult) : ICategoriaService
    {
        public int CreateCount { get; private set; }
        public int UpdateCount { get; private set; }
        public Task<IReadOnlyList<CategoriaFormModel>> GetAllAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<CategoriaFormModel>>([]);

        public Task<CategoriaFormModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
            Task.FromResult<CategoriaFormModel?>(null);

        public Task<int> CreateAsync(CategoriaFormModel model, CancellationToken cancellationToken = default)
        {
            CreateCount++;
            return Task.FromResult(1);
        }

        public Task<bool> UpdateAsync(int id, CategoriaFormModel model, CancellationToken cancellationToken = default)
        {
            UpdateCount++;
            return Task.FromResult(true);
        }

        public Task<CategoriaDeleteResult> DeleteAsync(int id, CancellationToken cancellationToken = default) =>
            Task.FromResult(deleteResult);
    }

    private sealed class FakeTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();

        public void SaveTempData(HttpContext context, IDictionary<string, object> values)
        {
        }
    }
}
