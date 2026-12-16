using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Domain.Repositories;

public interface IClienteRepository
{
    Task<IReadOnlyList<Cliente>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Cliente?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> HasSalesAsync(int clienteId, CancellationToken cancellationToken = default);
    Task AddAsync(Cliente cliente, CancellationToken cancellationToken = default);
    void Remove(Cliente cliente);
}
