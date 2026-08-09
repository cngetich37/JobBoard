# Copilot Instructions — JobBoard Platform

These instructions apply to every suggestion, chat response, and autonomous coding-agent task in this repository. Read `/docs/00-ARCHITECTURE.md` and `/docs/TASKS.md` before starting any task — they are the source of truth. Do not deviate from them without an explicit human instruction to do so.

## What this repo is

A cloud-ready Job Board platform:
- **Frontend:** Blazor WebAssembly (hosted model), prerendering enabled for public pages
- **Backend:** ASP.NET Core Web API, .NET 10
- **Database:** SQL Server via EF Core (Code-First, migrations)
- **Architecture:** Clean Architecture (Domain → Application → Infrastructure/API)
- **Auth:** ASP.NET Core Identity + JWT (access + refresh token)
- **Hosting target:** Azure App Service (API), Azure Static Web Apps (Client), Azure SQL

## Non-negotiable architectural rules

1. **Dependency direction is one-way inward.**
   `Domain` has zero project references. `Application` references only `Domain`. `Infrastructure` and `API` may reference `Application` and `Domain`. `Infrastructure` and `API` must never reference each other. `Client` never references `Infrastructure` or `Domain` directly — it talks to the API over HTTP and shares only DTOs via `JobBoard.Client.Shared` (or a dedicated `JobBoard.Contracts` project).
2. **No EF Core entity ever crosses the API boundary.** Controllers/endpoints return DTOs. Map with a mapping library (AutoMapper or Mapster) or explicit `ToDto()` extension methods — never return `Domain.Entities.*` from a controller action.
3. **Business rules live in `Application`, not in controllers, not in Blazor components, not in `Infrastructure`.** Controllers are thin: validate the model binding, dispatch to `Application` (via MediatR handler or an application service interface), return the result.
4. **All database access goes through the Repository/Unit of Work abstractions** defined in `Application`/`Domain` and implemented in `Infrastructure`. Do not inject `ApplicationDbContext` directly into a controller or a Blazor component.
5. **Every endpoint that mutates data requires `[Authorize]`** with an explicit role or policy. Default to deny; opt in to `[AllowAnonymous]` only for public read endpoints explicitly listed in `docs/02-API-CONTRACT.md`.
6. **Never trust `CategoryId`, `EmployerProfileId`, etc. from the request body for ownership-sensitive operations.** Resolve the acting user's identity from the JWT claims (`ICurrentUserService`), not from a client-supplied field.
7. **Migrations are additive and reviewed.** Never edit a migration that has already been applied to a shared branch; add a new migration instead.

## Coding standards

- **C# 13 / .NET 10**, nullable reference types **enabled** everywhere, no `#nullable disable`.
- **File-scoped namespaces**, one public type per file, PascalCase for types/members, `_camelCase` for private fields.
- **Async all the way down** for any I/O — no `.Result` or `.Wait()`, ever. All async methods accept and forward a `CancellationToken`.
- **No magic strings for roles/claims/status values.** Use the `enum`s and constants defined in `Domain`.
- **Validation via FluentValidation** validators registered per command/request — do not hand-roll `if (string.IsNullOrEmpty(...))` chains in controllers.
- **Logging via `ILogger<T>`** (structured logging, no string concatenation in log messages). No `Console.WriteLine` outside of build/dev scripts.
- **Secrets never committed.** Connection strings and JWT signing keys come from `appsettings.Development.json` (gitignored) locally and Azure Key Vault / App Service configuration in deployed environments. If you need a placeholder, use `"<SET-VIA-USER-SECRETS>"`.
- **Every public method in `Application` and `Infrastructure` gets a unit or integration test** in the matching `tests/` project before a task is considered complete.
- **XML doc comments** on public interfaces in `Domain`/`Application` (these are the contracts other layers depend on).

## How to work through this repo

1. Work through `docs/TASKS.md` **in order** — tasks are dependency-sequenced (e.g., you cannot build the `JobsController` before the `JobPost` entity and its EF configuration exist). Do not skip ahead.
2. Each task in `docs/TASKS.md` has an **Acceptance Criteria** checklist. Treat a task as done only when every item is checked and the solution builds (`dotnet build`) and tests pass (`dotnet test`) with zero errors and zero warnings.
3. If a task's acceptance criteria conflict with something you discover in `docs/00-ARCHITECTURE.md`, `docs/01-DOMAIN-MODEL.md`, or `docs/03-DATABASE-SCHEMA.md`, the architecture/domain/schema docs win — flag the conflict in your PR description rather than silently resolving it.
4. Commit in small, task-sized increments. One task = one commit (or one PR if operating via the Copilot coding agent on GitHub). Commit message format: `[TASK-<id>] <short description>`.
5. Do not introduce new NuGet packages beyond what's listed in `docs/00-ARCHITECTURE.md` → "Approved Dependencies" without flagging it explicitly in the PR description with a reason.
6. After each task, update the checkbox for that task at the top of `docs/TASKS.md` from `[ ]` to `[x]`.

## Development Environment

- **Workspace location:** JobBoard solution at `C:\Users\cnget\Downloads\jobboard`
- **Preferred IDE:** Visual Studio 2026
- **Shell preference:** `pwsh.exe`

## Definition of Done (applies to every task)

- [ ] Code builds with zero warnings (`dotnet build -warnaserror`)
- [ ] All existing and new tests pass (`dotnet test`)
- [ ] Nullable reference warnings are resolved, not suppressed
- [ ] No EF entity leaks past the Application layer boundary
- [ ] New public APIs have XML doc comments
- [ ] New endpoints appear in Swagger with correct `[Authorize]`/`[AllowAnonymous]`
- [ ] Task checkbox in `docs/TASKS.md` is marked complete
