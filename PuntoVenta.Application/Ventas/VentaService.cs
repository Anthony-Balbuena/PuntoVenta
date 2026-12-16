using PuntoVenta.Application.Abstractions;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Repositories;

namespace PuntoVenta.Application.Ventas;

public sealed class VentaService(
    IVentaRepository ventaRepository,
    IProductoRepository productoRepository,
    IClienteRepository clienteRepository,
    IUnitOfWork unitOfWork,
    IGeneradorNumeroFactura generadorNumeroFactura) : IVentaService
{
    private const decimal ImporteMaximo = 9_999_999_999_999_999.99m;

    public async Task<IReadOnlyList<VentaResumenModel>> ListarAsync(
        CancellationToken cancellationToken = default)
    {
        var ventas = await ventaRepository.GetAllAsync(cancellationToken);
        return ventas.Select(MapResumen).ToArray();
    }

    public async Task<VentaDetalleModel?> ObtenerDetalleAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var venta = await ventaRepository.GetByIdAsync(id, cancellationToken);
        return venta is null ? null : MapDetalle(venta);
    }

    public async Task<VentaCreacionResultado> ConfirmarAsync(
        VentaFormModel model,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (model.ClienteId <= 0)
        {
            return VentaCreacionResultado.Rechazada("ClienteId", "Seleccione un cliente válido.");
        }

        if (model.Detalles is null || model.Detalles.Count == 0)
        {
            return VentaCreacionResultado.Rechazada(
                "Detalles",
                "Agregue al menos un producto a la venta.");
        }

        var cantidadesPorProducto = new Dictionary<int, int>();
        foreach (var linea in model.Detalles)
        {
            if (linea is null || linea.ProductoId <= 0)
            {
                return VentaCreacionResultado.Rechazada("Detalles", "Seleccione productos válidos.");
            }

            if (linea.Cantidad <= 0)
            {
                return VentaCreacionResultado.Rechazada(
                    "Detalles",
                    "Las cantidades deben ser mayores que cero.");
            }

            cantidadesPorProducto.TryGetValue(linea.ProductoId, out var cantidadActual);
            var cantidadAcumulada = (long)cantidadActual + linea.Cantidad;
            if (cantidadAcumulada > int.MaxValue)
            {
                return VentaCreacionResultado.Rechazada(
                    "Detalles",
                    "La cantidad total de un producto supera el límite permitido.");
            }

            cantidadesPorProducto[linea.ProductoId] = (int)cantidadAcumulada;
        }

        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var cliente = await clienteRepository.GetByIdAsync(model.ClienteId, cancellationToken);
            if (cliente is null)
            {
                return VentaCreacionResultado.Rechazada(
                    "ClienteId",
                    "El cliente seleccionado no existe.");
            }

            var productos = await productoRepository.GetByIdsAsync(
                cantidadesPorProducto.Keys.ToArray(),
                cancellationToken);
            var productosPorId = productos.ToDictionary(producto => producto.Id);

            if (productosPorId.Count != cantidadesPorProducto.Count)
            {
                return VentaCreacionResultado.Rechazada(
                    "Detalles",
                    "Uno o más productos seleccionados ya no existen.");
            }

            var lineasCalculadas = new List<(Producto Producto, int Cantidad, decimal Subtotal)>();
            var total = 0m;
            foreach (var (productoId, cantidad) in cantidadesPorProducto)
            {
                var producto = productosPorId[productoId];
                if (producto.Stock < cantidad)
                {
                    return VentaCreacionResultado.Rechazada(
                        "Detalles",
                        $"Stock insuficiente para {producto.Nombre}. Disponible: {producto.Stock}.");
                }

                if (producto.Precio < 0)
                {
                    return VentaCreacionResultado.Rechazada(
                        "Detalles",
                        $"El precio de {producto.Nombre} no es válido.");
                }

                var subtotal = producto.Precio * cantidad;
                if (subtotal > ImporteMaximo || total > ImporteMaximo - subtotal)
                {
                    return VentaCreacionResultado.Rechazada(
                        "Detalles",
                        "El total de la venta supera el límite permitido.");
                }

                total += subtotal;
                lineasCalculadas.Add((producto, cantidad, subtotal));
            }

            var fecha = DateTime.UtcNow;
            // SQL Server sequences are non-transactional; a rollback can leave a harmless invoice-number gap.
            var numeroFactura = await generadorNumeroFactura.GenerarSiguienteAsync(cancellationToken);
            var venta = new Venta
            {
                Fecha = fecha,
                ClienteId = cliente.Id,
                Total = total
            };

            foreach (var (producto, cantidad, subtotal) in lineasCalculadas)
            {
                producto.Stock -= cantidad;
                venta.Detalles.Add(new DetalleVenta
                {
                    ProductoId = producto.Id,
                    Cantidad = cantidad,
                    PrecioUnitario = producto.Precio,
                    Subtotal = subtotal,
                    Venta = venta
                });
            }

            venta.Factura = new Factura
            {
                Numero = numeroFactura,
                Fecha = fecha,
                Total = total,
                Venta = venta
            };

            await ventaRepository.AddAsync(venta, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return VentaCreacionResultado.Confirmada(venta.Id);
        }
        catch (ConflictoConcurrenciaException)
        {
            await transaction.RollbackAsync(cancellationToken);
            return VentaCreacionResultado.Rechazada(
                "Detalles",
                "El stock cambió mientras se confirmaba la venta. Actualice la pantalla e intente de nuevo.");
        }
    }

    private static VentaResumenModel MapResumen(Venta venta) => new()
    {
        Id = venta.Id,
        Fecha = venta.Fecha,
        ClienteNombre = venta.Cliente.Nombre,
        NumeroFactura = venta.Factura?.Numero ?? "Sin factura",
        Total = venta.Total
    };

    private static VentaDetalleModel MapDetalle(Venta venta) => new()
    {
        Id = venta.Id,
        Fecha = venta.Fecha,
        ClienteNombre = venta.Cliente.Nombre,
        NumeroFactura = venta.Factura?.Numero ?? "Sin factura",
        Total = venta.Total,
        Detalles = venta.Detalles
            .OrderBy(detalle => detalle.Id)
            .Select(detalle => new VentaDetalleLineaModel
            {
                ProductoNombre = detalle.Producto.Nombre,
                Cantidad = detalle.Cantidad,
                PrecioUnitario = detalle.PrecioUnitario,
                Subtotal = detalle.Subtotal
            })
            .ToArray()
    };
}
