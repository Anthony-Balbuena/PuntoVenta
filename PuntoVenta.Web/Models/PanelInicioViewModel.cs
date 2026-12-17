using PuntoVenta.Application.Ventas;

namespace PuntoVenta.Web.Models;

public sealed class PanelInicioViewModel
{
    public int TotalProductos { get; init; }
    public int ProductosStockBajo { get; init; }
    public int TotalClientes { get; init; }
    public int TotalCategorias { get; init; }
    public int TotalVentas { get; init; }
    public decimal MontoTotalVendido { get; init; }
    public IReadOnlyList<VentaResumenModel> VentasRecientes { get; init; } = Array.Empty<VentaResumenModel>();
}
