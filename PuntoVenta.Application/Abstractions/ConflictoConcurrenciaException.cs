namespace PuntoVenta.Application.Abstractions;

/// <summary>Application-level conflict raised when persisted data changed concurrently.</summary>
public sealed class ConflictoConcurrenciaException : Exception
{
    public ConflictoConcurrenciaException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
