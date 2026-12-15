using Microsoft.EntityFrameworkCore;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Repositories;
using PuntoVenta.Infrastructure.Data;

namespace PuntoVenta.Infrastructure.Repositories;

public sealed class ProductoRepository(AppDbContext context) : IProductoRepository
{
    public Task<Producto?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        context.Productos.FirstOrDefaultAsync(producto => producto.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Producto>> GetByIdsAsync(
        IReadOnlyCollection<int> ids,
        CancellationToken cancellationToken = default)
    {
        if (ids.Count == 0)
        {
            return Array.Empty<Producto>();
        }

        return await context.Productos
            .Where(producto => ids.Contains(producto.Id))
            .ToListAsync(cancellationToken);
    }

    public Task<bool> HasSalesAsync(int productoId, CancellationToken cancellationToken = default) =>
        context.DetallesVenta.AnyAsync(detalle => detalle.ProductoId == productoId, cancellationToken);

    public async Task AddAsync(Producto producto, CancellationToken cancellationToken = default) =>
        await context.Productos.AddAsync(producto, cancellationToken);

    public void Remove(Producto producto) => context.Productos.Remove(producto);
}
