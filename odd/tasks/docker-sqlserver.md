# Configuración de SQL Server en Docker para PuntoVenta

Alcance: Compose compartido por el grupo, secretos locales por integrante, permisos sin `sa` para la app, documentación en español y validación sin borrar datos existentes.
La base será local a cada Docker; compartir Compose no comparte el volumen ni los registros.

## Specs

1. **S1 — Solicitud original de Docker.** El usuario pidió: “Tiene que ser en docker, el sql vamos hacer la creacion y configuracion del docker dame un plan explicandome cada paso, teng en cuenta que es un trabajo en grupo, como se haria para que con uno confi de del docker”.
2. **S2 — Ejecución y lenguaje.** El usuario pidió: “GUarda en engram y haz el compact y luego ejecuta el plan qu me diste, otra cosa como los readme y la documentaicon va en spanish”. Manual compactación no disponible en esta interfaz; se guarda resumen en Engram.
3. **S3 — Restricciones ya autorizadas para esta fase.** Usar Compose compartido y secretos por desarrollador; no publicar contraseñas; no usar `sa` como usuario de la aplicación; no borrar volúmenes ni bases existentes; la migración inicial puede aplicarse únicamente a la instancia local Docker creada y validada bajo este plan.

## Tasks

- T-DKR-001 — S1/S3, route: inline; crear Compose y bootstrap reproducible, `.env.example` sin secretos y reglas de ignore; verificar configuración estática, no tocar volúmenes existentes; commit proposal: `feat(docker): add shared SQL Server development stack`.
- T-DKR-002 — S2/S3, route: inline; conectar User Secrets/configuración de migraciones, traducir README y docs del proyecto al español, explicar operación grupal; verificar rutas y que no haya credenciales versionadas; commit proposal: `docs(database): document Docker setup in Spanish`.
- T-DKR-003 — S1/S3, route: inline; levantar solo el servicio nuevo, comprobar salud, provisionar usuario de aplicación no-sa y aplicar `InitialCreate` a esa base local; validar tablas/seed, no borrar el volumen; commit proposal: `feat(database): initialize POS schema in Docker`.

## Log

### L1 — Solicitudes originales

Tiene que ser en docker, el sql vamos hacer la creacion y configuracion del docker dame un plan explicandome cada paso, teng en cuenta que es un trabajo en grupo, como se haria para que con uno confi de del docker

GUarda en engram y haz el compact y luego ejecuta el plan qu me diste, otra cosa como los readme y la documentaicon va en spanish
