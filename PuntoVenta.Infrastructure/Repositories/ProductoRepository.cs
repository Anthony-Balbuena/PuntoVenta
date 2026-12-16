using Microsoft.EntityFrameworkCore;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Repositories;
using PuntoVenta.Infrastructure.Data;

namespace PuntoVenta.Infrastructure.Repositories;

public sealed class ProductoRepository(AppDbContext context) : IProductoRepository
{
    public async Task<IReadOnlyList<Producto>> GetAllAsync(
        string? searchTerm,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Producto> query = context.Productos
            .AsNoTracking()
            .Include(producto => producto.Categoria);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(producto => producto.Nombre.Contains(searchTerm));
        }

        return await query
            .OrderBy(producto => producto.Nombre)
            .ToListAsync(cancellationToken);
    }

    public Task<Producto?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        context.Productos
            .Include(producto => producto.Categoria)
            .FirstOrDefaultAsync(producto => producto.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Producto>> GetByIdsAsync(
        IReadOnlyCollection<int> ids,
        CancellationToken cancellationToken = default) =>
        await context.Productos
            .Where(producto => ids.Contains(producto.Id))
            .ToListAsync(cancellationToken);

    public Task<bool> HasSalesAsync(int productoId, CancellationToken cancellationToken = default) =>
        context.Productos.AnyAsync(
            producto => producto.Id == productoId && producto.DetallesVenta.Any(),
            cancellationToken);

    public void SetOriginalRowVersion(Producto producto, byte[] originalRowVersion) =>
        context.Entry(producto)
            .Property(entity => entity.RowVersion)
            .OriginalValue = originalRowVersion.ToArray();

    public async Task AddAsync(Producto producto, CancellationToken cancellationToken = default) =>
        await context.Productos.AddAsync(producto, cancellationToken);

    public void Remove(Producto producto) => context.Productos.Remove(producto);
}
