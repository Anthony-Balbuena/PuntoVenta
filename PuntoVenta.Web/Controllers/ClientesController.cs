using Microsoft.AspNetCore.Mvc;
using PuntoVenta.Application.Catalogos;

namespace PuntoVenta.Web.Controllers;

public sealed class ClientesController(IClienteService clienteService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        var clientes = await clienteService.GetAllAsync(cancellationToken);
        return View(clientes);
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
    {
        var cliente = await clienteService.GetByIdAsync(id, cancellationToken);
        return cliente is null ? NotFound() : View(cliente);
    }

    [HttpGet]
    public IActionResult Create() => View(new ClienteFormModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        ClienteFormModel model,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await clienteService.CreateAsync(model, cancellationToken);
        TempData["Success"] = "Cliente creado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken = default)
    {
        var cliente = await clienteService.GetByIdAsync(id, cancellationToken);
        return cliente is null ? NotFound() : View(cliente);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        ClienteFormModel model,
        CancellationToken cancellationToken = default)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var updated = await clienteService.UpdateAsync(id, model, cancellationToken);
        if (!updated)
        {
            return NotFound();
        }

        TempData["Success"] = "Cliente actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
    {
        var cliente = await clienteService.GetByIdAsync(id, cancellationToken);
        return cliente is null ? NotFound() : View(cliente);
    }

    [HttpPost, ActionName(nameof(Delete))]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken = default)
    {
        var result = await clienteService.DeleteAsync(id, cancellationToken);
        switch (result)
        {
            case ClienteDeleteResult.Deleted:
                TempData["Success"] = "Cliente eliminado correctamente.";
                break;
            case ClienteDeleteResult.HasSales:
                TempData["Error"] = "No se puede eliminar el cliente porque ya aparece en una venta.";
                break;
            case ClienteDeleteResult.NotFound:
                return NotFound();
            default:
                throw new ArgumentOutOfRangeException(nameof(result), result, null);
        }

        return RedirectToAction(nameof(Index));
    }
}
