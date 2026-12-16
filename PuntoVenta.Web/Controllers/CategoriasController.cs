using Microsoft.AspNetCore.Mvc;
using PuntoVenta.Application.Catalogos;

namespace PuntoVenta.Web.Controllers;

public sealed class CategoriasController(ICategoriaService categoriaService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var categorias = await categoriaService.GetAllAsync(cancellationToken);
        return View(categorias);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var categoria = await categoriaService.GetByIdAsync(id, cancellationToken);
        return categoria is null ? NotFound() : View(categoria);
    }

    [HttpGet]
    public IActionResult Create() => View(new CategoriaFormModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CategoriaFormModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await categoriaService.CreateAsync(model, cancellationToken);
        TempData["SuccessMessage"] = "Categoría creada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var categoria = await categoriaService.GetByIdAsync(id, cancellationToken);
        return categoria is null ? NotFound() : View(categoria);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        CategoriaFormModel model,
        CancellationToken cancellationToken)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (!await categoriaService.UpdateAsync(id, model, cancellationToken))
        {
            return NotFound();
        }

        TempData["SuccessMessage"] = "Categoría actualizada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var categoria = await categoriaService.GetByIdAsync(id, cancellationToken);
        return categoria is null ? NotFound() : View(categoria);
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        var result = await categoriaService.DeleteAsync(id, cancellationToken);
        switch (result)
        {
            case CategoriaDeleteResult.Deleted:
                TempData["SuccessMessage"] = "Categoría eliminada correctamente.";
                break;
            case CategoriaDeleteResult.HasProducts:
                TempData["ErrorMessage"] = "No se puede eliminar la categoría porque tiene productos asociados.";
                break;
            case CategoriaDeleteResult.NotFound:
                return NotFound();
            default:
                throw new InvalidOperationException("El resultado de eliminación de categoría no es válido.");
        }

        return RedirectToAction(nameof(Index));
    }
}
