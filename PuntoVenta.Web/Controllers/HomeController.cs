using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PuntoVenta.Application.Catalogos;
using PuntoVenta.Application.Ventas;
using PuntoVenta.Web.Models;

namespace PuntoVenta.Web.Controllers;

public class HomeController(
    IProductoService productoService,
    IClienteService clienteService,
    ICategoriaService categoriaService,
    IVentaService ventaService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        var productos = await productoService.GetAllAsync(cancellationToken: cancellationToken);
        var clientes = await clienteService.GetAllAsync(cancellationToken);
        var categorias = await categoriaService.GetAllAsync(cancellationToken);
        var ventas = await ventaService.ListarAsync(cancellationToken);

        var modelo = new PanelInicioViewModel
        {
            TotalProductos = productos.Count,
            ProductosStockBajo = productos.Count(producto => producto.Stock <= 5),
            TotalClientes = clientes.Count,
            TotalCategorias = categorias.Count,
            TotalVentas = ventas.Count,
            MontoTotalVendido = ventas.Sum(venta => venta.Total),
            VentasRecientes = ventas
                .OrderByDescending(venta => venta.Fecha)
                .Take(5)
                .ToArray()
        };

        return View(modelo);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
