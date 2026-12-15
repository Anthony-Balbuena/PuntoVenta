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
- T-CAT-002 — S1, S3–S7; route: inline; status: done; branch: `feature/catalogos`; clientes: CRUD completo, bloqueo de eliminación si participa en ventas, validación en español, pruebas y documentación pertinente; `Risk: item 1 (edición/eliminación de datos persistidos), item 3 (navegación compartida)`; commits: Application/persistence `bbb4d65`; Web `8ffa6c8`; test hardening `9ee13ca`.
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

### L15 — Decisión de rama para T-CAT-002

El usuario eligió seguir en `feature/catalogos` para el CRUD de Clientes, con un commit separado; no crear una rama exclusiva para Clientes.

### L16 — Exploración de persistencia de Clientes

El mapa source-only confirma que `IClienteRepository` ya ofrece `GetByIdAsync`, `HasSalesAsync`, `AddAsync` y `Remove`, pero no listado. `ClienteConfiguration` limita Nombre a 150, Cédula/RNC y Teléfono a 20, Correo a 254; `VentaConfiguration` tiene FK restrictiva. T-CAT-002 agregará consulta de listado, validación alineada con DB y resultado claro al bloquear eliminación antes de intentar borrar.

### L17 — RED del controlador de Clientes

Las pruebas del servicio pasaron: 28 xUnit totales. La nueva prueba RED del controlador terminó con CS0246 porque `ClientesController` aún no existía; este es el resultado esperado antes de implementar MVC. El comando completó con código 1 en 10 s.

### L18 — GREEN de CRUD de Clientes

El primer GREEN del controlador falló al compilar las pruebas porque `CancellationToken` era obligatorio en invocaciones directas; se corrigieron las acciones para que sea opcional. En `job-16` terminaron 33 xUnit sin fallos, `dotnet build PuntoVenta.sln` con 0 warnings/errores, 3 pruebas Python y `git diff --check` limpios. Verificación independiente, commit y review nativa aún pendientes.

### L19 — Verificación independiente de T-CAT-002

El verifier source-only confirmó S1, S3–S7 para Clientes; no encontró blockers. Revisó bounds de DataAnnotations/DB, guard `HasSalesAsync` antes de remover/guardar, mensaje claro, entidad rastreada para editar, validación de ID, scoped DI, dependencias Onion, vistas/validación/antiforgery, un solo enlace de Clientes y solución de cuatro proyectos. No ejecutó comandos; las 33 xUnit, build, Python y diff check son evidencia del padre. S2/Product CRUD sigue diferido.

### L20 — Clasificación de riesgo

T-CAT-002 también modifica la navegación compartida en `_Layout.cshtml`; por ello la tarea lleva `Risk: item 3` además de item 1 por la mutación protegida de registros.

### L21 — Rebanadas de commit para T-CAT-002

El candidato completo tiene aproximadamente 836 líneas en 17 archivos. Para reducir la carga de revisión, T-CAT-002 se dividirá en dos commits de aproximadamente 400 líneas: Application/persistencia/pruebas de servicio y Web/vistas/navegación/pruebas de controlador. Ambos siguen en `feature/catalogos` y cada candidato requiere su review nativa por los riesgos aplicables.

### L22 — Review nativa de la slice Application/persistencia

La review del commit `bbb4d65` cerró `native-approved-acknowledgement-completed`; autoridad quemada y sin findings/correcciones devueltos. Forecast: tool `gentle_review_capture_group`; status `blocked`; outcome `reviewer-model-run-forecast`; `cost_forecast` transport `pi_host_relay`, `model_runs: 3`, lenses `review-risk`, `review-readability`, `review-reliability`; `mutation_performed: false`, `mutation_outcome: none`; blocker category `consent`, scope `review-step`, actor `user`, `automatic_retry: false`, next_step “Resolve the returned consent or model-run confirmation through the host using its current binding. This diagnostic grants no consent.” El resultado final fue `closed`/`approved`/`acknowledged`.

### L23 — Review nativa de la slice Web

La review del commit `8ffa6c8` cerró `native-approved-acknowledgement-completed`; autoridad quemada. Devolvió dos warnings informativos no bloqueantes:
- R3-001, `tests/PuntoVenta.Tests/Catalogos/ClientesControllerTests.cs:38`: “The missing-client test configures the fake to return null for every ID, so it does not prove that Details passes the requested ID to the service; a lookup bug could still pass this test.”
- R3-002, `tests/PuntoVenta.Tests/Catalogos/ClientesControllerTests.cs:93`: “The fake UpdateAsync always returns true, leaving the controller's not-found response when an update loses a race with deletion or the record disappears otherwise untested.”

Forecast: tool `gentle_review_capture_group`; status `blocked`; outcome `reviewer-model-run-forecast`; `cost_forecast` transport `pi_host_relay`, `model_runs: 3`, lenses `review-risk`, `review-readability`, `review-reliability`; `mutation_performed: false`, `mutation_outcome: none`; blocker category `consent`, scope `review-step`, actor `user`, `automatic_retry: false`, next_step “Resolve the returned consent or model-run confirmation through the host using its current binding. This diagnostic grants no consent.” A raíz de los warnings, agregué dos pruebas de follow-up; no se reabre esta review cerrada.

### L24 — GREEN del refuerzo de pruebas

Las pruebas ahora verifican que Details reenvíe el ID solicitado y que Edit devuelva NotFound si el servicio informa que el cliente ya no existe. `dotnet test tests/PuntoVenta.Tests/PuntoVenta.Tests.csproj --no-restore --nologo` pasó con 34 pruebas; no hubo cambios de producción. La review aprobada de `8ffa6c8` permanece cerrada; este refuerzo se registra como un nuevo cambio de tests.

### L25 — Cierre de T-CAT-002

El refuerzo de pruebas quedó en `9ee13ca`. `gentle_review assess` del commit lo clasificó `medium`, con `reviewDue: false` (`under_budget`); no corresponde iniciar otra review nativa. Verificación completa de T2: 34 xUnit, build de producción con 0 warnings/errores, 3 Python, diff check limpio, verificación source-only independiente positiva y las dos slices de código aprobadas/acknowledged por review nativa.
