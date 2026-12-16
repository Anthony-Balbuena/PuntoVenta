using System.Data;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using PuntoVenta.Application.Abstractions;
using PuntoVenta.Infrastructure.Data;

namespace PuntoVenta.Infrastructure.Persistence;

public sealed class EfFacturaNumeroGenerator(AppDbContext context) : IGeneradorNumeroFactura
{
    public async Task<string> GenerarSiguienteAsync(CancellationToken cancellationToken = default)
    {
        var connection = context.Database.GetDbConnection();
        var closeConnection = connection.State != ConnectionState.Open;
        if (closeConnection)
        {
            await connection.OpenAsync(cancellationToken);
        }

        try
        {
            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT NEXT VALUE FOR dbo.FacturaNumeroSeq;";
            if (context.Database.CurrentTransaction is { } transaction)
            {
                command.Transaction = transaction.GetDbTransaction();
            }

            var value = await command.ExecuteScalarAsync(cancellationToken);
            if (value is null or DBNull)
            {
                throw new InvalidOperationException("SQL Server no devolvió un número de factura.");
            }

            var sequenceValue = Convert.ToInt64(value, CultureInfo.InvariantCulture);
            return $"FAC-{sequenceValue.ToString("D6", CultureInfo.InvariantCulture)}";
        }
        finally
        {
            if (closeConnection)
            {
                await connection.CloseAsync();
            }
        }
    }
}
