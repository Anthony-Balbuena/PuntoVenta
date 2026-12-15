using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PuntoVenta.Application.Abstractions;
using PuntoVenta.Application.Catalogos;

namespace PuntoVenta.Web.Controllers;

public sealed class ProductosController(
    IProductoService productoService,
    ICategoriaService categoriaService) : Controller
{
    public async Task<IActionResult> Index(
        string? busqueda,
        CancellationToken cancellationToken = default)
    {
        ViewData["Busqueda"] = busqueda;
        var productos = await productoService.GetAllAsync(busqueda, cancellationToken);
        return View(productos);
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
    {
        var producto = await productoService.GetByIdAsync(id, cancellationToken);
        return producto is null ? NotFound() : View(producto);
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken = default)
    {
        await PopulateCategoriesAsync(null, cancellationToken);
        return View(new ProductoFormModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        ProductoFormModel model,
        CancellationToken cancellationToken = default)
    {
        if (ModelState.IsValid &&
            await categoriaService.GetByIdAsync(model.CategoriaId, cancellationToken) is null)
        {
            ModelState.AddModelError(nameof(model.CategoriaId), "La categoría seleccionada no existe.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync(model.CategoriaId, cancellationToken);
            return View(model);
        }

        await productoService.CreateAsync(model, cancellationToken);
        TempData["Success"] = "Producto creado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken = default)
    {
        var producto = await productoService.GetByIdAsync(id, cancellationToken);
        if (producto is null)
        {
            return NotFound();
        }

        await PopulateCategoriesAsync(producto.CategoriaId, cancellationToken);
        return View(producto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        ProductoFormModel model,
        CancellationToken cancellationToken = default)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (model.RowVersion is not { Length: 8 })
        {
            ModelState.AddModelError(
                nameof(model.RowVersion),
                "No se recibió la versión original del producto; vuelva a cargarlo.");
        }

        if (ModelState.IsValid &&
            await categoriaService.GetByIdAsync(model.CategoriaId, cancellationToken) is null)
        {
            ModelState.AddModelError(nameof(model.CategoriaId), "La categoría seleccionada no existe.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync(model.CategoriaId, cancellationToken);
            return View(model);
        }

        try
        {
            var updated = await productoService.UpdateAsync(id, model, cancellationToken);
            if (!updated)
            {
                return NotFound();
            }
        }
        catch (ConflictoConcurrenciaException)
        {
            ModelState.AddModelError(
                string.Empty,
                "El producto fue modificado por otra operación. Recargue la página y revise los cambios antes de guardar nuevamente.");
            await PopulateCategoriesAsync(model.CategoriaId, cancellationToken);
            return View(model);
        }

        TempData["Success"] = "Producto actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
    {
        var producto = await productoService.GetByIdAsync(id, cancellationToken);
        return producto is null ? NotFound() : View(producto);
    }

    [HttpPost, ActionName(nameof(Delete))]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken = default)
    {
        var result = await productoService.DeleteAsync(id, cancellationToken);
        switch (result)
        {
            case ProductoDeleteResult.Deleted:
                TempData["Success"] = "Producto eliminado correctamente.";
                break;
            case ProductoDeleteResult.HasSales:
                TempData["Error"] = "No se puede eliminar el producto porque ya aparece en una venta.";
                break;
            case ProductoDeleteResult.NotFound:
                return NotFound();
            default:
                throw new ArgumentOutOfRangeException(nameof(result), result, null);
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateCategoriesAsync(int? selectedCategoryId, CancellationToken cancellationToken)
    {
        var categorias = await categoriaService.GetAllAsync(cancellationToken);
        ViewData["Categorias"] = new SelectList(categorias, nameof(CategoriaFormModel.Id), nameof(CategoriaFormModel.Nombre), selectedCategoryId);
    }
}
