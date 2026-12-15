using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Domain.Repositories;

/// <summary>Persists sales as aggregates, including their details and invoice.</summary>
public interface IVentaRepository
{
    Task<IReadOnlyList<Venta>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Venta?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task AddAsync(Venta venta, CancellationToken cancellationToken = default);
}
