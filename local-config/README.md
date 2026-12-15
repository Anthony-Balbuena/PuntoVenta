# Configuración local de SQL Server

La configuración Docker es compartida por el grupo; las contraseñas y los datos son locales a cada integrante. El archivo `local-config/sqlserver-variables.example` contiene solo nombres de variables y valores de ejemplo.

## Requisitos

Para ejecutar `scripts/bootstrap-database.sh` necesitas Bash (Linux, Git Bash o WSL) y Python 3.

## Preparación

1. Copia `local-config/sqlserver-variables.example` a `.env` en la raíz del repositorio. `.env` está excluido por `.gitignore`; no lo compartas ni lo agregues a Git.
2. Lee la licencia de SQL Server Developer. Solo si la aceptas, cambia `ACCEPT_EULA` a `Y` en tu `.env`.
3. Genera dos contraseñas locales distintas para `MSSQL_SA_PASSWORD` y `PUNTO_DB_PASSWORD`. El script requiere el formato `Aa1!` más 48 caracteres hexadecimales para evitar problemas de escape en el bootstrap.
4. Enciende SQL Server y crea la base/usuario local:

   ```bash
   docker compose up -d sqlserver
   docker compose ps
   bash scripts/bootstrap-database.sh
   ```

5. Configura la aplicación con User Secrets en el proyecto Web. Usa `puntoventa_app`, no `sa`:

   ```bash
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,14333;Database=PuntoVentaDb;User Id=puntoventa_app;Password=<PUNTO_DB_PASSWORD>;Encrypt=True;TrustServerCertificate=True" --project PuntoVenta.Web
   ```

## Permisos

El script crea un usuario `puntoventa_app` limitado a la base local `PuntoVentaDb`, con lectura/escritura y permisos DDL para que EF Core aplique migraciones de desarrollo. No tiene permisos de administrador del servidor. Para producción se debe separar el usuario de ejecución del usuario migrador.

La contraseña `MSSQL_SA_PASSWORD` sirve solo para el arranque y el bootstrap local. No la uses en la cadena de conexión de la aplicación.

## Equipo y datos

Cada integrante levanta su propio SQL Server y su propio volumen Docker. Compartir `compose.yaml`, migraciones y seed no comparte los registros entre computadoras. No envíes el archivo `.env` por el chat ni lo subas al repositorio; cada integrante genera sus propios secretos.

`docker compose down` conserva el volumen. `docker compose down -v` elimina los datos locales y no debe usarse como rutina.
