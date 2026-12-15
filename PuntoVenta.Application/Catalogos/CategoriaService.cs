using PuntoVenta.Application.Abstractions;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Repositories;

namespace PuntoVenta.Application.Catalogos;

public sealed class CategoriaService(
    ICategoriaRepository categoriaRepository,
    IUnitOfWork unitOfWork) : ICategoriaService
{
    public async Task<IReadOnlyList<CategoriaFormModel>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var categorias = await categoriaRepository.GetAllAsync(cancellationToken);
        return categorias.Select(Map).ToArray();
    }

    public async Task<CategoriaFormModel?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var categoria = await categoriaRepository.GetByIdAsync(id, cancellationToken);
        return categoria is null ? null : Map(categoria);
    }

    public async Task<int> CreateAsync(
        CategoriaFormModel model,
        CancellationToken cancellationToken = default)
    {
        var categoria = new Categoria
        {
            Nombre = model.Nombre,
            Descripcion = model.Descripcion
        };

        await categoriaRepository.AddAsync(categoria, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return categoria.Id;
    }

    public async Task<bool> UpdateAsync(
        int id,
        CategoriaFormModel model,
        CancellationToken cancellationToken = default)
    {
        var categoria = await categoriaRepository.GetByIdAsync(id, cancellationToken);
        if (categoria is null)
        {
            return false;
        }

        categoria.Nombre = model.Nombre;
        categoria.Descripcion = model.Descripcion;
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<CategoriaDeleteResult> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var categoria = await categoriaRepository.GetByIdAsync(id, cancellationToken);
        if (categoria is null)
        {
            return CategoriaDeleteResult.NotFound;
        }

        if (await categoriaRepository.HasProductsAsync(id, cancellationToken))
        {
            return CategoriaDeleteResult.HasProducts;
        }

        categoriaRepository.Remove(categoria);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return CategoriaDeleteResult.Deleted;
    }

    private static CategoriaFormModel Map(Categoria categoria) => new()
    {
        Id = categoria.Id,
        Nombre = categoria.Nombre,
        Descripcion = categoria.Descripcion
    };
}
