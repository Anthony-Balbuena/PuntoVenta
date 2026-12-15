using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Infrastructure.Data.Configurations;

public sealed class DetalleVentaConfiguration : IEntityTypeConfiguration<DetalleVenta>
{
    public void Configure(EntityTypeBuilder<DetalleVenta> builder)
    {
        builder.ToTable("DetalleVenta", table =>
        {
            table.HasCheckConstraint("CK_DetalleVenta_Cantidad_Positive", "[Cantidad] > 0");
            table.HasCheckConstraint("CK_DetalleVenta_PrecioUnitario_NoNegativo", "[PrecioUnitario] >= 0");
            table.HasCheckConstraint("CK_DetalleVenta_Subtotal_NoNegativo", "[Subtotal] >= 0");
        });

        builder.HasKey(detalle => detalle.Id);
        builder.Property(detalle => detalle.Id).UseIdentityColumn();

        builder.Property(detalle => detalle.PrecioUnitario)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(detalle => detalle.Subtotal)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(detalle => detalle.Cantidad)
            .IsRequired();

        builder.HasIndex(detalle => new { detalle.VentaId, detalle.ProductoId })
            .IsUnique();
    }
}
