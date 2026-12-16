namespace PuntoVenta.Application.Ventas;

public interface IVentaService
{
    Task<IReadOnlyList<VentaResumenModel>> ListarAsync(CancellationToken cancellationToken = default);

    Task<VentaDetalleModel?> ObtenerDetalleAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<VentaCreacionResultado> ConfirmarAsync(
        VentaFormModel model,
        CancellationToken cancellationToken = default);
}
