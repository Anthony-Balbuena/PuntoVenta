# PuntoVenta Sales Module
Scope: implement the Sales requirements from the user's screenshot; no Sales-specific requirements PDF was found in the repository.
Branch: `feature/ventas`, based on `feature/catalogos`; do not push or merge without user authorization.

## Specs

1. **S1 — Venta con varios productos y validación de stock.** “Pantalla para agregar varios productos, cantidades, subtotales y total; validaciones de stock en Application.”
2. **S2 — Confirmación y persistencia atómica.** “Guardar venta, detalles, factura y descuento de stock en una transacción; impedir editar o borrar ventas confirmadas.”
3. **S3 — Consulta e impresión.** “Listado y detalle de ventas; factura imprimible, consultable después de vender.”
4. **S4 — Plan y explicación del código.** “dale con el de ventas dame en plñan explicandome todo lo que vas a hacer y explicame el codigo”
5. **S5 — Publicación autorizada de la rama de Ventas.** “pushea la de venta”

## Tasks

- T-SALES-001 — S1–S2; route: inline; status: in progress; direct scalar SQL execution change implemented to avoid EF composing `NEXT VALUE FOR`; 81/81 xUnit, solution build 0 warnings/errors, and `git diff --check` passed; Application use case, server-side validation, computed totals, stock concurrency handling, invoice number and transaction that saves the confirmed sale and deducts stock; service tests; real SQL Server sequence/concurrency/rollback proof remains pending in T-SALES-005; `Risk: item 1 (sale/invoice/stock persistence), item 4 (concurrent stock updates)`; implementation commit: `07f8a89fe550495e9975372ed9d062581640fd4d`.
- T-SALES-002 — S1; route: inline; status: pending browser-flow proof; MVC sale-entry form for client and multiple product/quantity rows, client/server validation, accessible navigation, controller tests; `Risk: item 1 (persisted sale flow), item 3 (shared navigation/routes)`; commit: `422edfd`.
- T-SALES-003 — S3; route: inline; status: done; sales list/detail and printable persisted invoice, repository read queries and Web tests; `Risk: none (additive read-only queries and routes; no existing contract changed)`; commit: `a50a884`.
- T-SALES-004 — S1–S4; route: inline; status: pending; final verification, native assessment/review as required, task log evidence, and an accessible Spanish explanation of the implemented code; remain open for T-SALES-005/T-SALES-006 evidence; commit: pending.
- T-SALES-005 — S2; route: inline when a safe isolated SQL Server test environment is available; status: blocked waiting for that environment; verify real concurrent stock updates and database rollback; `Risk: item 1 (persisted stock/sale consistency), item 4 (concurrency)`; commit: pending.
- T-SALES-006 — S1, S3; route: inline when a browser test environment is available; status: blocked waiting for browser-flow verification; exercise form add/remove/reindex, validation state and live totals, plus invoice print preview; `Risk: item 6 (no automated test currently catches browser regressions)`; commit: pending.
- T-SALES-007 — S5; route: inline; status: done; pushed local `feature/ventas` to `origin` and set upstream; no PR/merge; `Risk: item 5 (publishing a branch)`; pushed tip: `5e363034f192fb3f7e78f5aa7550a394fde95a91`.

## Log

### L1 — User request

dale con el de ventas dame en plñan explicandome todo lo que vas a hacer y explicame el codigo

### L2 — Confirmation lifecycle decision

The user selected “Guardar confirma la venta”: a successful save creates a confirmed sale immediately; no draft lifecycle or draft status will be added. Confirmed sales are immutable.

### L3 — Existing foundation and requirement evidence

Exploration found `Venta`, `DetalleVenta`, and `Factura` entities (`PuntoVenta.Domain/Entities/Venta.cs:3-14`, `DetalleVenta.cs:3-14`, `Factura.cs:3-13`), a repository with get/add only (`PuntoVenta.Domain/Repositories/IVentaRepository.cs:6-10`), SQL invoice sequence support, and EF transaction/UoW primitives. No Sales Application service, MVC controller, views, or Sales-specific PDF exists in the repository; S1–S3 are based on the user's screenshot. The solution must retain four production projects, with xUnit outside `PuntoVenta.sln`.

### L4 — T-SALES-001 implementation and verification

Commit `07f8a89fe550495e9975372ed9d062581640fd4d` implements the Application confirmation service. The focused Sales tests passed 6/6; full xUnit passed 70/70; solution build passed with 0 warnings/errors; `git diff --check` was clean. Native 4R review was approved and acknowledged. Independent verification marked S1/S2 met but noted that the RowVersion conflict test injects the concurrency exception; no real concurrent SQL Server update/rollback was exercised. The user stated “no puedo probar ahora, que mas sigue para ir haciéndolo”, so T-SALES-005 tracks that database-level proof for when a safe isolated test environment is available. T-SALES-001 remains pending until that proof exists. Native advisory findings are informational and do not reopen the approved commit.

### L5 — T-SALES-002 implementation and verification

Commit `422edfd` adds the MVC sale-entry form, its JavaScript line-item preview, controller tests, and a shared navigation link. Focused controller tests passed 4/4; full xUnit passed 74/74; solution build passed with 0 warnings/errors; `node --check` and `git diff --check` passed. Native 4R review was approved and acknowledged. Independent verification found the controller/view structure consistent with S1 but marked browser add/remove/reindex behavior unverified. No Chromium/Chrome, Playwright, Puppeteer, jsdom, or happy-dom runner is available; the user said they cannot test now. T-SALES-002 remains pending that evidence in blocked T-SALES-006. Two malformed reviewer-group submissions were rejected without running models; the review completed through current individually bound slots, all forecasts explicitly approved by the user.

### L6 — Plan reconciliation and current branch state

At the time of the audit, a read-only check confirmed branch `feature/ventas` at `422edfd`, based on published `feature/catalogos`; no source changes were staged or unstaged. `.directory`, `PuntoVenta.zip`, and `odd/tasks/ventas.md` were untracked; `.directory` and `PuntoVenta.zip` remain excluded from commits. The todo correctly keeps T-SALES-001 and T-SALES-002 pending their specific proof gaps, T-SALES-005 and T-SALES-006 blocked, and T-SALES-003 in progress. Added S4 to preserve the user's plan/explanation request and linked the final handoff task to it. No new code or check was claimed done by this audit.

### L7 — T-SALES-003 implementation and verification

Added read-only repository queries and Application projections for persisted sales, exposed Index/Details/Invoice GET actions, and added Spanish list/detail/printable-invoice views. The invoice page has a print action and print-only layout rules. Sales-focused tests passed 17/17; full xUnit passed 81/81; `PuntoVenta.sln` built with 0 warnings/errors; `git diff --check` passed. Tests cover summary/detail mapping, route results, and not-found responses. No browser print-preview/manual rendering or SQL Server query run was performed.

### L8 — T-SALES-003 work-unit closure

Commit `a50a884` contains the list/detail/printable-invoice implementation, its tests, and this task evidence. Sales-focused tests passed 17/17; full xUnit passed 81/81; solution build passed with 0 warnings/errors; `git diff --check` passed. Native assess for `HEAD^..HEAD` reported medium/native medium risk, `reviewDue: false` (`under_budget`), and no independent verifier required; no native review was started. No SQL Server query or browser print-preview run was performed; T-SALES-005 and T-SALES-006 retain those proof gaps. T-SALES-003 is complete as an implementation task, not as a claim of runtime browser/database verification.

### L9 — T-SALES-004 handoff state

The accessible code walkthrough is pending delivery with the final handoff. T-SALES-004 remains open until the SQL Server proof in T-SALES-005 and browser-flow/print-preview proof in T-SALES-006 become available; no completion is claimed for those checks.

### L10 — User authorization to push

The user explicitly said “pushea la de venta” after confirming `feature/ventas` is the Sales branch. The branch is four commits ahead of `origin/feature/catalogos`; `origin/feature/ventas` did not exist, and the only untracked paths are excluded `.directory` and `PuntoVenta.zip`. Native assess of the committed range reported medium risk and `reviewDue: false` (`under_budget`). This authorizes pushing `feature/ventas` only; no PR or merge was requested.

### L11 — Push verification and plan audit

`git push --set-upstream origin feature/ventas` succeeded. `git rev-parse HEAD` and `git ls-remote origin refs/heads/feature/ventas` both returned `5e363034f192fb3f7e78f5aa7550a394fde95a91`; the local branch tracks `origin/feature/ventas`. The current plan keeps T-SALES-001/002 pending their unverified SQL Server/browser proof, T-SALES-003 done based on tests/build, T-SALES-004 in progress, and T-SALES-005/006 blocked. `.directory` and `PuntoVenta.zip` remain untracked and were not pushed.

### L12 — Reported invoice-sequence failure

The user reported this SQL Server error while confirming a sale: “NEXT VALUE FOR function is not allowed in check constraints, default objects, computed columns, views, user-defined functions, user-defined aggregates, user-defined table types, sub-queries, common table expressions, derived tables or return statements.” A read-only trace found `EfFacturaNumeroGenerator` composes `Database.SqlQueryRaw<long>(...).SingleAsync()`; this may wrap `NEXT VALUE FOR` in a derived query. This is a probable cause, not yet verified by executing the SQL against an isolated SQL Server. No sale, database command, or secret inspection was performed. T-SALES-005 still requires a safe SQL Server integration test.

### L13 — Invoice sequence fix and checks

Changed `EfFacturaNumeroGenerator` to execute `SELECT NEXT VALUE FOR dbo.FacturaNumeroSeq` as a direct scalar `DbCommand`, attaching EF's current transaction and closing the connection only if this method opened it. This avoids LINQ/EF query composition around the sequence function. Full xUnit passed 81/81; solution build passed with 0 warnings/errors; `git diff --check` passed. No SQL Server sequence query or sale was executed, so the screenshot-reported runtime failure is not yet verified fixed; T-SALES-001 remains in progress and T-SALES-005 remains blocked.

### L14 — Independent verification of sequence fix

The independent verifier reported S1 met from Application/unit-test evidence and S2 still unverified for closure because actual SQL Server sequence execution, concurrency, and rollback were not exercised. It independently passed the full test suite (81/81), solution build (0 warnings/errors), and `git diff --check`. The direct scalar command is structurally consistent with avoiding EF subquery composition, but the runtime fix remains unverified until T-SALES-005 can run safely.
