namespace PuntoVenta.Application.Abstractions;

/// <summary>Application-facing transaction contract; contains no EF Core types.</summary>
public interface IAppTransaction : IAsyncDisposable
{
    Task CommitAsync(CancellationToken cancellationToken = default);
    Task RollbackAsync(CancellationToken cancellationToken = default);
}
