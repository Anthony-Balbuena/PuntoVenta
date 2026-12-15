using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PuntoVenta.Application.Catalogos;
using PuntoVenta.Application.Ventas;

namespace PuntoVenta.Web.Controllers;

public sealed class VentasController(
    IVentaService ventaService,
    IClienteService clienteService,
    IProductoService productoService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        var ventas = await ventaService.ListarAsync(cancellationToken);
        return View(ventas);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
    {
        var venta = await ventaService.ObtenerDetalleAsync(id, cancellationToken);
        return venta is null ? NotFound() : View(venta);
    }

    [HttpGet]
    public async Task<IActionResult> Invoice(int id, CancellationToken cancellationToken = default)
    {
        var venta = await ventaService.ObtenerDetalleAsync(id, cancellationToken);
        return venta is null ? NotFound() : View("Invoice", venta);
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken = default)
    {
        var model = new VentaFormModel
        {
            Detalles = [new VentaLineaFormModel()]
        };
        await PopulateOptionsAsync(model.ClienteId, cancellationToken);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        VentaFormModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            await PopulateOptionsAsync(model.ClienteId, cancellationToken);
            return View(model);
        }

        var result = await ventaService.ConfirmarAsync(model, cancellationToken);
        if (!result.Exito)
        {
            ModelState.AddModelError(result.Campo ?? string.Empty, result.Mensaje ?? "No se pudo confirmar la venta.");
            await PopulateOptionsAsync(model.ClienteId, cancellationToken);
            return View(model);
        }

        TempData["Success"] = "Venta confirmada correctamente.";
        return RedirectToAction("Details", new { id = result.VentaId });
    }

    private async Task PopulateOptionsAsync(int? selectedClientId, CancellationToken cancellationToken)
    {
        var clients = await clienteService.GetAllAsync(cancellationToken);
        ViewData["Clientes"] = new SelectList(
            clients,
            nameof(ClienteFormModel.Id),
            nameof(ClienteFormModel.Nombre),
            selectedClientId);

        ViewData["Productos"] = await productoService.GetAllAsync(cancellationToken: cancellationToken);
    }
}
