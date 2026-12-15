namespace PuntoVenta.Application.Catalogos;

public interface IProductoService
{
    Task<IReadOnlyList<ProductoFormModel>> GetAllAsync(
        string? searchTerm = null,
        CancellationToken cancellationToken = default);
    Task<ProductoFormModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<int> CreateAsync(ProductoFormModel model, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int id, ProductoFormModel model, CancellationToken cancellationToken = default);
    Task<ProductoDeleteResult> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
