using Microsoft.EntityFrameworkCore.Storage;
using PuntoVenta.Application.Abstractions;

namespace PuntoVenta.Infrastructure.Persistence;

internal sealed class EfAppTransaction(IDbContextTransaction transaction) : IAppTransaction
{
    private bool _completed;

    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        EnsureNotCompleted();
        await transaction.CommitAsync(cancellationToken);
        _completed = true;
    }

    public async Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        if (_completed)
        {
            return;
        }

        await transaction.RollbackAsync(cancellationToken);
        _completed = true;
    }

    public async ValueTask DisposeAsync()
    {
        try
        {
            if (!_completed)
            {
                await transaction.RollbackAsync();
                _completed = true;
            }
        }
        finally
        {
            await transaction.DisposeAsync();
        }
    }

    private void EnsureNotCompleted()
    {
        if (_completed)
        {
            throw new InvalidOperationException("La transacción ya fue confirmada o revertida.");
        }
    }
}
