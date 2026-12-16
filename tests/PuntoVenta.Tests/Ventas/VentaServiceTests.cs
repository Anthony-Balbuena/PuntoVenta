using PuntoVenta.Application.Abstractions;
using PuntoVenta.Application.Ventas;
using PuntoVenta.Domain.Entities;
using PuntoVenta.Domain.Repositories;
using Xunit;

namespace PuntoVenta.Tests.Ventas;

public sealed class VentaServiceTests
{
    [Fact]
    public async Task ConfirmarAsync_rechaza_una_venta_sin_detalles_sin_abrir_transaccion()
    {
        var fixture = CreateFixture();

        var result = await fixture.Service.ConfirmarAsync(new VentaFormModel { ClienteId = 1 });

        Assert.False(result.Exito);
        Assert.Equal("Detalles", result.Campo);
        Assert.Equal("Agregue al menos un producto a la venta.", result.Mensaje);
        Assert.Equal(0, fixture.UnitOfWork.BeginCount);
    }

    [Fact]
    public async Task ConfirmarAsync_rechaza_cantidades_no_positivas_sin_abrir_transaccion()
    {
        var fixture = CreateFixture(CreateProduct(id: 10, price: 4m, stock: 5));
        var model = new VentaFormModel
        {
            ClienteId = 1,
            Detalles = [new VentaLineaFormModel { ProductoId = 10, Cantidad = 0 }]
        };

        var result = await fixture.Service.ConfirmarAsync(model);

        Assert.False(result.Exito);
        Assert.Equal("Detalles", result.Campo);
        Assert.Equal("Las cantidades deben ser mayores que cero.", result.Mensaje);
        Assert.Equal(0, fixture.UnitOfWork.BeginCount);
        Assert.Empty(fixture.Ventas.Ventas);
    }

    [Fact]
    public async Task ConfirmarAsync_rechaza_stock_insuficiente_sin_mutar_ni_persistir_parcialmente()
    {
        var harina = CreateProduct(id: 10, price: 2.5m, stock: 8);
        var arroz = CreateProduct(id: 20, price: 3m, stock: 1);
        var fixture = CreateFixture(harina, arroz);
        var model = new VentaFormModel
        {
            ClienteId = 1,
            Detalles =
            [
                new VentaLineaFormModel { ProductoId = 10, Cantidad = 2 },
                new VentaLineaFormModel { ProductoId = 20, Cantidad = 2 }
            ]
        };

        var result = await fixture.Service.ConfirmarAsync(model);

        Assert.False(result.Exito);
        Assert.Equal("Detalles", result.Campo);
        Assert.Contains("Stock insuficiente", result.Mensaje);
        Assert.Equal(8, harina.Stock);
        Assert.Equal(1, arroz.Stock);
        Assert.Empty(fixture.Ventas.Ventas);
        Assert.Equal(0, fixture.UnitOfWork.SaveChangesCount);
        Assert.Equal(0, fixture.UnitOfWork.CommitCount);
        Assert.Equal(1, fixture.UnitOfWork.RollbackCount);
    }

    [Fact]
    public async Task ConfirmarAsync_rechaza_un_cliente_que_ya_no_existe()
    {
        var fixture = CreateFixture(clientExists: false, CreateProduct(id: 10, price: 4m, stock: 5));
        var model = new VentaFormModel
        {
            ClienteId = 99,
            Detalles = [new VentaLineaFormModel { ProductoId = 10, Cantidad = 1 }]
        };

        var result = await fixture.Service.ConfirmarAsync(model);

        Assert.False(result.Exito);
        Assert.Equal("ClienteId", result.Campo);
        Assert.Equal("El cliente seleccionado no existe.", result.Mensaje);
        Assert.Empty(fixture.Ventas.Ventas);
        Assert.Equal(0, fixture.UnitOfWork.SaveChangesCount);
        Assert.Equal(0, fixture.UnitOfWork.CommitCount);
        Assert.Equal(1, fixture.UnitOfWork.RollbackCount);
    }

    [Fact]
    public async Task ConfirmarAsync_calcula_importes_guarda_venta_factura_y_descuenta_stock_en_una_transaccion()
    {
        var harina = CreateProduct(id: 10, price: 2.5m, stock: 8);
        var arroz = CreateProduct(id: 20, price: 3m, stock: 5);
        var fixture = CreateFixture(harina, arroz);
        var model = new VentaFormModel
        {
            ClienteId = 1,
            Detalles =
            [
                new VentaLineaFormModel { ProductoId = 10, Cantidad = 2 },
                new VentaLineaFormModel { ProductoId = 20, Cantidad = 1 },
                new VentaLineaFormModel { ProductoId = 10, Cantidad = 1 }
            ]
        };

        var result = await fixture.Service.ConfirmarAsync(model);

        Assert.True(result.Exito);
        Assert.Equal(101, result.VentaId);
        var venta = Assert.Single(fixture.Ventas.Ventas);
        Assert.Equal(1, venta.ClienteId);
        Assert.Equal(10.5m, venta.Total);
        Assert.Equal(2, venta.Detalles.Count);
        Assert.Collection(
            venta.Detalles.OrderBy(detalle => detalle.ProductoId),
            detalle =>
            {
                Assert.Equal(10, detalle.ProductoId);
                Assert.Equal(3, detalle.Cantidad);
                Assert.Equal(2.5m, detalle.PrecioUnitario);
                Assert.Equal(7.5m, detalle.Subtotal);
            },
            detalle =>
            {
                Assert.Equal(20, detalle.ProductoId);
                Assert.Equal(1, detalle.Cantidad);
                Assert.Equal(3m, detalle.PrecioUnitario);
                Assert.Equal(3m, detalle.Subtotal);
            });
        Assert.NotNull(venta.Factura);
        Assert.Equal("FAC-000123", venta.Factura.Numero);
        Assert.Equal(venta.Total, venta.Factura.Total);
        Assert.Equal(5, harina.Stock);
        Assert.Equal(4, arroz.Stock);
        Assert.Equal(1, fixture.UnitOfWork.SaveChangesCount);
        Assert.Equal(1, fixture.UnitOfWork.CommitCount);
        Assert.Equal(0, fixture.UnitOfWork.RollbackCount);
    }

    [Fact]
    public async Task ConfirmarAsync_revierte_toda_la_operacion_si_hay_conflicto_de_stock()
    {
        var harina = CreateProduct(id: 10, price: 2.5m, stock: 8);
        var fixture = CreateFixture(harina);
        fixture.UnitOfWork.SaveException = new ConflictoConcurrenciaException(
            "El stock cambió.",
            new InvalidOperationException("RowVersion mismatch."));
        var model = new VentaFormModel
        {
            ClienteId = 1,
            Detalles = [new VentaLineaFormModel { ProductoId = 10, Cantidad = 2 }]
        };

        var result = await fixture.Service.ConfirmarAsync(model);

        Assert.False(result.Exito);
        Assert.Equal("Detalles", result.Campo);
        Assert.Contains("stock cambió", result.Mensaje, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(8, harina.Stock);
        Assert.Empty(fixture.Ventas.Ventas);
        Assert.Equal(1, fixture.UnitOfWork.SaveChangesCount);
        Assert.Equal(0, fixture.UnitOfWork.CommitCount);
        Assert.Equal(1, fixture.UnitOfWork.RollbackCount);
    }

    [Fact]
    public async Task ListarAsync_proyecta_los_datos_de_factura_cliente_y_total()
    {
        var fixture = CreateFixture(CreateProduct(id: 10, price: 9.25m, stock: 5));
        var sale = CreatePersistedSale();
        fixture.Ventas.Ventas.Add(sale);

        var result = await fixture.Service.ListarAsync();

        var summary = Assert.Single(result);
        Assert.Equal(101, summary.Id);
        Assert.Equal(sale.Fecha, summary.Fecha);
        Assert.Equal("Cliente de prueba", summary.ClienteNombre);
        Assert.Equal("FAC-000101", summary.NumeroFactura);
        Assert.Equal(18.50m, summary.Total);
    }

    [Fact]
    public async Task ObtenerDetalleAsync_proyecta_las_lineas_guardadas_y_devuelve_null_si_no_existe()
    {
        var fixture = CreateFixture(CreateProduct(id: 10, price: 9.25m, stock: 5));
        var sale = CreatePersistedSale();
        fixture.Ventas.Ventas.Add(sale);

        var result = await fixture.Service.ObtenerDetalleAsync(101);
        var detail = Assert.IsType<VentaDetalleModel>(result);
        var line = Assert.Single(detail.Detalles);

        Assert.Equal(101, detail.Id);
        Assert.Equal(sale.Fecha, detail.Fecha);
        Assert.Equal("Cliente de prueba", detail.ClienteNombre);
        Assert.Equal("FAC-000101", detail.NumeroFactura);
        Assert.Equal(18.50m, detail.Total);
        Assert.Equal("Arroz", line.ProductoNombre);
        Assert.Equal(2, line.Cantidad);
        Assert.Equal(9.25m, line.PrecioUnitario);
        Assert.Equal(18.50m, line.Subtotal);
        Assert.Null(await fixture.Service.ObtenerDetalleAsync(404));
    }

    private static Venta CreatePersistedSale()
    {
        var saleDate = new DateTime(2026, 12, 15, 12, 30, 0, DateTimeKind.Utc);
        var client = new Cliente { Id = 1, Nombre = "Cliente de prueba" };
        var product = new Producto
        {
            Id = 10,
            Nombre = "Arroz",
            Precio = 9.25m,
            Stock = 3,
            CategoriaId = 1
        };
        var sale = new Venta
        {
            Id = 101,
            Fecha = saleDate,
            ClienteId = client.Id,
            Cliente = client,
            Total = 18.50m
        };
        sale.Factura = new Factura
        {
            Id = 101,
            VentaId = sale.Id,
            Numero = "FAC-000101",
            Fecha = saleDate,
            Total = sale.Total,
            Venta = sale
        };
        sale.Detalles.Add(new DetalleVenta
        {
            Id = 1,
            VentaId = sale.Id,
            ProductoId = product.Id,
            Cantidad = 2,
            PrecioUnitario = 9.25m,
            Subtotal = 18.50m,
            Venta = sale,
            Producto = product
        });

        return sale;
    }

    private static Producto CreateProduct(int id, decimal price, int stock) => new()
    {
        Id = id,
        Nombre = $"Producto {id}",
        Precio = price,
        Stock = stock,
        CategoriaId = 1
    };

    private static Fixture CreateFixture(bool clientExists, params Producto[] products) =>
        CreateFixture(products, clientExists);

    private static Fixture CreateFixture(params Producto[] products) =>
        CreateFixture(products, clientExists: true);

    private static Fixture CreateFixture(Producto[] products, bool clientExists)
    {
        var productoRepository = new FakeProductoRepository(products);
        var ventaRepository = new FakeVentaRepository();
        var unitOfWork = new FakeUnitOfWork(() =>
        {
            productoRepository.RestoreStock();
            ventaRepository.Ventas.Clear();
        });
        var clienteRepository = new FakeClienteRepository(
            clientExists ? new Cliente { Id = 1, Nombre = "Cliente de prueba" } : null);
        var invoiceGenerator = new FakeInvoiceNumberGenerator("FAC-000123");
        var service = new VentaService(
            ventaRepository,
            productoRepository,
            clienteRepository,
            unitOfWork,
            invoiceGenerator);

        return new Fixture(service, productoRepository, ventaRepository, unitOfWork);
    }

    private sealed record Fixture(
        VentaService Service,
        FakeProductoRepository Productos,
        FakeVentaRepository Ventas,
        FakeUnitOfWork UnitOfWork);

    private sealed class FakeProductoRepository : IProductoRepository
    {
        private readonly List<Producto> _products;
        private readonly Dictionary<int, int> _initialStock;

        public FakeProductoRepository(IEnumerable<Producto> products)
        {
            _products = products.ToList();
            _initialStock = _products.ToDictionary(producto => producto.Id, producto => producto.Stock);
        }

        public Task<IReadOnlyList<Producto>> GetAllAsync(
            string? searchTerm,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<Producto>>(_products);

        public Task<Producto?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
            Task.FromResult(_products.FirstOrDefault(producto => producto.Id == id));

        public Task<IReadOnlyList<Producto>> GetByIdsAsync(
            IReadOnlyCollection<int> ids,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<Producto>>(_products.Where(producto => ids.Contains(producto.Id)).ToList());

        public Task<bool> HasSalesAsync(int productoId, CancellationToken cancellationToken = default) =>
            Task.FromResult(false);

        public void SetOriginalRowVersion(Producto producto, byte[] originalRowVersion) { }

        public Task AddAsync(Producto producto, CancellationToken cancellationToken = default)
        {
            _products.Add(producto);
            return Task.CompletedTask;
        }

        public void Remove(Producto producto) => _products.Remove(producto);

        public void RestoreStock()
        {
            foreach (var producto in _products)
            {
                producto.Stock = _initialStock[producto.Id];
            }
        }
    }

    private sealed class FakeClienteRepository(Cliente? cliente) : IClienteRepository
    {
        public Task<IReadOnlyList<Cliente>> GetAllAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<Cliente>>(cliente is null ? [] : [cliente]);

        public Task<Cliente?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
            Task.FromResult(cliente?.Id == id ? cliente : null);

        public Task<bool> HasSalesAsync(int clienteId, CancellationToken cancellationToken = default) =>
            Task.FromResult(false);

        public Task AddAsync(Cliente newCliente, CancellationToken cancellationToken = default) => Task.CompletedTask;

        public void Remove(Cliente clienteToRemove) { }
    }

    private sealed class FakeVentaRepository : IVentaRepository
    {
        public List<Venta> Ventas { get; } = [];

        public Task<IReadOnlyList<Venta>> GetAllAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<Venta>>(Ventas.ToArray());

        public Task<Venta?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
            Task.FromResult(Ventas.FirstOrDefault(venta => venta.Id == id));

        public Task AddAsync(Venta venta, CancellationToken cancellationToken = default)
        {
            venta.Id = 101;
            foreach (var detalle in venta.Detalles)
            {
                detalle.VentaId = venta.Id;
            }

            if (venta.Factura is not null)
            {
                venta.Factura.VentaId = venta.Id;
            }

            Ventas.Add(venta);
            return Task.CompletedTask;
        }
    }

    private sealed class FakeUnitOfWork(Action rollbackAction) : IUnitOfWork
    {
        public int BeginCount { get; private set; }
        public int SaveChangesCount { get; private set; }
        public int CommitCount { get; private set; }
        public int RollbackCount { get; private set; }
        public Exception? SaveException { get; set; }

        public void RecordCommit() => CommitCount++;

        public void RecordRollback() => RollbackCount++;

        public Task<IAppTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            BeginCount++;
            return Task.FromResult<IAppTransaction>(new FakeTransaction(this, rollbackAction));
        }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveChangesCount++;
            if (SaveException is not null)
            {
                throw SaveException;
            }

            return Task.FromResult(1);
        }
    }

    private sealed class FakeTransaction(FakeUnitOfWork unitOfWork, Action rollbackAction) : IAppTransaction
    {
        private bool _completed;

        public Task CommitAsync(CancellationToken cancellationToken = default)
        {
            unitOfWork.RecordCommit();
            _completed = true;
            return Task.CompletedTask;
        }

        public Task RollbackAsync(CancellationToken cancellationToken = default)
        {
            if (!_completed)
            {
                unitOfWork.RecordRollback();
                rollbackAction();
                _completed = true;
            }

            return Task.CompletedTask;
        }

        public async ValueTask DisposeAsync()
        {
            if (!_completed)
            {
                await RollbackAsync();
            }
        }
    }

    private sealed class FakeInvoiceNumberGenerator(string number) : IGeneradorNumeroFactura
    {
        public Task<string> GenerarSiguienteAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(number);
    }
}
