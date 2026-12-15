using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Infrastructure.Data.Configurations;

public sealed class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Cliente");
        builder.HasKey(cliente => cliente.Id);
        builder.Property(cliente => cliente.Id).UseIdentityColumn();

        builder.Property(cliente => cliente.Nombre)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(cliente => cliente.CedulaORnc)
            .HasMaxLength(20);

        builder.Property(cliente => cliente.Telefono)
            .HasMaxLength(20);

        builder.Property(cliente => cliente.Correo)
            .HasMaxLength(254);
    }
}
