using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Domain.Repositories;

public interface IProductoRepository
{
    Task<IReadOnlyList<Producto>> GetAllAsync(
        string? searchTerm,
        CancellationToken cancellationToken = default);
    Task<Producto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Producto>> GetByIdsAsync(
        IReadOnlyCollection<int> ids,
        CancellationToken cancellationToken = default);
    Task<bool> HasSalesAsync(int productoId, CancellationToken cancellationToken = default);
    void SetOriginalRowVersion(Producto producto, byte[] originalRowVersion);
    Task AddAsync(Producto producto, CancellationToken cancellationToken = default);
    void Remove(Producto producto);
}
