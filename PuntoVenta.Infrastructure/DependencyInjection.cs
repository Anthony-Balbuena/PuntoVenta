using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PuntoVenta.Application.Abstractions;
using PuntoVenta.Application.Catalogos;
using PuntoVenta.Application.Ventas;
using PuntoVenta.Domain.Repositories;
using PuntoVenta.Infrastructure.Data;
using PuntoVenta.Infrastructure.Persistence;
using PuntoVenta.Infrastructure.Repositories;

namespace PuntoVenta.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "No se configuró ConnectionStrings:DefaultConnection. Configure .NET User Secrets o la variable " +
                "de entorno ConnectionStrings__DefaultConnection antes de iniciar la aplicación.");
        }

        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<ICategoriaRepository, CategoriaRepository>();
        services.AddScoped<ICategoriaService, CategoriaService>();
        services.AddScoped<IClienteService, ClienteService>();
        services.AddScoped<IProductoService, ProductoService>();
        services.AddScoped<IVentaService, VentaService>();
        services.AddScoped<IClienteRepository, ClienteRepository>();
        services.AddScoped<IProductoRepository, ProductoRepository>();
        services.AddScoped<IVentaRepository, VentaRepository>();
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();
        services.AddScoped<IGeneradorNumeroFactura, EfFacturaNumeroGenerator>();

        return services;
    }
}
