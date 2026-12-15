using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Infrastructure.Data.Configurations;

public sealed class VentaConfiguration : IEntityTypeConfiguration<Venta>
{
    public void Configure(EntityTypeBuilder<Venta> builder)
    {
        builder.ToTable("Venta", table =>
            table.HasCheckConstraint("CK_Venta_Total_NoNegativo", "[Total] >= 0"));

        builder.HasKey(venta => venta.Id);
        builder.Property(venta => venta.Id).UseIdentityColumn();

        builder.Property(venta => venta.Fecha)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(venta => venta.Total)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasOne(venta => venta.Cliente)
            .WithMany(cliente => cliente.Ventas)
            .HasForeignKey(venta => venta.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(venta => venta.Detalles)
            .WithOne(detalle => detalle.Venta)
            .HasForeignKey(detalle => detalle.VentaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(venta => venta.Factura)
            .WithOne(factura => factura.Venta)
            .HasForeignKey<Factura>(factura => factura.VentaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
