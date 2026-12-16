# PuntoVenta ITLA

Sistema académico de punto de venta desarrollado con ASP.NET Core MVC y .NET 10. La solución mantiene cuatro proyectos con arquitectura Onion.

## Estructura

- `PuntoVenta.Domain`: entidades e interfaces del dominio.
- `PuntoVenta.Application`: contratos y reglas de aplicación.
- `PuntoVenta.Infrastructure`: EF Core, SQL Server, repositorios y migraciones.
- `PuntoVenta.Web`: aplicación MVC y composición de dependencias.

Los controladores no acceden directamente a `AppDbContext`.

## Requisitos

- .NET SDK 10.
- Docker Engine o Docker Desktop con Docker Compose v2 o posterior.
- Bash (Linux, Git Bash o WSL) y Python 3 para ejecutar `scripts/bootstrap-database.sh`.

## Preparar SQL Server local

Cada integrante ejecuta estos pasos en su propia computadora. El equipo comparte `compose.yaml` y el esquema de la base, pero **cada computadora tiene su propio contenedor, volumen y datos**.

1. Copia `local-config/sqlserver-variables.example` al archivo local `.env` en la raíz del repositorio. No subas `.env` a Git.
2. Revisa la licencia de SQL Server Developer. Solo después de aceptarla, configura `ACCEPT_EULA=Y` en el archivo local.
3. Reemplaza las contraseñas de ejemplo por valores locales fuertes. Para cada una, genera `Aa1!` seguido de 48 dígitos hexadecimales aleatorios, por ejemplo con `openssl rand -hex 24` y antepone `Aa1!` al resultado. Usa un valor para `MSSQL_SA_PASSWORD` y otro para `PUNTO_DB_PASSWORD`.
4. Inicia el servicio y prepara la base y el usuario de desarrollo:

   ```bash
   docker compose up -d sqlserver
   docker compose ps
   bash scripts/bootstrap-database.sh
   ```

   El script crea `PuntoVentaDb` si no existe y configura `puntoventa_app`. `sa` se reserva para tareas administrativas de inicialización; no es el usuario de la aplicación.

5. Guarda la conexión de la aplicación en User Secrets, sustituyendo `<PUNTO_DB_PASSWORD>` por el secreto local del paso 3:

   ```bash
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,14333;Database=PuntoVentaDb;User Id=puntoventa_app;Password=<PUNTO_DB_PASSWORD>;Encrypt=True;TrustServerCertificate=True" --project PuntoVenta.Web
   ```

6. Aplica el esquema inicial en **tu base local de Docker** y ejecuta la aplicación:

   ```bash
   dotnet ef database update --project PuntoVenta.Infrastructure --startup-project PuntoVenta.Web
   dotnet run --project PuntoVenta.Web
   ```

### Arranque diario

Después de completar la configuración inicial, inicia SQL Server y la aplicación con un solo comando:

```bash
./scripts/run-local.sh
```

El script espera a que el healthcheck de SQL Server esté listo y luego abre la aplicación en `http://localhost:5077`. Deja el contenedor activo al cerrar la aplicación; `docker compose down` lo detiene y conserva los datos. El script no repite el bootstrap ni aplica migraciones automáticamente: el bootstrap puede cambiar la contraseña local existente y las migraciones se aplican al preparar la base o cuando cambia el esquema.

### Uso desde otro worktree

`.env` está ignorado por Git, así que cada checkout o worktree necesita su propio archivo local. Copialo desde un checkout ya configurado con permisos restrictivos o créalo desde `local-config/sqlserver-variables.example`; nunca lo agregues a Git. No incluyas valores secretos en comandos compartidos.

Docker Compose deriva por defecto el nombre del proyecto y del volumen del directorio del checkout. Un worktree distinto puede crear una base separada: preparala una sola vez con el bootstrap y la migración inicial. Además, solo un checkout puede usar el puerto local `14333` a la vez. Si está ocupado, detené el servicio SQL del otro checkout con `docker compose stop sqlserver` desde ese directorio; el volumen se conserva. No uses `docker compose down -v` para liberar el puerto.

`PuntoVenta.Infrastructure/Data/AppDbContextFactory.cs` lee ese mismo User Secrets store en Development. Las variables de entorno pueden sobrescribirlo en otros entornos.

## Detener SQL Server y conservar los datos

```bash
docker compose down
```

Ese comando detiene el contenedor y conserva el volumen. **No uses `docker compose down -v` para el trabajo normal**: elimina el volumen local y todos sus datos.

## Documentación

- [Infraestructura de base de datos y flujo de equipo](docs/database-infrastructure.md)
- [Configuración local](local-config/README.md)
