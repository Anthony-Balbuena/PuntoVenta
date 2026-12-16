using Microsoft.EntityFrameworkCore;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Repositories;
using PuntoVenta.Infrastructure.Data;

namespace PuntoVenta.Infrastructure.Repositories;

public sealed class ClienteRepository(AppDbContext context) : IClienteRepository
{
    public async Task<IReadOnlyList<Cliente>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await context.Clientes
            .AsNoTracking()
            .OrderBy(cliente => cliente.Nombre)
            .ToListAsync(cancellationToken);

    public Task<Cliente?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        context.Clientes.FirstOrDefaultAsync(cliente => cliente.Id == id, cancellationToken);

    public Task<bool> HasSalesAsync(int clienteId, CancellationToken cancellationToken = default) =>
        context.Ventas.AnyAsync(venta => venta.ClienteId == clienteId, cancellationToken);

    public async Task AddAsync(Cliente cliente, CancellationToken cancellationToken = default) =>
        await context.Clientes.AddAsync(cliente, cancellationToken);

    public void Remove(Cliente cliente) => context.Clientes.Remove(cliente);
}
