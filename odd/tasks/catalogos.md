# Catálogos de PuntoVenta
Alcance: implementar los requisitos obligatorios de categorías, clientes y productos del PDF suministrado.
Rama: `feature/catalogos`, creada desde `origin/main`; integración posterior mediante PR, sin modificar `main` directamente.

## Specs

1. **S1 — CRUD y validación (PDF p. 2).** “CRUD de Categorías, Clientes y Productos: listado, detalle, crear, editar y eliminar, con validaciones (DataAnnotations) en español.”
2. **S2 — Listado y formulario de productos (PDF p. 2).** “El listado de Productos muestra el nombre de su categoría y permite buscar por nombre. Al crear o editar un producto, la categoría se elige en una lista desplegable.”
3. **S3 — Protección de eliminaciones (PDF p. 2).** “No se puede eliminar una categoría que tenga productos, ni un producto o un cliente que ya aparezca en una venta. Se muestra un mensaje claro al usuario.”
4. **S4 — MVC, Razor y validación (PDF p. 1).** “ASP.NET Core MVC con .NET 10 y vistas Razor (con tag helpers y validación del lado del cliente y del servidor).”
5. **S5 — Separación de Application (PDF p. 1).** “Los controladores no pueden usar el DbContext directamente: dependen de interfaces de servicios de Application.”
6. **S6 — Ciclo de vida de dependencias (PDF p. 1).** “Los repositorios y servicios se registran con Scoped (una instancia por petición, igual que el DbContext).”
7. **S7 — Dependencias Onion (PDF p. 1).** “La solución debe tener cuatro proyectos. La regla de dependencia apunta siempre hacia el centro: Domain no referencia a nadie, Application solo a Domain, Infrastructure a Application y Domain, y Web referencia a Application e Infrastructure únicamente para registrar los servicios en Program.cs.”

## Tasks

- T-CAT-001 — S1, S3–S7; route: inline; status: done; categorías: listado, detalle, creación, edición y eliminación protegida cuando tengan productos, con validación en español, pruebas y documentación pertinente; `Risk: item 1 (edición/eliminación de datos persistidos), item 3 (navegación compartida), item 5 (nueva dependencia de pruebas xUnit)`; commit: `6dc79ca feat(catalogs): add category management`.
- T-CAT-002 — S1, S3–S7; route: inline; status: pending; clientes: CRUD completo, bloqueo de eliminación si participa en ventas, validación en español, pruebas y documentación pertinente; `Risk: item 1 (edición/eliminación de datos persistidos)`; commit: pending.
- T-CAT-003 — S1–S7; route: inline; status: pending; productos: CRUD completo, búsqueda por nombre, categoría visible y desplegable, bloqueo de eliminación si aparece en una venta, validación en español, pruebas y documentación pertinente; `Risk: item 1 (edición/eliminación de datos persistidos)`; commit: pending.

## Log

### L1 — Solicitud original

vamos a trabajr para la primera  lña de catalogos como lo haria me explicas que haras por que, dónde y como lo vas a resolver

### L2 — Alcance autorizado

El usuario eligió “Plan e implementación”. El alcance comprende los tres CRUD obligatorios del PDF; no incluye los módulos opcionales de reportes o anulación y no autoriza merge a `main`.

### L3 — Rama de trabajo

`feature/catalogos` se creó desde `origin/main`, que apuntaba a `75296b0`. `main` queda intacta hasta una integración posterior autorizada. `.directory` y `PuntoVenta.zip` son archivos locales sin seguimiento y no se incluirán en commits.

### L4 — Estado previo comprobado

El Domain y Infrastructure ya contienen entidades, interfaces y repositorios de catálogo. Application no tenía servicios ni ViewModels para catálogos; Web solo tenía `HomeController` y vistas de plantilla; no existía proyecto de pruebas .NET. Se preservarán relaciones restrictivas y concurrencia existentes.

### L5 — Infraestructura de pruebas

El repositorio no tiene proyecto de pruebas .NET. T-CAT-001 agregará un proyecto xUnit con dependencias solo de prueba para cubrir el primer servicio; se clasifica también como `Risk: item 5` y requiere verificación independiente. Las pruebas se mantendrán junto a cada comportamiento.

### L6 — Decisión de navegación

Se agregará un enlace de categorías al menú compartido para que el CRUD sea accesible desde la aplicación; esta modificación de un componente usado por rutas existentes se registra como `Risk: item 3`.

### L7 — RED inicial de T-CAT-001

`dotnet test tests/PuntoVenta.Tests/PuntoVenta.Tests.csproj --nologo` restauró correctamente las dependencias y falló al compilar con CS0234 porque `PuntoVenta.Application.Catalogos` todavía no existe. Esto confirma el estado inicial sin capa Application de catálogos; no se ejecutó código de producción de categorías.

### L8 — Verificación GREEN de categorías

`dotnet test tests/PuntoVenta.Tests/PuntoVenta.Tests.csproj --no-restore --nologo`: 12 pruebas pasaron sin warnings. `dotnet build PuntoVenta.sln --no-restore --nologo`: 0 warnings y 0 errores. `python3 -m unittest discover -s tests -v`: 3 pruebas pasaron. La auditoría `dotnet list ... package --vulnerable --include-transitive` no encontró paquetes vulnerables. Verificación independiente y review nativa todavía pendientes.

### L9 — Revisión del diff y ajuste

La revisión del diff detectó dos enlaces idénticos a Categorías en `_Layout`; se dejó uno. La comprobación corregida confirmó un solo enlace; 12 pruebas xUnit y 3 Python pasaron, el build tuvo 0 warnings/errores y `git diff --cached --check` quedó limpio. Una primera expresión de `grep` emitió advertencias de escape; se corrigió y la comprobación final pasó.

### L10 — Verificación independiente parcial

El verifier inspeccionó la estructura de T-CAT-001, pero su copia aislada carecía de `obj/project.assets.json`; su intento de build terminó en NETSDK1004 y no pudo restaurar dependencias según su política. Por eso las pruebas/build se acreditan con las ejecuciones del workspace, no con ese scratch. Señaló `lang="en"` en el layout; se mantiene como observación no bloqueante porque las rutas scaffold existentes siguen en inglés, mientras el módulo y sus mensajes de validación nuevos están en español. Se agregó prueba para el límite de 100 caracteres de Nombre. En el workspace ahora pasan 13 xUnit, build con 0 warnings/errors y 3 Python; auditoría NuGet limpia.

### L11 — Preservar la solución de cuatro proyectos

El PDF exige cuatro proyectos en la solución de producción. El proyecto xUnit se conserva en `tests/PuntoVenta.Tests` y se ejecuta por ruta, pero se retiró de `PuntoVenta.sln` para que esta mantenga exactamente los cuatro proyectos Onion.

### L12 — Verificación del límite de solución

`dotnet sln PuntoVenta.sln list` mostró exactamente Domain, Application, Infrastructure y Web. El proyecto xUnit sigue ejecutable por su `.csproj` fuera de la solución. Tras agregar la prueba del límite inclusivo de 100 caracteres, 14 pruebas xUnit y 3 Python pasaron; el build de la solución de producción cerró con 0 warnings/errores y `git diff --cached --check` pasó.

### L13 — Verificación independiente source-only

El verifier confirmó S1/S3 para Categorías; S2 y Clientes/Productos permanecen diferidos. Confirmó validaciones, guards, mensaje, DI scoped y arquitectura; `PuntoVenta.sln` lista exactamente los cuatro proyectos de producción y xUnit queda fuera. Consideró `lang="en"` no bloqueante según el texto literal del PDF. El verifier solo leyó fuentes; los 14 xUnit, build limpio, 3 Python y audit NuGet son evidencia observada por el padre, no ejecutada por el verifier.

### L14 — Cierre de review nativa de T-CAT-001

`gentle_review_run` sobre el commit `6dc79ca` cerró con `native-approved-acknowledgement-completed`; autoridad quemada. No se devolvieron findings ni correcciones. El forecast devuelto fue: tool `gentle_review_capture_group`; status `blocked`; outcome `reviewer-model-run-forecast`; `cost_forecast`: transport `pi_host_relay`, 3 model runs, lenses `review-risk`, `review-readability`, `review-reliability`; mutation false/none; blocker: category consent, scope review-step, actor user, automatic_retry false, next_step “Resolve the returned consent or model-run confirmation through the host using its current binding. This diagnostic grants no consent.” La salida final del lifecycle fue closed/approved/acknowledged.
