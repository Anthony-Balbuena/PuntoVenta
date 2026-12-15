using System.Globalization;
using Microsoft.EntityFrameworkCore;
using PuntoVenta.Application.Abstractions;
using PuntoVenta.Infrastructure.Data;

namespace PuntoVenta.Infrastructure.Persistence;

public sealed class EfFacturaNumeroGenerator(AppDbContext context) : IGeneradorNumeroFactura
{
    public async Task<string> GenerarSiguienteAsync(CancellationToken cancellationToken = default)
    {
        var sequenceValue = await context.Database
            .SqlQueryRaw<long>("SELECT NEXT VALUE FOR dbo.FacturaNumeroSeq AS [Value]")
            .SingleAsync(cancellationToken);

        return $"FAC-{sequenceValue.ToString("D6", CultureInfo.InvariantCulture)}";
    }
}
