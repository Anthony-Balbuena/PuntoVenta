using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using PuntoVenta.Application.Catalogos;
using PuntoVenta.Application.Ventas;
using PuntoVenta.Web.Controllers;
using Xunit;

namespace PuntoVenta.Tests.Ventas;

public sealed class VentasControllerTests
{
    [Fact]
    public async Task Create_get_carga_clientes_productos_y_una_linea_inicial()
    {
        var fixture = CreateFixture();

        var result = await fixture.Controller.Create();

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<VentaFormModel>(view.Model);
        Assert.Single(model.Detalles);
        Assert.Contains(
            Assert.IsAssignableFrom<IEnumerable<SelectListItem>>(fixture.Controller.ViewData["Clientes"]),
            option => option.Value == "2" && option.Text == "Cliente Uno");
        Assert.Equal("Arroz", Assert.Single(
            Assert.IsAssignableFrom<IReadOnlyList<ProductoFormModel>>(fixture.Controller.ViewData["Productos"])).Nombre);
        Assert.Equal(1, fixture.Clientes.GetAllCalls);
        Assert.Equal(1, fixture.Productos.GetAllCalls);
    }

    [Fact]
    public async Task Create_post_con_modelstate_invalido_no_confirma_y_recarga_opciones()
    {
        var fixture = CreateFixture();
        fixture.Controller.ModelState.AddModelError("Detalles[0].Cantidad", "La cantidad no es válida.");
        var model = ValidModel();

        var result = await fixture.Controller.Create(model);

        Assert.IsType<ViewResult>(result);
        Assert.False(fixture.Ventas.ConfirmCalled);
        AssertOptionsWereRepopulated(fixture);
    }

    [Fact]
    public async Task Create_post_cuando_application_rechaza_stock_muestra_error_y_recarga_opciones()
    {
        var fixture = CreateFixture();
        fixture.Ventas.Result = VentaCreacionResultado.Rechazada(
            "Detalles",
            "Stock insuficiente para Arroz. Disponible: 1.");
        var model = ValidModel();

        var result = await fixture.Controller.Create(model);

        Assert.IsType<ViewResult>(result);
        Assert.True(fixture.Ventas.ConfirmCalled);
        Assert.Same(model, fixture.Ventas.Model);
        Assert.Contains(
            fixture.Controller.ModelState[nameof(VentaFormModel.Detalles)]!.Errors,
            error => error.ErrorMessage == "Stock insuficiente para Arroz. Disponible: 1.");
        AssertOptionsWereRepopulated(fixture);
    }

    [Fact]
    public async Task Create_post_confirmada_redirige_al_detalle_de_la_venta()
    {
        var fixture = CreateFixture();
        fixture.Ventas.Result = VentaCreacionResultado.Confirmada(321);
        var model = ValidModel();

        var result = await fixture.Controller.Create(model);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Details", redirect.ActionName);
        Assert.Equal(321, redirect.RouteValues!["id"]);
        Assert.Same(model, fixture.Ventas.Model);
        Assert.True(fixture.Ventas.ConfirmCalled);
    }

    [Fact]
    public async Task Index_get_devuelve_ventas_del_servicio()
    {
        var fixture = CreateFixture();
        fixture.Ventas.Resumen = [new VentaResumenModel { Id = 321, NumeroFactura = "FAC-000321" }];

        var result = await fixture.Controller.Index();

        var view = Assert.IsType<ViewResult>(result);
        Assert.Same(fixture.Ventas.Resumen, view.Model);
        Assert.True(fixture.Ventas.ListCalled);
    }

    [Fact]
    public async Task Details_get_devuelve_detalle_de_venta_existente()
    {
        var fixture = CreateFixture();
        fixture.Ventas.Detalle = new VentaDetalleModel { Id = 321, NumeroFactura = "FAC-000321" };

        var result = await fixture.Controller.Details(321);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Same(fixture.Ventas.Detalle, view.Model);
        Assert.Equal(321, fixture.Ventas.RequestedId);
        Assert.Null(view.ViewName);
    }

    [Fact]
    public async Task Details_get_devuelve_404_si_la_venta_no_existe()
    {
        var fixture = CreateFixture();

        var result = await fixture.Controller.Details(404);

        Assert.IsType<NotFoundResult>(result);
        Assert.Equal(404, fixture.Ventas.RequestedId);
    }

    [Fact]
    public async Task Invoice_get_devuelve_la_vista_imprimible_de_la_factura()
    {
        var fixture = CreateFixture();
        fixture.Ventas.Detalle = new VentaDetalleModel { Id = 321, NumeroFactura = "FAC-000321" };

        var result = await fixture.Controller.Invoice(321);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Equal("Invoice", view.ViewName);
        Assert.Same(fixture.Ventas.Detalle, view.Model);
        Assert.Equal(321, fixture.Ventas.RequestedId);
    }

    [Fact]
    public async Task Invoice_get_devuelve_404_si_la_venta_no_existe()
    {
        var fixture = CreateFixture();

        var result = await fixture.Controller.Invoice(404);

        Assert.IsType<NotFoundResult>(result);
        Assert.Equal(404, fixture.Ventas.RequestedId);
    }

    private static VentaFormModel ValidModel() => new()
    {
        ClienteId = 2,
        Detalles = [new VentaLineaFormModel { ProductoId = 3, Cantidad = 2 }]
    };

    private static void AssertOptionsWereRepopulated(Fixture fixture)
    {
        Assert.Contains(
            Assert.IsAssignableFrom<IEnumerable<SelectListItem>>(fixture.Controller.ViewData["Clientes"]),
            option => option.Value == "2");
        Assert.Contains(
            Assert.IsAssignableFrom<IReadOnlyList<ProductoFormModel>>(fixture.Controller.ViewData["Productos"]),
            product => product.Id == 3);
        Assert.Equal(1, fixture.Clientes.GetAllCalls);
        Assert.Equal(1, fixture.Productos.GetAllCalls);
    }

    private static Fixture CreateFixture()
    {
        var ventas = new FakeVentaService();
        var clientes = new FakeClienteService();
        var productos = new FakeProductoService();
        var controller = new VentasController(ventas, clientes, productos)
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), new FakeTempDataProvider())
        };

        return new Fixture(controller, ventas, clientes, productos);
    }

    private sealed record Fixture(
        VentasController Controller,
        FakeVentaService Ventas,
        FakeClienteService Clientes,
        FakeProductoService Productos);

    private sealed class FakeVentaService : IVentaService
    {
        public VentaCreacionResultado Result { get; set; } = VentaCreacionResultado.Confirmada(1);
        public bool ConfirmCalled { get; private set; }
        public VentaFormModel? Model { get; private set; }
        public IReadOnlyList<VentaResumenModel> Resumen { get; set; } = [];
        public VentaDetalleModel? Detalle { get; set; }
        public bool ListCalled { get; private set; }
        public int? RequestedId { get; private set; }

        public Task<IReadOnlyList<VentaResumenModel>> ListarAsync(
            CancellationToken cancellationToken = default)
        {
            ListCalled = true;
            return Task.FromResult(Resumen);
        }

        public Task<VentaDetalleModel?> ObtenerDetalleAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            RequestedId = id;
            return Task.FromResult(Detalle);
        }

        public Task<VentaCreacionResultado> ConfirmarAsync(
            VentaFormModel model,
            CancellationToken cancellationToken = default)
        {
            ConfirmCalled = true;
            Model = model;
            return Task.FromResult(Result);
        }
    }

    private sealed class FakeClienteService : IClienteService
    {
        public int GetAllCalls { get; private set; }
        private static readonly IReadOnlyList<ClienteFormModel> Clientes =
            [new ClienteFormModel { Id = 2, Nombre = "Cliente Uno" }];

        public Task<IReadOnlyList<ClienteFormModel>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            GetAllCalls++;
            return Task.FromResult(Clientes);
        }

        public Task<ClienteFormModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
            Task.FromResult<ClienteFormModel?>(Clientes.FirstOrDefault(cliente => cliente.Id == id));

        public Task<int> CreateAsync(ClienteFormModel model, CancellationToken cancellationToken = default) =>
            Task.FromResult(1);

        public Task<bool> UpdateAsync(int id, ClienteFormModel model, CancellationToken cancellationToken = default) =>
            Task.FromResult(true);

        public Task<ClienteDeleteResult> DeleteAsync(int id, CancellationToken cancellationToken = default) =>
            Task.FromResult(ClienteDeleteResult.Deleted);
    }

    private sealed class FakeProductoService : IProductoService
    {
        public int GetAllCalls { get; private set; }
        private static readonly IReadOnlyList<ProductoFormModel> Productos =
            [new ProductoFormModel { Id = 3, Nombre = "Arroz", Precio = 2.50m, Stock = 4, CategoriaId = 1 }];

        public Task<IReadOnlyList<ProductoFormModel>> GetAllAsync(
            string? searchTerm = null,
            CancellationToken cancellationToken = default)
        {
            GetAllCalls++;
            return Task.FromResult(Productos);
        }

        public Task<ProductoFormModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
            Task.FromResult<ProductoFormModel?>(Productos.FirstOrDefault(producto => producto.Id == id));

        public Task<int> CreateAsync(ProductoFormModel model, CancellationToken cancellationToken = default) =>
            Task.FromResult(1);

        public Task<bool> UpdateAsync(int id, ProductoFormModel model, CancellationToken cancellationToken = default) =>
            Task.FromResult(true);

        public Task<ProductoDeleteResult> DeleteAsync(int id, CancellationToken cancellationToken = default) =>
            Task.FromResult(ProductoDeleteResult.Deleted);
    }

    private sealed class FakeTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();

        public void SaveTempData(HttpContext context, IDictionary<string, object> values) { }
    }
}
