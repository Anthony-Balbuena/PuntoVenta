using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Infrastructure.Data.Configurations;

public sealed class FacturaConfiguration : IEntityTypeConfiguration<Factura>
{
    public void Configure(EntityTypeBuilder<Factura> builder)
    {
        builder.ToTable("Factura", table =>
            table.HasCheckConstraint("CK_Factura_Total_NoNegativo", "[Total] >= 0"));

        builder.HasKey(factura => factura.Id);
        builder.Property(factura => factura.Id).UseIdentityColumn();

        builder.Property(factura => factura.Numero)
            .HasMaxLength(20)
            .IsRequired();

        builder.HasIndex(factura => factura.Numero)
            .IsUnique();

        builder.HasIndex(factura => factura.VentaId)
            .IsUnique();

        builder.Property(factura => factura.Fecha)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(factura => factura.Total)
            .HasPrecision(18, 2)
            .IsRequired();
    }
}
