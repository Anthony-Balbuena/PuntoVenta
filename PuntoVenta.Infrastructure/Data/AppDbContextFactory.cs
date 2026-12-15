using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace PuntoVenta.Infrastructure.Data;

/// <summary>
/// Creates the EF design-time context from development User Secrets or environment variables.
/// Without a configured connection it keeps model-only operations offline.
/// </summary>
public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")
            ?? Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
            ?? "Development";

        var connectionString = Environment.GetEnvironmentVariable(
            "ConnectionStrings__DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString)
            && string.Equals(environment, "Development", StringComparison.OrdinalIgnoreCase))
        {
            var configuration = new ConfigurationBuilder()
                .AddUserSecrets<AppDbContextFactory>(optional: true)
                .Build();
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            optionsBuilder.UseSqlServer();
        }
        else
        {
            optionsBuilder.UseSqlServer(connectionString);
        }

        return new AppDbContext(optionsBuilder.Options);
    }
}
