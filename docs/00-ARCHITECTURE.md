# Architecture Specification — JobBoard Platform

This is the source-of-truth architecture document. `docs/TASKS.md` implements
exactly this design, in order. Do not restructure without updating this file.

## 1. Style: Clean Architecture

```
Domain          →  no project references (POCOs, enums, domain exceptions, repo interfaces)
Application     →  references Domain only (use cases, DTOs, validators, MediatR handlers)
Infrastructure  →  references Application, Domain (EF Core, Identity, Blob storage, email)
API             →  references Application, Infrastructure (composition root, controllers)
Client (Blazor) →  references Client.Shared only (talks to API over HTTP/JWT)
Client.Shared   →  no project references (DTOs shared between API responses and Client)
```

Rule: nothing inside `Domain` or `Application` may reference
`Microsoft.EntityFrameworkCore`, `Microsoft.AspNetCore.*`, or any Azure SDK
package. Those belong in `Infrastructure` and `API` only.

## 2. Frontend decision: Blazor WebAssembly (hosted), not Blazor Server

Reason: job board traffic is public, high-volume, read-heavy (search/browse),
geographically distributed, and often on mobile/unstable connections. Blazor
Server's persistent per-user SignalR circuit doesn't scale cost-effectively
under that profile and degrades badly on flaky connections. Blazor WASM
serves static assets from a CDN and only hits the API for data, which scales
independently of UI session count.

Mitigation for WASM's weaknesses:
- **SEO / first paint:** enable prerendering for public job listing and job
  detail pages.
- **Bundle size:** enable AOT is optional (evaluate later); trim unused
  assemblies; lazy-load the Admin and Employer dashboard modules since
  anonymous job seekers never need them on first load.

## 3. Patterns in use

| Pattern | Where | Purpose |
|---|---|---|
| Repository + Unit of Work | `Application` (interfaces) / `Infrastructure` (impl) | Abstract persistence, centralize transaction boundaries |
| CQRS via MediatR | `Application` | Thin controllers, single-responsibility handlers |
| Specification pattern | `Application`/`Infrastructure` | Composable, reusable filter/query logic for job search |
| FluentValidation pipeline behavior | `Application` | Request validation before handler execution |
| DTO + mapping (Mapster) | `Application` boundary | Never expose EF entities over the wire |
| Policy-based authorization | `API` | Resource-level checks (e.g., "OwnsJobPosting") beyond simple roles |
| Options pattern | `Infrastructure`/`API` | Strongly-typed configuration (JWT settings, storage settings) |

MediatR is used for all state-changing operations (Commands) and complex
reads (Queries like `SearchJobsQuery`). Simple, single-entity reads (e.g.
"get category list") may use a lightweight `IApplicationService` interface
instead if a task explicitly says so — do not introduce a third pattern.

## 4. Approved Dependencies (NuGet)

Do not add packages outside this list without flagging it in the PR.

**Domain:** none.

**Application:**
`MediatR`, `FluentValidation`, `FluentValidation.DependencyInjectionExtensions`,
`Mapster`, `Mapster.DependencyInjection`

**Infrastructure:**
`Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Tools`,
`Microsoft.AspNetCore.Identity.EntityFrameworkCore`,
`Azure.Storage.Blobs`, `Microsoft.Extensions.Options.ConfigurationExtensions`

**API:**
`Microsoft.AspNetCore.Authentication.JwtBearer`, `Swashbuckle.AspNetCore`,
`Serilog.AspNetCore`, `Serilog.Sinks.ApplicationInsights`,
`Microsoft.AspNetCore.RateLimiting` (built-in, no package needed on .NET 8+)

**Client:**
`Microsoft.AspNetCore.Components.WebAssembly`,
`Microsoft.AspNetCore.Components.WebAssembly.Authentication`,
`Blazored.LocalStorage`

**Tests:**
`xunit`, `xunit.runner.visualstudio`, `Moq`, `FluentAssertions`,
`Microsoft.AspNetCore.Mvc.Testing`, `Testcontainers.MsSql`

## 5. Solution / folder layout

```
JobBoard.sln
src/
  JobBoard.Domain/
  JobBoard.Application/
  JobBoard.Infrastructure/
  JobBoard.API/
  JobBoard.Client/                (Blazor WASM project)
  JobBoard.Client.Shared/         (DTOs shared between API and Client)
tests/
  JobBoard.Domain.UnitTests/
  JobBoard.Application.UnitTests/
  JobBoard.API.IntegrationTests/
```

Full per-file breakdown is in `docs/TASKS.md` (each task creates specific files).

## 6. Authentication & Authorization

- ASP.NET Core Identity (`IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>`)
  manages users, but the app issues **JWT access tokens (15 min expiry)** +
  **refresh tokens (7 day expiry, rotated on use, stored hashed in DB)** —
  not cookie auth — because the Client is a separately-hosted WASM SPA.
- Roles: `JobSeeker`, `Employer`, `Admin`. Seeded on first migration.
- Policy `OwnsJobPosting`: resource-based handler comparing
  `JobPost.EmployerProfileId` against the current user's profile id from
  claims. Required on `PUT/DELETE /api/jobs/{id}` and applicant-viewing
  endpoints.
- Policy `IsAdmin`: shorthand role policy for `/api/admin/*`.

## 7. Search & Pagination Strategy

- Phase 1 (this build): SQL Server query via EF Core with a
  `JobSearchSpecification` composing `Where` clauses for keyword (title/description
  `LIKE`), category, city, remote flag, employment type, salary range, and
  `Status == Published`. Composite index:
  `IX_JobPost_Status_CategoryId_City_PostedAt`.
- Pagination: standard `PageNumber`/`PageSize` with a `PaginatedList<T>`
  wrapper (`Items`, `TotalCount`, `PageNumber`, `PageSize`, `TotalPages`,
  `HasPreviousPage`, `HasNextPage`).
- Phase 2 (explicitly out of scope for this task list): Azure Cognitive
  Search integration for fuzzy/relevance-ranked search. Do not build this
  unless a task explicitly asks for it.

## 8. Deployment target (for reference — deployment tasks are last in TASKS.md)

- API → Azure App Service (Linux, .NET 10 runtime), Application Insights enabled
- Client → Azure Static Web Apps
- Database → Azure SQL Database, migrations applied via CI/CD pipeline step
- Secrets → Azure Key Vault referenced via App Service configuration
- CI/CD → GitHub Actions: build → test → migrate → deploy (two stages: API, Client)
