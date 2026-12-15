# Configuración de SQL Server en Docker para PuntoVenta

Alcance: Compose compartido por el grupo, secretos locales por integrante, permisos sin `sa` para la app, documentación en español y validación sin borrar datos existentes.
La base será local a cada Docker; compartir Compose no comparte el volumen ni los registros.

## Specs

1. **S1 — Solicitud original de Docker.** El usuario pidió: “Tiene que ser en docker, el sql vamos hacer la creacion y configuracion del docker dame un plan explicandome cada paso, teng en cuenta que es un trabajo en grupo, como se haria para que con uno confi de del docker”.
2. **S2 — Ejecución y lenguaje.** El usuario pidió: “GUarda en engram y haz el compact y luego ejecuta el plan qu me diste, otra cosa como los readme y la documentaicon va en spanish”. Manual compactación no disponible en esta interfaz; se guarda resumen en Engram.
3. **S3 — Restricciones ya autorizadas para esta fase.** Usar Compose compartido y secretos por desarrollador; no publicar contraseñas; no usar `sa` como usuario de la aplicación; no borrar volúmenes ni bases existentes; la migración inicial puede aplicarse únicamente a la instancia local Docker creada y validada bajo este plan.

## Tasks

- T-DKR-001 — S1/S3, route: inline; crear Compose y bootstrap reproducible, plantilla `local-config/sqlserver-variables.example` sin secretos y reglas de ignore; verificar configuración estática, no tocar volúmenes existentes; commit: `bbf16fd feat(docker): add shared SQL Server development stack`.
- T-DKR-002 — S2/S3, route: inline; conectar User Secrets/configuración de migraciones, traducir README y docs del proyecto al español, explicar operación grupal; verificar rutas y que no haya credenciales versionadas; commit: `399fd37 feat(database): wire EF secrets and document Docker setup`.
- T-DKR-003 — S1/S3, route: inline; levantar solo el servicio nuevo, comprobar salud, provisionar usuario de aplicación no-sa y aplicar `InitialCreate` a esa base local; validar tablas/seed, no borrar el volumen; commit proposal: `feat(database): initialize POS schema in Docker`.
- T-DKR-005 — S2/S3, route: dropped (hipótesis disproven); no se requiere cambio de código: Web e Infrastructure ya comparten el mismo `UserSecretsId`; no commit.
- T-DKR-004 — S3, route: inline; atender tres advisories no bloqueantes de la review cerrada: validar variables desconocidas sin ocultar errores, reportar UTF-8 inválido claramente y documentar Python 3; verificar entradas inválidas en aislamiento y no tocar `.env`; `Risk: item 2 (validación de configuración local con credenciales)`; commits: `5571f56 fix(security): validate Docker bootstrap settings` (implementación) y `5e1aa4a fix(security): preserve bootstrap EULA message` (corrección).

## Log

### L1 — Solicitudes originales

Tiene que ser en docker, el sql vamos hacer la creacion y configuracion del docker dame un plan explicandome cada paso, teng en cuenta que es un trabajo en grupo, como se haria para que con uno confi de del docker

GUarda en engram y haz el compact y luego ejecuta el plan qu me diste, otra cosa como los readme y la documentaicon va en spanish

### L2 — Decisiones y evidencia

- El usuario eligió la plantilla pública `local-config/sqlserver-variables.example` y continuar sin acceder a `.env`; esa ruta no contiene credenciales. La regla `.env` de `.gitignore` se verificó leyendo el archivo, no consultando el secreto.
- T-DKR-001 está en `bbf16fd` (hash vigente tras el rebase). Compose pasó `config --quiet` local con la plantilla; el bootstrap pasó `bash -n`; la verificación independiente confirmó roles acotados, usuario no-`sa` y ausencia de borrado de volumen. El entorno aislado del verificador carecía del plugin Compose, por lo que su validación CLI quedó incompleta.
- La fábrica EF pasó RED→GREEN con una cadena ficticia: `Database name: GreenProbe`, `Data source: localhost,14333`; no se abrió conexión. Build completo pasó con 0 advertencias/errores; `has-pending-model-changes` no encontró cambios; auditorías de Infrastructure/Web sin vulnerabilidades. Verificación independiente confirmó User Secrets solo en Development, variables de entorno prioritarias, modo offline y documentación en español.
- Ningún contenedor se inició ni se aplicó migración. La EULA y secretos locales todavía requieren configuración por cada integrante.

### L3 — Review nativa T-DKR-002

La review del rango `81b3567..ce7d436` cerró aprobada y quemó su autoridad; no concede entrega. El resultado incluyó tres findings informativos no bloqueantes: R2-001 sobre variables locales ignoradas, R3-001 sobre UTF-8 malformado y R4-001 sobre Python 3 no declarado. Se registra T-DKR-004 como seguimiento separado; la review cerrada no se reabre.

### L4 — Verificación T-DKR-004

- `python3 -m unittest discover -s tests -v`: 3 pruebas pasaron. Fixtures temporales validaron clave desconocida sin ejecutar su valor, UTF-8 inválido con error controlado y rechazo de EULA antes de invocar Docker.
- También pasaron `bash -n scripts/bootstrap-database.sh`, `docker compose --env-file local-config/sqlserver-variables.example config --quiet` y `git diff --check`. Python 3 consta en README, guía local y guía de infraestructura.
- La verificación independiente confirmó los casos. Su sonda de baseline consultó metadatos de `.env` en una copia aislada sin leer contenido ni modificarlo; el scratch temporal fue eliminado sin inspección.

### L5 — Corrección R3-001

El STATUS nativo indicó `corrected_candidate_unavailable`: cambiar el candidato y volver a consultar STATUS. Se restauró exactamente el mensaje de EULA histórico del base commit; el test exige la mención a `.env`. Las 3 pruebas, `bash -n` y `git diff --check` pasaron. No se accedió al archivo local de variables ni se inició Docker.

### L6 — Cierre T-DKR-004

La review nativa del rango `ce7d436..73e69b0` cerró aprobada tras targeted validation y acknowledgement; su autoridad quedó consumida, sin autorizar entrega. R4-001 permaneció como warning informativo no bloqueante, sin corrección en esa review y sin reintentarla. No se inició Docker ni se aplicó migración.

### L7 — Diagnóstico de migración T-DKR-003

SQL Server quedó saludable y el bootstrap creó `PuntoVentaDb`/`puntoventa_app`. `dotnet ef database update` compiló, pero falló antes de alterar el esquema porque la cadena de conexión no llegó al contexto de diseño. La variable de entorno no está configurada; una exploración inicial señaló un posible desajuste entre UserSecretsId. No se inspeccionaron `.env` ni el almacén de secretos.

### L8 — Readback de User Secrets

El readback de `PuntoVenta.Infrastructure/PuntoVenta.Infrastructure.csproj` y `PuntoVenta.Web/PuntoVenta.Web.csproj` confirmó que ambos declaran el mismo `UserSecretsId`; la hipótesis de mismatch se descarta y T-DKR-005 queda dropped sin cambios de código. La conexión no está disponible para el contexto de diseño; el usuario debe configurarla localmente en User Secrets Web o exportarla al proceso. El intento de worker terminó con `invalid_request` antes de ejecutar herramientas.

### L9 — Migración y build local verificados

El usuario configuró `ConnectionStrings:DefaultConnection` en User Secrets y reportó `dotnet ef database update` exitoso para `20261215004520_InitialCreate`. La consulta SQL local confirmó la fila en `__EFMigrationsHistory` y conteos seed: `Categoria` 2, `Cliente` 1, `Producto` 2; `DetalleVenta`, `Factura` y `Venta` vacías. `dotnet build` completó con 0 warnings y 0 errores. SQL Server y el volumen existente se preservaron. La contraseña de aplicación apareció en el chat; requiere rotación por el usuario antes de uso compartido.
