# PuntoVenta database infrastructure

This note records the implemented Code First design for SQL Server. The initial migration is generated from the EF model but is **not applied** until the group confirms its SQL Server instance. No connection string or credential is committed.

## Architecture

```text
PuntoVenta.Domain (entities + repository contracts)
                 ↑
PuntoVenta.Application (transaction and invoice-number abstractions)
                 ↑
PuntoVenta.Infrastructure (EF Core, SQL Server, repositories, migration)
                 ↑
PuntoVenta.Web (Program.cs composition root)
```

Project references stay Onion: Domain has none; Application references Domain; Infrastructure references Domain and Application; Web references Application and Infrastructure only for DI registration. Controllers do not use `AppDbContext`.

## Entity relationship diagram

```text
Categoria 1 ── N Producto
Cliente   1 ── N Venta
Venta     1 ── N DetalleVenta
Producto  1 ── N DetalleVenta
Venta     1 ── 1 Factura
```

## Tables and integrity

| Table | Key / foreign keys | Important columns and constraints |
|---|---|---|
| Categoria | `Id int IDENTITY` | `Nombre nvarchar(100) NOT NULL`; optional `Descripcion nvarchar(250)`; delete restricted when products exist. |
| Cliente | `Id int IDENTITY` | `Nombre nvarchar(150) NOT NULL`; optional `CedulaORnc`, `Telefono`, `Correo`; delete restricted when sales exist. |
| Producto | `Id int IDENTITY`; required `CategoriaId` | `Precio decimal(18,2)`, `Stock int`, SQL Server `RowVersion`; checks price and stock are nonnegative; delete restricted when referenced by sales. |
| Venta | `Id int IDENTITY`; required `ClienteId` | `Fecha datetime2`; `Total decimal(18,2) >= 0`; related details and one invoice; deletes restricted. |
| DetalleVenta | `Id int IDENTITY`; required `VentaId`, `ProductoId` | `Cantidad int > 0`; historical `PrecioUnitario decimal(18,2) >= 0`; `Subtotal decimal(18,2) >= 0`; unique `(VentaId, ProductoId)`. |
| Factura | `Id int IDENTITY`; required `VentaId` | unique `Numero`; unique `VentaId`; `Fecha datetime2`; `Total decimal(18,2) >= 0`. |

Application must group repeated product lines before persistence and validate accumulated quantities against current stock. This is product availability on the catalog, not a separate inventory module.

## Concurrency, transactions, and invoice numbers

`Producto.RowVersion` enables optimistic concurrency. SQL Server changes the token on updates; if two users read the same product and one changes stock first, the other save raises an EF concurrency exception. Infrastructure translates it to `ConflictoConcurrenciaException`; the application must ask the user to reload/revalidate rather than overwrite stock. CHECK constraints also reject negative stock.

`IUnitOfWork` and `IAppTransaction` in Application expose begin/save/commit/rollback without EF types. Infrastructure implements them using one EF transaction. Disposing an uncommitted transaction rolls it back. A future sale service must add the sale, details, stock changes and invoice inside that same transaction and commit only after all succeed.

Invoice numbers use SQL Server sequence `dbo.FacturaNumeroSeq`, formatted `FAC-{number:D6}`, plus a unique database index. SQL Server sequences are concurrency-safe but not transactional; failed operations can consume a value and leave a gap. The ITLA brief requests a correlativo but does not explicitly forbid gaps; strict no-gap numbering would require a separately approved serialized counter design.

## Local connection configuration

.NET User Secrets is the primary local development store. `WebApplication.CreateBuilder` loads it in Development because `PuntoVenta.Web` has a `UserSecretsId`. Environment variables can override it in other environments. Do not add real connection data to `appsettings.json` or commit secrets.

Initialize once and set a connection string only after confirming the server/account with the group:

```bash
dotnet user-secrets init --project PuntoVenta.Web
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<confirmed-connection-string>" --project PuntoVenta.Web
```

For other environments, provide `ConnectionStrings__DefaultConnection` via the environment's secret manager. No SQL Server host or password is assumed in the code.

- **Windows integrated authentication:** prefer `Integrated Security=True` when the app and SQL Server run in a supported Windows environment and the Windows identity has least-privilege database grants.
- **SQL authentication:** use a dedicated non-`sa` account with only the required application/migration permissions; supply its password via User Secrets or the environment secret store.

## EF Core commands

The repository pins `dotnet-ef` and EF Core packages to 10.0.14. Restore tools and packages, then generate the migration (this does not apply it):

```bash
dotnet tool restore
dotnet restore PuntoVenta.sln
dotnet ef migrations add InitialCreate \
  --project PuntoVenta.Infrastructure \
  --startup-project PuntoVenta.Web \
  --output-dir Data/Migrations
```

The design-time factory uses the SQL Server provider without a server/connection string, so model migration generation does not contact a database. **Do not run this until the group confirms its actual server:**

```bash
dotnet ef database update \
  --project PuntoVenta.Infrastructure \
  --startup-project PuntoVenta.Web
```

That command applies schema changes to the configured database. No update was run as part of this phase.

## Security and verification notes

- `.gitignore` excludes local settings, environment secrets, private keys/certificates and database backups; `bin`/`obj` remain ignored by the .NET template rules.
- `Microsoft.Data.SqlClient` is pinned to 6.1.8; the restore resolved `System.Security.Cryptography.Pkcs` 9.0.21. `dotnet list package --vulnerable --include-transitive` reported no vulnerable packages for Infrastructure or Web.
- `HasData` uses deterministic IDs and fictional records. EF emits those values in the migration; EF's migration history prevents applying that migration twice and duplicating its seed rows.
- Migration generation/build can verify the EF model without a SQL Server instance. Live schema application and integration/concurrent-sale tests remain pending instance confirmation and a future sale implementation.

## Ticket status

| Ticket | Current evidence |
|---|---|
| T-DB-001 | Verified: all four projects built successfully after adding entities/contracts. |
| T-DB-002 | Verified: build succeeded; 6 Scoped registrations, 7 check constraints, 3 unique-index declarations; controllers have no DbContext reference; Domain has no EF reference. |
| T-DB-003 | Verified: User Secrets ID, fixed fictional seed and `InitialCreate` generated; idempotent SQL saved at `docs/database-initial-create.sql` and inspected; `has-pending-model-changes` reports no differences; full build passed with 0 warnings/errors; package audits found no vulnerable packages for Infrastructure/Web; PDF/doc checks passed. No database migration applied because the instance is unconfirmed. |

## Suggested commits

- `feat(domain): add POS entities and persistence contracts`
- `feat(infrastructure): configure SQL Server persistence`
- `feat(database): add seed and initial migration`
