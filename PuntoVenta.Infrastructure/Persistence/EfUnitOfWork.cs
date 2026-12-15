using Microsoft.EntityFrameworkCore;
using PuntoVenta.Application.Abstractions;
using PuntoVenta.Infrastructure.Data;

namespace PuntoVenta.Infrastructure.Persistence;

public sealed class EfUnitOfWork(AppDbContext context) : IUnitOfWork
{
    public async Task<IAppTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        return new EfAppTransaction(transaction);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new ConflictoConcurrenciaException(
                "Los datos del producto cambiaron durante la operación. Vuelva a consultar el stock antes de continuar.",
                exception);
        }
    }
}
