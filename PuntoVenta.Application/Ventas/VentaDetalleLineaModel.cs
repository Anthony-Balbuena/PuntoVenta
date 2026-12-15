namespace PuntoVenta.Application.Ventas;

public sealed class VentaDetalleLineaModel
{
    public string ProductoNombre { get; init; } = string.Empty;
    public int Cantidad { get; init; }
    public decimal PrecioUnitario { get; init; }
    public decimal Subtotal { get; init; }
}
