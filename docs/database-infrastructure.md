# Infraestructura de base de datos

Este documento describe la persistencia Code First y el entorno local compartido por el equipo. La migración inicial `InitialCreate` está generada; solo debe aplicarse a la instancia Docker local que cada integrante configure y valide.

## Arquitectura

```text
PuntoVenta.Domain (entidades + contratos de repositorio)
                 ↑
PuntoVenta.Application (transacciones y generación de números de factura)
                 ↑
PuntoVenta.Infrastructure (EF Core, SQL Server, repositorios y migraciones)
                 ↑
PuntoVenta.Web (composition root en Program.cs)
```

Se conservan los cuatro proyectos y las referencias Onion aprobadas: Domain no depende de otros proyectos; Application referencia Domain; Infrastructure referencia Domain y Application; Web referencia Application e Infrastructure para registrar servicios. Los controladores no usan `AppDbContext`.

## Relaciones y restricciones

```text
Categoria 1 ── N Producto
Cliente   1 ── N Venta
Venta     1 ── N DetalleVenta
Producto  1 ── N DetalleVenta
Venta     1 ── 1 Factura
```

| Tabla | Claves y relaciones | Restricciones importantes |
|---|---|---|
| `Categoria` | `Id int IDENTITY` | Nombre obligatorio; descripción opcional; no se elimina si tiene productos. |
| `Cliente` | `Id int IDENTITY` | Nombre obligatorio; datos de contacto opcionales; no se elimina si tiene ventas. |
| `Producto` | `Id int IDENTITY`, `CategoriaId` | Precio y stock no negativos; `RowVersion` para concurrencia; eliminación restrictiva si aparece en ventas. |
| `Venta` | `Id int IDENTITY`, `ClienteId` | Total no negativo; contiene detalles; eliminación restrictiva. |
| `DetalleVenta` | `VentaId`, `ProductoId` | Cantidad positiva, precio y subtotal no negativos; producto único por venta. |
| `Factura` | `Id int IDENTITY`, `VentaId` | Número y venta únicos; total no negativo. |

La aplicación debe agrupar líneas repetidas del mismo producto y validar el stock acumulado antes de guardar una venta.

## Transacciones, concurrencia y facturas

`Producto.RowVersion` habilita concurrencia optimista. Si otro proceso modifica el producto después de una lectura, Infrastructure traduce el error de EF a `ConflictoConcurrenciaException`; la aplicación debe recargar y validar, no sobrescribir el stock.

`IUnitOfWork` e `IAppTransaction` abstraen guardar, iniciar, confirmar y revertir transacciones sin tipos de EF en Application. Una transacción no confirmada se revierte al disponerla.

La secuencia SQL Server `dbo.FacturaNumeroSeq` produce números `FAC-000001` y el índice único evita duplicados. Las secuencias no son transaccionales: una operación fallida puede dejar un salto en la numeración.

## Docker para el equipo

El archivo único `compose.yaml` define SQL Server 2022 Developer, el puerto local `127.0.0.1:14333` y un volumen nombrado. No publica el servidor a la red. El bootstrap requiere Bash y Python 3. El ejemplo de variables está en `local-config/sqlserver-variables.example`; cada integrante lo copia manualmente al `.env` local y coloca valores propios. `.env` está excluido por `.gitignore` y no se debe compartir.

El grupo comparte la configuración, el script de bootstrap, las migraciones y los datos ficticios del seed. **No comparte el volumen ni los registros**: cada integrante tiene una base local. El tag `2022-latest` mantiene la familia SQL Server 2022; el equipo debe coordinar cuándo actualizar la imagen.

Antes de iniciar el contenedor, cada integrante debe revisar la licencia de SQL Server Developer y aceptar sus términos en su entorno local. Solo entonces configura `ACCEPT_EULA=Y`. `MSSQL_PID=Developer` es para desarrollo/pruebas, no para producción.

### Preparación y arranque

1. Copiar la plantilla de variables a `.env` en la raíz.
2. Revisar/aceptar la licencia y configurar `ACCEPT_EULA=Y`.
3. Generar contraseñas locales distintas para `MSSQL_SA_PASSWORD` y `PUNTO_DB_PASSWORD`. El bootstrap espera `Aa1!` seguido de 48 caracteres hexadecimales; en Bash se puede generar con `openssl rand -hex 24` y antepone `Aa1!` al resultado.
4. Iniciar y revisar el servicio:

   ```bash
   docker compose up -d sqlserver
   docker compose ps
   docker compose logs --tail=50 sqlserver
   ```

5. Crear `PuntoVentaDb` y el usuario de desarrollo:

   ```bash
   bash scripts/bootstrap-database.sh
   ```

   El script crea la base solo si no existe. `puntoventa_app` queda limitado a esa base local con lectura/escritura y permisos DDL para migraciones de desarrollo. `sa` se usa solo para bootstrap y no es la identidad de la aplicación.

6. Configurar User Secrets del proyecto Web con el valor de `PUNTO_DB_PASSWORD`:

   ```bash
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,14333;Database=PuntoVentaDb;User Id=puntoventa_app;Password=<PUNTO_DB_PASSWORD>;Encrypt=True;TrustServerCertificate=True" --project PuntoVenta.Web
   ```

   Reemplaza el marcador en tu terminal; no pegues la contraseña en documentación o chat.

7. Aplicar la migración inicial a tu base local:

   ```bash
   dotnet ef database update --project PuntoVenta.Infrastructure --startup-project PuntoVenta.Web
   ```

La aplicación lee User Secrets en Development. `AppDbContextFactory` comparte el `UserSecretsId` de Web para que los comandos de EF usen el mismo secreto; `ConnectionStrings__DefaultConnection` del entorno tiene prioridad. Sin ninguna configuración, operaciones de modelo EF siguen sin abrir una conexión.

### Detener el servicio

```bash
docker compose down
```

El volumen se conserva. **No uses `docker compose down -v` sin querer eliminar la base local**; ese comando borra los datos persistidos.

## Configuración por entorno y seguridad

- Desarrollo local: .NET User Secrets para `ConnectionStrings:DefaultConnection`; variables de entorno para Compose.
- Otros entornos: `ConnectionStrings__DefaultConnection` mediante el gestor de secretos del entorno.
- `sa`: solo inicialización/administración local; no se usa como usuario de la aplicación.
- `puntoventa_app`: lectura/escritura y DDL solo en la base local para permitir migraciones. En producción conviene separar el usuario de runtime del migrador.
- No guardar cadenas reales en `appsettings.json`, `.env.example`, documentación ni Git.

## Generar y verificar migraciones

La herramienta EF está fijada en 10.0.14. Generar una migración no la aplica:

```bash
dotnet tool restore
dotnet restore PuntoVenta.sln
dotnet ef migrations add NombreMigracion --project PuntoVenta.Infrastructure --startup-project PuntoVenta.Web --output-dir Data/Migrations
```

Para comprobar que el modelo no requiere una nueva migración:

```bash
dotnet ef migrations has-pending-model-changes --project PuntoVenta.Infrastructure --startup-project PuntoVenta.Web
```

`InitialCreate` contiene datos ficticios deterministas mediante `HasData`. La tabla de historial de EF evita insertar el seed de nuevo cuando esa migración ya fue aplicada.

## Estado y límites

Las entidades, relaciones, restricciones, seed y migración inicial están implementados. La configuración Compose y el bootstrap local están en el repositorio. Aplicar `InitialCreate` crea el esquema únicamente en el SQL Server Docker local seleccionado. Las pruebas de venta/concurrencia requieren un servicio de ventas futuro y no forman parte de esta fase.
