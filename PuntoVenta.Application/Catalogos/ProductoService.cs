using PuntoVenta.Application.Abstractions;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Repositories;

namespace PuntoVenta.Application.Catalogos;

public sealed class ProductoService(
    IProductoRepository productoRepository,
    IUnitOfWork unitOfWork) : IProductoService
{
    public async Task<IReadOnlyList<ProductoFormModel>> GetAllAsync(
        string? searchTerm = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedSearchTerm = string.IsNullOrWhiteSpace(searchTerm) ? null : searchTerm.Trim();
        var productos = await productoRepository.GetAllAsync(normalizedSearchTerm, cancellationToken);
        return productos.Select(Map).ToArray();
    }

    public async Task<ProductoFormModel?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var producto = await productoRepository.GetByIdAsync(id, cancellationToken);
        return producto is null ? null : Map(producto);
    }

    public async Task<int> CreateAsync(
        ProductoFormModel model,
        CancellationToken cancellationToken = default)
    {
        var producto = new Producto
        {
            Nombre = model.Nombre,
            Precio = model.Precio,
            Stock = model.Stock,
            CategoriaId = model.CategoriaId
        };

        await productoRepository.AddAsync(producto, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return producto.Id;
    }

    public async Task<bool> UpdateAsync(
        int id,
        ProductoFormModel model,
        CancellationToken cancellationToken = default)
    {
        var producto = await productoRepository.GetByIdAsync(id, cancellationToken);
        if (producto is null)
        {
            return false;
        }

        if (model.RowVersion is not { Length: 8 })
        {
            throw new ArgumentException(
                "The product RowVersion must contain exactly eight bytes.",
                nameof(model.RowVersion));
        }

        productoRepository.SetOriginalRowVersion(producto, model.RowVersion);
        producto.Nombre = model.Nombre;
        producto.Precio = model.Precio;
        producto.Stock = model.Stock;
        producto.CategoriaId = model.CategoriaId;
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<ProductoDeleteResult> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var producto = await productoRepository.GetByIdAsync(id, cancellationToken);
        if (producto is null)
        {
            return ProductoDeleteResult.NotFound;
        }

        if (await productoRepository.HasSalesAsync(id, cancellationToken))
        {
            return ProductoDeleteResult.HasSales;
        }

        productoRepository.Remove(producto);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ProductoDeleteResult.Deleted;
    }

    private static ProductoFormModel Map(Producto producto) => new()
    {
        Id = producto.Id,
        Nombre = producto.Nombre,
        Precio = producto.Precio,
        Stock = producto.Stock,
        CategoriaId = producto.CategoriaId,
        CategoriaNombre = producto.Categoria?.Nombre,
        RowVersion = producto.RowVersion.ToArray()
    };
}
