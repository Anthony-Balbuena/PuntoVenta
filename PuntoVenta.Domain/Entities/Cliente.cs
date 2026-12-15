namespace PuntoVenta.Domain.Entities;

public class Cliente
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? CedulaORnc { get; set; }
    public string? Telefono { get; set; }
    public string? Correo { get; set; }

    public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
}
