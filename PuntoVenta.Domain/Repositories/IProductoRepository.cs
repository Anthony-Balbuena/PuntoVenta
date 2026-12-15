using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Domain.Repositories;

public interface IProductoRepository
{
    Task<Producto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Producto>> GetByIdsAsync(
        IReadOnlyCollection<int> ids,
        CancellationToken cancellationToken = default);
    Task<bool> HasSalesAsync(int productoId, CancellationToken cancellationToken = default);
    Task AddAsync(Producto producto, CancellationToken cancellationToken = default);
    void Remove(Producto producto);
}
