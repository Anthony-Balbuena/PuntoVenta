namespace PuntoVenta.Domain.Entities;

public class Producto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public int CategoriaId { get; set; }

    /// <summary>SQL Server rowversion used for optimistic concurrency checks.</summary>
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public Categoria Categoria { get; set; } = null!;
    public ICollection<DetalleVenta> DetallesVenta { get; set; } = new List<DetalleVenta>();
}
