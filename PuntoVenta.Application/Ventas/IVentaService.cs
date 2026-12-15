namespace PuntoVenta.Application.Ventas;

public interface IVentaService
{
    Task<VentaCreacionResultado> ConfirmarAsync(
        VentaFormModel model,
        CancellationToken cancellationToken = default);
}
