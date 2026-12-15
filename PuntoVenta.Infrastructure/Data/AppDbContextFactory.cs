using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PuntoVenta.Infrastructure.Data;

/// <summary>
/// Creates the SQL Server model for EF tooling without inventing a server or opening a connection.
/// Runtime connection settings are supplied by Web configuration.
/// </summary>
public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer()
            .Options;

        return new AppDbContext(options);
    }
}
