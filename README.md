# PuntoVenta

Sistema de punto de venta académico desarrollado con ASP.NET Core MVC y .NET 10.

## Estructura

- `PuntoVenta.Domain`: entidades e interfaces del dominio.
- `PuntoVenta.Application`: casos de uso, reglas y modelos de aplicación.
- `PuntoVenta.Infrastructure`: persistencia, EF Core y adaptadores.
- `PuntoVenta.Web`: aplicación MVC, controladores y vistas.

La solución y las cuatro capas están creadas. La configuración de SQL Server, EF Core, migraciones y funciones del punto de venta se agregarán en las siguientes fases.

## Requisitos

- .NET SDK 10
- SQL Server (pendiente de configuración)

## Ejecutar

Una vez configurada la base de datos y completada la implementación:

```bash
dotnet restore PuntoVenta.sln
dotnet run --project PuntoVenta.Web
```
