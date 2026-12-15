namespace PuntoVenta.Domain.Entities;

public class Factura
{
    public int Id { get; set; }
    public string Numero { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public int VentaId { get; set; }
    public decimal Total { get; set; }

    public Venta Venta { get; set; } = null!;
}
