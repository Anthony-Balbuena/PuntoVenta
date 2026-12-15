Database infrastructure for PuntoVenta, implemented in the three user-defined tickets.
Scope is the approved ITLA database/domain/infrastructure phase; SQL Server migration application and GitHub delivery remain withheld.

## Specs

1. **S1 — Architecture (T-DB-001/T-DB-002).** User wording: “La solución debe mantener exactamente cuatro proyectos principales: PuntoVenta.Domain. PuntoVenta.Application. PuntoVenta.Infrastructure. PuntoVenta.Web. Las referencias deben respetar las siguientes reglas: Domain no referencia otros proyectos; Application referencia únicamente Domain; Infrastructure referencia Domain y Application; Web referencia Application e Infrastructure, utilizando Infrastructure únicamente para el registro de dependencias.” Also: “Ubica las entidades y las interfaces de repositorios en Domain. Ubica los servicios, interfaces de servicios, reglas de negocio y ViewModels funcionales en Application, tal como exige el profesor. Ubica AppDbContext, Fluent API, repositorios, migraciones, Seed Data y las implementaciones de persistencia en Infrastructure. Conserva Program.cs como Composition Root de la aplicación.”
2. **S2 — Entities and columns (T-DB-001).** User wording: “Implementa las seis entidades: Categoria. Cliente. Producto. Venta. DetalleVenta. Factura.” “Claves primarias int generadas mediante IDENTITY. Claves foráneas obligatorias. Montos monetarios decimal(18,2). Fechas datetime2. Stock y cantidades de tipo int. Nombre del cliente obligatorio. Cédula o RNC, teléfono y correo opcionales. Precio histórico almacenado en DetalleVenta.PrecioUnitario.” The six entities, fields, types, and relations in `docs/database-config.pdf` remain the approved schema reference.
3. **S3 — Duplicate sale lines and indexes (T-DB-001/T-DB-002).** User wording: “Índice único en Factura.Numero. Índice único en Factura.VentaId. Índice único compuesto en DetalleVenta(VentaId, ProductoId). Las líneas repetidas de un mismo producto deben agruparse y sus cantidades acumuladas deben validarse contra el stock disponible. No implementar un módulo independiente de inventario.”
4. **S4 — Referential integrity (T-DB-002).** User wording: “Configura explícitamente las relaciones mediante Fluent API. Utiliza comportamientos de eliminación restrictivos para impedir: Eliminar categorías con productos asociados. Eliminar clientes con ventas registradas. Eliminar productos presentes en ventas. Eliminar ventas confirmadas y sus registros asociados desde la aplicación. No utilices eliminaciones en cascada que puedan destruir el historial comercial.”
5. **S5 — Database constraints (T-DB-002).** User wording: “Implementa CHECK constraints en SQL Server para garantizar: Producto.Stock >= 0. Producto.Precio >= 0. DetalleVenta.Cantidad > 0. DetalleVenta.PrecioUnitario >= 0. DetalleVenta.Subtotal >= 0. Venta.Total >= 0. Factura.Total >= 0. Mantén las validaciones de negocio correspondientes en Application. Utiliza DataAnnotations en español para los ViewModels cuando corresponda.”
6. **S6 — Concurrency (T-DB-002).** User wording: “Agrega una propiedad RowVersion a Producto y configúrala como token de concurrencia optimista mediante EF Core y SQL Server. Diseña la infraestructura para que las futuras operaciones de venta puedan manejar DbUpdateConcurrencyException sin permitir inconsistencias de stock. Documenta cómo se comportará el sistema cuando dos usuarios intenten vender simultáneamente un mismo producto.”
7. **S7 — Transaction abstraction (T-DB-002).** User wording: “Diseña las abstracciones necesarias para que Application pueda coordinar una operación de venta sin depender directamente de EF Core. La implementación de Infrastructure debe permitir guardar en una única transacción: Venta. Detalles de venta. Descuento de stock. Factura. Si alguna operación falla, todos los cambios deben revertirse. No implementes todavía las pantallas completas ni el módulo funcional de ventas. En esta fase únicamente prepara la infraestructura necesaria.”
8. **S8 — Invoice number generation (T-DB-002).** User wording: “Diseña un mecanismo seguro frente a concurrencia para generar números con el formato: FAC-000001, FAC-000002, FAC-000003. Utiliza preferiblemente una SEQUENCE de SQL Server y un índice único. No utilices MAX + 1 sin protección transaccional. Documenta que una secuencia puede producir saltos numéricos ante operaciones fallidas. Si interpretas que el requisito del ITLA exige numeración estrictamente consecutiva sin saltos, presenta una alternativa antes de implementarla.”
9. **S9 — Secure connection configuration (T-DB-003).** User wording: “Utiliza .NET User Secrets como mecanismo principal para almacenar credenciales locales de desarrollo. Permite variables de entorno para otros entornos de ejecución. No publiques: Contraseñas reales. Connection strings con credenciales. Archivos de configuración sensibles. Certificados privados. API keys. Archivos binarios de bases de datos. Directorios bin y obj. Revisa y actualiza .gitignore. No utilices sa como usuario predeterminado de la aplicación. Documenta alternativas de autenticación integrada de Windows y autenticación SQL con permisos limitados. No configures una instancia de SQL Server inventada. Si necesitas conocer la instancia disponible, solicita confirmación antes de aplicar la migración.”
10. **S10 — Reproducible seed (T-DB-003).** User wording: “Implementa datos iniciales mínimos, ficticios y reproducibles para: Categorías. Productos. Clientes. No utilices datos personales reales. El Seed Data debe ser idempotente y no duplicar registros al ejecutar nuevamente la inicialización.”
11. **S11 — Scope and order (T-DB-001/T-DB-002/T-DB-003).** User wording: “Antes de modificar archivos: 1. Inspecciona la estructura actual del repositorio. 2. Identifica los archivos existentes que pueden reutilizarse. 3. Verifica las referencias entre proyectos. 4. Confirma las versiones de .NET y EF Core. 5. Identifica posibles conflictos con la configuración actual. No elimines archivos existentes sin justificación. No agregues React, Angular, PostgreSQL, microservicios, CQRS, autenticación ni módulos adicionales que no sean requeridos para esta fase. No implementes reportes ni anulación de ventas. Divide el trabajo en tres tickets: T-DB-001 — Entidades de dominio, interfaces y relaciones. T-DB-002 — AppDbContext, Fluent API, repositorios, concurrencia y registro de dependencias. T-DB-003 — Seed Data, migración inicial y validación de infraestructura. Ejecuta los tickets en orden y verifica cada resultado antes de continuar.”
12. **S12 — Acceptance and safety boundaries.** User wording: “La implementación debe cumplir con: Compilación exitosa mediante dotnet build. Referencias correctas entre los cuatro proyectos. Seis entidades funcionales. Relaciones y restricciones correctamente configuradas. Registro de DbContext y repositorios con tiempo de vida Scoped. Migración inicial generada correctamente. Configuración de conexión sin exposición de secretos. Seed Data reproducible. Ausencia de acceso directo a DbContext desde los controladores. No apliques la migración a ninguna base de datos hasta que confirme la instancia de SQL Server. No ejecutes comandos destructivos, no elimines bases de datos y no realices push directo a main. Trabaja en una rama independiente denominada feature/database-infrastructure, o reutiliza una rama equivalente si ya existe.”
13. **S13 — Delivery evidence.** User wording: “Al finalizar, presenta: Resumen de archivos creados y modificados. Estructura actualizada de la solución. Diagrama entidad-relación. Tabla de entidades, claves y restricciones. Explicación de las decisiones arquitectónicas. Comandos exactos para configurar SQL Server, User Secrets y EF Core. Comandos para generar y aplicar migraciones. Resultados reales de compilación y pruebas ejecutadas. Riesgos, errores encontrados y decisiones pendientes. Tabla de seguimiento de los tres tickets con estados y evidencias verificables. Propuesta de mensajes de commit. No marques como completada ninguna actividad que no haya sido ejecutada y verificada. El objetivo es construir una infraestructura académicamente correcta, segura, reproducible y suficientemente sencilla para explicar durante la evaluación individual del ITLA.”

## Tasks

- T-DB-001 — S1-S3, route: inline; add six Domain entities and repository contracts plus Application transaction contracts; verified `dotnet build PuntoVenta.sln --no-restore` (all four projects, 0 warnings/errors); commit proposal: `feat(domain): add POS entities and persistence contracts` (commit not yet created).
- T-DB-002 — S1, S3-S8, route: inline; add EF Core SQL Server persistence, explicit mappings/constraints, repositories, concurrency, invoice sequence, transaction implementation, and Scoped DI; verified build and structural checks (6 Scoped registrations, 7 CHECK constraints, 3 unique indexes, no DbContext in Controllers or EF in Domain); commit proposal: `feat(infrastructure): configure SQL Server persistence` (commit not yet created).
- T-DB-003 — S9-S13, route: inline; configure User Secrets/environment loading, secure ignore rules, reproducible seed, design-time migration generation without applying it, operational documentation, and verification; verified build, migration/script, model snapshot and credential exclusions; commit proposal: `feat(database): add seed and initial migration` (commit not yet created).

## Log

### L1 — Original user request

# APROBACIÓN CONDICIONADA — DATABASE DESIGN & INFRASTRUCTURE

He realizado una revisión técnica independiente del documento `database-config.pdf`, comparándolo con los requisitos originales del proyecto final de Punto de Venta del ITLA.

El diseño relacional de las seis entidades queda aprobado, sujeto a las siguientes correcciones y especificaciones.

## 1. Objetivo

Implementar el módulo de dominio, persistencia e infraestructura de la base de datos utilizando:

- .NET 10.
- ASP.NET Core MVC.
- Entity Framework Core 10.
- SQL Server.
- Code First.
- Onion Architecture.
- Dependency Injection.
- Git y GitHub.

Respeta estrictamente el documento original del ITLA como fuente principal de requisitos.

## 2. Restricciones arquitectónicas

La solución debe mantener exactamente cuatro proyectos principales:

- PuntoVenta.Domain.
- PuntoVenta.Application.
- PuntoVenta.Infrastructure.
- PuntoVenta.Web.

Las referencias deben respetar las siguientes reglas:

- Domain no referencia otros proyectos.
- Application referencia únicamente Domain.
- Infrastructure referencia Domain y Application.
- Web referencia Application e Infrastructure, utilizando Infrastructure únicamente para el registro de dependencias.

Los controladores no deben acceder directamente a DbContext ni a las implementaciones de repositorios.

Ubica las entidades y las interfaces de repositorios en Domain.

Ubica los servicios, interfaces de servicios, reglas de negocio y ViewModels funcionales en Application, tal como exige el profesor.

Ubica AppDbContext, Fluent API, repositorios, migraciones, Seed Data y las implementaciones de persistencia en Infrastructure.

Conserva Program.cs como Composition Root de la aplicación.

## 3. Modelo de datos aprobado

Implementa las seis entidades:

- Categoria.
- Cliente.
- Producto.
- Venta.
- DetalleVenta.
- Factura.

Conserva las columnas, tipos de datos y relaciones definidos en database-config.pdf, incorporando las siguientes especificaciones:

- Claves primarias int generadas mediante IDENTITY.
- Claves foráneas obligatorias.
- Montos monetarios decimal(18,2).
- Fechas datetime2.
- Stock y cantidades de tipo int.
- Nombre del cliente obligatorio.
- Cédula o RNC, teléfono y correo opcionales.
- Precio histórico almacenado en DetalleVenta.PrecioUnitario.
- Índice único en Factura.Numero.
- Índice único en Factura.VentaId.
- Índice único compuesto en DetalleVenta(VentaId, ProductoId).

Las líneas repetidas de un mismo producto deben agruparse y sus cantidades acumuladas deben validarse contra el stock disponible.

No implementar un módulo independiente de inventario.

## 4. Integridad referencial

Configura explícitamente las relaciones mediante Fluent API.

Utiliza comportamientos de eliminación restrictivos para impedir:

- Eliminar categorías con productos asociados.
- Eliminar clientes con ventas registradas.
- Eliminar productos presentes en ventas.
- Eliminar ventas confirmadas y sus registros asociados desde la aplicación.

No utilices eliminaciones en cascada que puedan destruir el historial comercial.

## 5. Restricciones de integridad

Implementa CHECK constraints en SQL Server para garantizar:

- Producto.Stock >= 0.
- Producto.Precio >= 0.
- DetalleVenta.Cantidad > 0.
- DetalleVenta.PrecioUnitario >= 0.
- DetalleVenta.Subtotal >= 0.
- Venta.Total >= 0.
- Factura.Total >= 0.

Mantén las validaciones de negocio correspondientes en Application.

Utiliza DataAnnotations en español para los ViewModels cuando corresponda.

## 6. Control de concurrencia

Agrega una propiedad RowVersion a Producto y configúrala como token de concurrencia optimista mediante EF Core y SQL Server.

Diseña la infraestructura para que las futuras operaciones de venta puedan manejar DbUpdateConcurrencyException sin permitir inconsistencias de stock.

Documenta cómo se comportará el sistema cuando dos usuarios intenten vender simultáneamente un mismo producto.

## 7. Integridad transaccional

Diseña las abstracciones necesarias para que Application pueda coordinar una operación de venta sin depender directamente de EF Core.

La implementación de Infrastructure debe permitir guardar en una única transacción:

- Venta.
- Detalles de venta.
- Descuento de stock.
- Factura.

Si alguna operación falla, todos los cambios deben revertirse.

No implementes todavía las pantallas completas ni el módulo funcional de ventas. En esta fase únicamente prepara la infraestructura necesaria.

## 8. Numeración de facturas

Diseña un mecanismo seguro frente a concurrencia para generar números con el formato:

FAC-000001

FAC-000002

FAC-000003

Utiliza preferiblemente una SEQUENCE de SQL Server y un índice único.

No utilices MAX + 1 sin protección transaccional.

Documenta que una secuencia puede producir saltos numéricos ante operaciones fallidas. Si interpretas que el requisito del ITLA exige numeración estrictamente consecutiva sin saltos, presenta una alternativa antes de implementarla.

## 9. Seguridad de la configuración

Utiliza .NET User Secrets como mecanismo principal para almacenar credenciales locales de desarrollo.

Permite variables de entorno para otros entornos de ejecución.

No publiques:

- Contraseñas reales.
- Connection strings con credenciales.
- Archivos de configuración sensibles.
- Certificados privados.
- API keys.
- Archivos binarios de bases de datos.
- Directorios bin y obj.

Revisa y actualiza .gitignore.

No utilices sa como usuario predeterminado de la aplicación. Documenta alternativas de autenticación integrada de Windows y autenticación SQL con permisos limitados.

No configures una instancia de SQL Server inventada. Si necesitas conocer la instancia disponible, solicita confirmación antes de aplicar la migración.

## 10. Seed Data

Implementa datos iniciales mínimos, ficticios y reproducibles para:

- Categorías.
- Productos.
- Clientes.

No utilices datos personales reales.

El Seed Data debe ser idempotente y no duplicar registros al ejecutar nuevamente la inicialización.

## 11. Alcance y metodología de trabajo

Antes de modificar archivos:

1. Inspecciona la estructura actual del repositorio.
2. Identifica los archivos existentes que pueden reutilizarse.
3. Verifica las referencias entre proyectos.
4. Confirma las versiones de .NET y EF Core.
5. Identifica posibles conflictos con la configuración actual.

No elimines archivos existentes sin justificación.

No agregues React, Angular, PostgreSQL, microservicios, CQRS, autenticación ni módulos adicionales que no sean requeridos para esta fase.

No implementes reportes ni anulación de ventas.

Divide el trabajo en tres tickets:

T-DB-001 — Entidades de dominio, interfaces y relaciones.

T-DB-002 — AppDbContext, Fluent API, repositorios, concurrencia y registro de dependencias.

T-DB-003 — Seed Data, migración inicial y validación de infraestructura.

Ejecuta los tickets en orden y verifica cada resultado antes de continuar.

## 12. Criterios de aceptación

La implementación debe cumplir con:

- Compilación exitosa mediante dotnet build.
- Referencias correctas entre los cuatro proyectos.
- Seis entidades funcionales.
- Relaciones y restricciones correctamente configuradas.
- Registro de DbContext y repositorios con tiempo de vida Scoped.
- Migración inicial generada correctamente.
- Configuración de conexión sin exposición de secretos.
- Seed Data reproducible.
- Ausencia de acceso directo a DbContext desde los controladores.

No apliques la migración a ninguna base de datos hasta que confirme la instancia de SQL Server.

No ejecutes comandos destructivos, no elimines bases de datos y no realices push directo a main.

Trabaja en una rama independiente denominada feature/database-infrastructure, o reutiliza una rama equivalente si ya existe.

## 13. Entregables

Al finalizar, presenta:

- Resumen de archivos creados y modificados.
- Estructura actualizada de la solución.
- Diagrama entidad-relación.
- Tabla de entidades, claves y restricciones.
- Explicación de las decisiones arquitectónicas.
- Comandos exactos para configurar SQL Server, User Secrets y EF Core.
- Comandos para generar y aplicar migraciones.
- Resultados reales de compilación y pruebas ejecutadas.
- Riesgos, errores encontrados y decisiones pendientes.
- Tabla de seguimiento de los tres tickets con estados y evidencias verificables.
- Propuesta de mensajes de commit.

No marques como completada ninguna actividad que no haya sido ejecutada y verificada.

El objetivo es construir una infraestructura académicamente correcta, segura, reproducible y suficientemente sencilla para explicar durante la evaluación individual del ITLA.

### L2 — T-DB-001 verification

Observed `dotnet build PuntoVenta.sln --no-restore` exit code 0. Domain, Application, Infrastructure and Web compiled; 0 warnings and 0 errors. The initial synchronous invocation exceeded 30 seconds after the first three outputs, so it was run once in the background and completed successfully in 43.15 seconds. No tests were applicable to passive entity/interface declarations; structural build was the verification. T-DB-001 is verified; no commit has been created yet.

### L3 — T-DB-002 verification

`dotnet restore PuntoVenta.sln && dotnet build PuntoVenta.sln --no-restore` exited 0: all four projects built, 0 warnings/errors. Structural check confirmed 6 `AddScoped` registrations, 7 CHECK constraints, 3 unique-index declarations, no `AppDbContext` reference from Web controllers, and no EF Core reference from Domain. `dotnet list package --vulnerable --include-transitive` reported no vulnerable packages for Infrastructure or Web after updating Microsoft.Data.SqlClient to 6.1.8 (resolved Pkcs 9.0.21). T-DB-002 verified; migration application remains prohibited pending instance confirmation. No commit created yet.

### L4 — T-DB-003 verification

User Secrets ID initialized; no connection secret written. Fixed fictional seed and `InitialCreate` migration generated. `dotnet ef migrations script --idempotent` generated `docs/database-initial-create.sql` (7,772 bytes); checks confirmed the sequence, stock check, compound unique index and seed text, and absence of host/user/password strings. The generated C# migration was read and confirmed IDENTITY, rowversion, all expected CHECK constraints and five restrictive foreign keys. `dotnet ef migrations has-pending-model-changes` reported no model changes. Final `dotnet build PuntoVenta.sln --no-restore` exited 0 with 0 warnings/errors. NuGet audits for Infrastructure and Web reported no vulnerable packages. Independent verification returned S9 PASS and S12 PASS with parent-output caveat; its S13 concern (SQL script not persisted) was resolved by storing and checking the script. No SQL Server instance was confirmed; `database update` was not run. No commit or push was made.

Autorizo la implementación de esta fase bajo las condiciones anteriores.
