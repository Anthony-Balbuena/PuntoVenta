using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using PuntoVenta.Application.Catalogos;
using PuntoVenta.Web.Controllers;

namespace PuntoVenta.Tests.Catalogos;

public sealed class ClientesControllerTests
{
    [Fact]
    public async Task Create_invalid_model_returns_view_without_persisting()
    {
        var service = new FakeClienteService();
        var controller = CreateController(service);
        controller.ModelState.AddModelError(nameof(ClienteFormModel.Nombre), "El nombre es obligatorio.");

        var result = await controller.Create(new ClienteFormModel());

        Assert.IsType<ViewResult>(result);
        Assert.False(service.CreateCalled);
    }

    [Fact]
    public async Task Create_valid_model_saves_and_redirects_to_index()
    {
        var service = new FakeClienteService();
        var controller = CreateController(service);
        var model = new ClienteFormModel { Nombre = "Ana Pérez", Correo = "ana@example.com" };

        var result = await controller.Create(model);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(ClientesController.Index), redirect.ActionName);
        Assert.True(service.CreateCalled);
        Assert.Same(model, service.CreatedModel);
    }

    [Fact]
    public async Task Details_returns_not_found_and_forwards_requested_id_when_client_does_not_exist()
    {
        var service = new FakeClienteService { Client = null };
        var controller = CreateController(service);

        var result = await controller.Details(99);

        Assert.IsType<NotFoundResult>(result);
        Assert.Equal(99, service.LastRequestedId);
    }

    [Fact]
    public async Task Edit_invalid_model_returns_view_without_updating()
    {
        var service = new FakeClienteService();
        var controller = CreateController(service);
        controller.ModelState.AddModelError(nameof(ClienteFormModel.Nombre), "El nombre es obligatorio.");
        var model = new ClienteFormModel { Id = 5, Nombre = "Ana Pérez" };

        var result = await controller.Edit(5, model);

        Assert.IsType<ViewResult>(result);
        Assert.False(service.UpdateCalled);
    }

    [Fact]
    public async Task Edit_returns_not_found_when_service_reports_missing_client()
    {
        var service = new FakeClienteService { UpdateResult = false };
        var controller = CreateController(service);
        var model = new ClienteFormModel { Id = 5, Nombre = "Ana Pérez" };

        var result = await controller.Edit(5, model);

        Assert.IsType<NotFoundResult>(result);
        Assert.True(service.UpdateCalled);
    }

    [Fact]
    public async Task DeleteConfirmed_with_sales_shows_clear_message_and_redirects()
    {
        var service = new FakeClienteService { DeleteResult = ClienteDeleteResult.HasSales };
        var controller = CreateController(service);

        var result = await controller.DeleteConfirmed(5);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(ClientesController.Index), redirect.ActionName);
        Assert.Equal(
            "No se puede eliminar el cliente porque ya aparece en una venta.",
            controller.TempData["Error"]);
        Assert.True(service.DeleteCalled);
    }

    private static ClientesController CreateController(FakeClienteService service)
    {
        var controller = new ClientesController(service)
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), new FakeTempDataProvider())
        };
        return controller;
    }

    private sealed class FakeClienteService : IClienteService
    {
        public ClienteFormModel? Client { get; init; } = new() { Id = 5, Nombre = "Ana Pérez" };
        public ClienteDeleteResult DeleteResult { get; init; } = ClienteDeleteResult.Deleted;
        public bool UpdateResult { get; init; } = true;
        public int? LastRequestedId { get; private set; }
        public bool CreateCalled { get; private set; }
        public bool UpdateCalled { get; private set; }
        public bool DeleteCalled { get; private set; }
        public ClienteFormModel? CreatedModel { get; private set; }

        public Task<IReadOnlyList<ClienteFormModel>> GetAllAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<ClienteFormModel>>([]);

        public Task<ClienteFormModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            LastRequestedId = id;
            return Task.FromResult(Client);
        }

        public Task<int> CreateAsync(ClienteFormModel model, CancellationToken cancellationToken = default)
        {
            CreateCalled = true;
            CreatedModel = model;
            return Task.FromResult(1);
        }

        public Task<bool> UpdateAsync(int id, ClienteFormModel model, CancellationToken cancellationToken = default)
        {
            UpdateCalled = true;
            return Task.FromResult(UpdateResult);
        }

        public Task<ClienteDeleteResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            DeleteCalled = true;
            return Task.FromResult(DeleteResult);
        }
    }

    private sealed class FakeTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();

        public void SaveTempData(HttpContext context, IDictionary<string, object> values)
        {
        }
    }
}
