using Microsoft.EntityFrameworkCore;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Repositories;
using PuntoVenta.Infrastructure.Data;

namespace PuntoVenta.Infrastructure.Repositories;

public sealed class CategoriaRepository(AppDbContext context) : ICategoriaRepository
{
    public async Task<IReadOnlyList<Categoria>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await context.Categorias.AsNoTracking().ToListAsync(cancellationToken);

    public Task<Categoria?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        context.Categorias.FirstOrDefaultAsync(categoria => categoria.Id == id, cancellationToken);

    public Task<bool> HasProductsAsync(int categoriaId, CancellationToken cancellationToken = default) =>
        context.Productos.AnyAsync(producto => producto.CategoriaId == categoriaId, cancellationToken);

    public async Task AddAsync(Categoria categoria, CancellationToken cancellationToken = default) =>
        await context.Categorias.AddAsync(categoria, cancellationToken);

    public void Remove(Categoria categoria) => context.Categorias.Remove(categoria);
}
