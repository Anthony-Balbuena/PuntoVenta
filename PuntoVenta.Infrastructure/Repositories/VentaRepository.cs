using Microsoft.EntityFrameworkCore;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Repositories;
using PuntoVenta.Infrastructure.Data;

namespace PuntoVenta.Infrastructure.Repositories;

public sealed class VentaRepository(AppDbContext context) : IVentaRepository
{
    public async Task<IReadOnlyList<Venta>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await context.Ventas
            .AsNoTracking()
            .Include(venta => venta.Cliente)
            .Include(venta => venta.Factura)
            .OrderByDescending(venta => venta.Fecha)
            .ThenByDescending(venta => venta.Id)
            .ToListAsync(cancellationToken);

    public Task<Venta?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        context.Ventas
            .Include(venta => venta.Cliente)
            .Include(venta => venta.Detalles)
                .ThenInclude(detalle => detalle.Producto)
            .Include(venta => venta.Factura)
            .FirstOrDefaultAsync(venta => venta.Id == id, cancellationToken);

    public async Task AddAsync(Venta venta, CancellationToken cancellationToken = default) =>
        await context.Ventas.AddAsync(venta, cancellationToken);
}
