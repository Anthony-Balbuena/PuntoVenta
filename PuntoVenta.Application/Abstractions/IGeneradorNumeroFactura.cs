namespace PuntoVenta.Application.Abstractions;

/// <summary>Provides a concurrency-safe invoice number from the persistence provider.</summary>
public interface IGeneradorNumeroFactura
{
    Task<string> GenerarSiguienteAsync(CancellationToken cancellationToken = default);
}
