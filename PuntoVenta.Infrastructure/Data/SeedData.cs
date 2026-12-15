using Microsoft.EntityFrameworkCore;
using PuntoVenta.Domain.Entities;

namespace PuntoVenta.Infrastructure.Data;

internal static class SeedData
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>().HasData(
            new Categoria { Id = 1, Nombre = "Cables", Descripcion = "Cables de demostración" },
            new Categoria { Id = 2, Nombre = "Accesorios", Descripcion = "Accesorios de demostración" });

        modelBuilder.Entity<Cliente>().HasData(
            new Cliente { Id = 1, Nombre = "Cliente de prueba" });

        modelBuilder.Entity<Producto>().HasData(
            new Producto { Id = 1, Nombre = "Cable USB-C de prueba", Precio = 450m, Stock = 20, CategoriaId = 1 },
            new Producto { Id = 2, Nombre = "Funda de prueba", Precio = 350m, Stock = 15, CategoriaId = 2 });
    }
}
