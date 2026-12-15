namespace PuntoVenta.Application.Abstractions;

/// <summary>Coordinates persistence and transactions without exposing EF Core.</summary>
public interface IUnitOfWork
{
    Task<IAppTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
