using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Infrastructure.Data.Configurations;

public sealed class ProductoConfiguration : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        builder.ToTable("Producto", table =>
        {
            table.HasCheckConstraint("CK_Producto_Stock_NoNegativo", "[Stock] >= 0");
            table.HasCheckConstraint("CK_Producto_Precio_NoNegativo", "[Precio] >= 0");
        });

        builder.HasKey(producto => producto.Id);
        builder.Property(producto => producto.Id).UseIdentityColumn();

        builder.Property(producto => producto.Nombre)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(producto => producto.Precio)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(producto => producto.Stock)
            .IsRequired();

        builder.Property(producto => producto.RowVersion)
            .IsRowVersion();

        builder.HasOne(producto => producto.Categoria)
            .WithMany(categoria => categoria.Productos)
            .HasForeignKey(producto => producto.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(producto => producto.DetallesVenta)
            .WithOne(detalle => detalle.Producto)
            .HasForeignKey(detalle => detalle.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
