namespace PuntoVenta.Application.Ventas;

public sealed class VentaDetalleModel
{
    public int Id { get; init; }
    public DateTime Fecha { get; init; }
    public string ClienteNombre { get; init; } = string.Empty;
    public string NumeroFactura { get; init; } = string.Empty;
    public decimal Total { get; init; }
    public IReadOnlyList<VentaDetalleLineaModel> Detalles { get; init; } = [];
}
