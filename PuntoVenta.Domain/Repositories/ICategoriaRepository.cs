using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Domain.Repositories;

public interface ICategoriaRepository
{
    Task<IReadOnlyList<Categoria>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Categoria?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> HasProductsAsync(int categoriaId, CancellationToken cancellationToken = default);
    Task AddAsync(Categoria categoria, CancellationToken cancellationToken = default);
    void Remove(Categoria categoria);
}
