using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Infrastructure.Data.Configurations;

public sealed class CategoriaConfiguration : IEntityTypeConfiguration<Categoria>
{
    public void Configure(EntityTypeBuilder<Categoria> builder)
    {
        builder.ToTable("Categoria");
        builder.HasKey(categoria => categoria.Id);
        builder.Property(categoria => categoria.Id).UseIdentityColumn();

        builder.Property(categoria => categoria.Nombre)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(categoria => categoria.Descripcion)
            .HasMaxLength(250);
    }
}
