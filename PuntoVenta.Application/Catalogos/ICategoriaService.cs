namespace PuntoVenta.Application.Catalogos;

public interface ICategoriaService
{
    Task<IReadOnlyList<CategoriaFormModel>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<CategoriaFormModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<int> CreateAsync(CategoriaFormModel model, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int id, CategoriaFormModel model, CancellationToken cancellationToken = default);
    Task<CategoriaDeleteResult> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
