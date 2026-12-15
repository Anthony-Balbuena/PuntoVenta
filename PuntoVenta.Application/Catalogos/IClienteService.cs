namespace PuntoVenta.Application.Catalogos;

public interface IClienteService
{
    Task<IReadOnlyList<ClienteFormModel>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ClienteFormModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<int> CreateAsync(ClienteFormModel model, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int id, ClienteFormModel model, CancellationToken cancellationToken = default);
    Task<ClienteDeleteResult> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
