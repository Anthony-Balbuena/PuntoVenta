namespace PuntoVenta.Application.Ventas;

public sealed record VentaCreacionResultado(
    bool Exito,
    int? VentaId,
    string? Campo,
    string? Mensaje)
{
    public static VentaCreacionResultado Confirmada(int ventaId) =>
        new(true, ventaId, null, null);

    public static VentaCreacionResultado Rechazada(string? campo, string mensaje) =>
        new(false, null, campo, mensaje);
}
