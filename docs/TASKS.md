# Task Backlog — JobBoard Platform

Work these **in order**. Each is sized to be completed autonomously in one
sitting/PR. Do not start task N+1 until task N's acceptance criteria are all
checked and the solution builds + tests pass. Mark `[ ]` → `[x]` as you
complete each one. Full context for each task is in the referenced doc.

Reference docs: `docs/00-ARCHITECTURE.md`, `docs/01-DOMAIN-MODEL.md`,
`docs/02-API-CONTRACT.md`, `docs/03-DATABASE-SCHEMA.md`.

---

## Phase 0 — Solution Scaffolding

### [ ] TASK-001: Create solution and project skeleton
Create the solution and all projects listed in `docs/00-ARCHITECTURE.md` §5,
with correct project references per the dependency rules in
`.github/copilot-instructions.md`. Add a root `.gitignore` (Visual Studio /
.NET template), `Directory.Build.props` enabling `<Nullable>enable</Nullable>`,
`<ImplicitUsings>enable</ImplicitUsings>`, and `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`
for all projects.

**Acceptance criteria:**
- [ ] `JobBoard.sln` exists at repo root, references all 7 projects (5 src + 2 test... actually 6 src + 3 test per architecture doc)
- [ ] `dotnet build` succeeds with zero errors/warnings on a clean checkout
- [ ] Project references match `docs/00-ARCHITECTURE.md` §1 exactly (verify with `dotnet list <proj> reference` for each)
- [ ] `Directory.Build.props` applied at solution root
- [ ] `.gitignore` excludes `bin/`, `obj/`, `appsettings.Development.json`, `.vs/`

---

## Phase 1 — Domain Layer

### [ ] TASK-002: Implement Domain entities and enums
Implement every entity and enum exactly as specified in `docs/01-DOMAIN-MODEL.md`
in `JobBoard.Domain`. Add `DomainException` base class and the five specific
exceptions listed in that doc's "Domain rules" section, all in
`Domain/Exceptions/`.

**Acceptance criteria:**
- [ ] All entities/enums match `docs/01-DOMAIN-MODEL.md` field-for-field
- [ ] `JobBoard.Domain.csproj` has zero PackageReferences
- [ ] `DomainException` and 5 subclasses exist with a message constructor
- [ ] `dotnet build` succeeds

### [ ] TASK-003: Domain unit tests for entity invariants
In `tests/JobBoard.Domain.UnitTests`, write tests confirming entities default
correctly (e.g., `JobPost.Status` defaults to `Draft`, `AuditableEntity.Id`
is a non-empty GUID on construction).

**Acceptance criteria:**
- [ ] At least one test per entity with defaultable properties
- [ ] `dotnet test tests/JobBoard.Domain.UnitTests` passes, 100% of tests green

---

## Phase 2 — Application Layer

### [ ] TASK-004: Application layer scaffolding — interfaces & cross-cutting
Create `Application/Common/Interfaces/`: `IApplicationDbContext` (exposes
`DbSet<T>` properties needed by handlers + `SaveChangesAsync`),
`ICurrentUserService` (`UserId`, `Role`, `IsAuthenticated`), `IEmailService`,
`IFileStorageService` (`UploadAsync`, `DeleteAsync`), `IJwtTokenService`
(`GenerateAccessToken`, `GenerateRefreshToken`, `ValidateRefreshToken`).
Create `Application/Common/Behaviors/ValidationBehavior.cs` (MediatR pipeline
behavior running all `IValidator<TRequest>` before the handler) and
`LoggingBehavior.cs` (logs request name + elapsed ms). Register MediatR,
FluentValidation, and Mapster in `Application/DependencyInjection.cs` as an
`IServiceCollection` extension method `AddApplicationServices`.

**Acceptance criteria:**
- [ ] All 5 interfaces exist with XML doc comments
- [ ] `ValidationBehavior` short-circuits with an aggregated `ValidationException` if any validator fails
- [ ] `AddApplicationServices` registers MediatR (scanning the assembly), FluentValidation validators, and Mapster
- [ ] `dotnet build` succeeds

### [ ] TASK-005: Repository & Unit of Work interfaces
Define `Domain/Interfaces/IRepository<T>` (generic CRUD: `GetByIdAsync`,
`AddAsync`, `Update`, `Remove`, `ListAsync(spec)`), `Domain/Interfaces/IJobPostRepository`
(extends `IRepository<JobPost>`, adds `SearchAsync(JobSearchSpecification, page, size, ct)`),
and `Application/Common/Interfaces/IUnitOfWork` (`IJobPostRepository JobPosts`,
`IApplicationRepository`, ... one property per aggregate root, plus
`SaveChangesAsync(ct)`).

**Acceptance criteria:**
- [ ] `IRepository<T>` is generic and reusable for all aggregate roots
- [ ] `IJobPostRepository` interface signature exactly matches what `SearchJobsQueryHandler` (TASK-008) will need
- [ ] `IUnitOfWork` exposes one repository property per aggregate root listed in `docs/01-DOMAIN-MODEL.md`
- [ ] `dotnet build` succeeds

### [ ] TASK-006: DTOs and Mapster mapping profiles
Create every DTO referenced in `docs/02-API-CONTRACT.md` under
`Application/DTOs/` (grouped by feature folder: `Jobs/`, `Applications/`,
`Profiles/`, `Categories/`, `Admin/`, `Auth/`). Create Mapster
`IRegister` implementations mapping each Domain entity to its DTO(s).

**Acceptance criteria:**
- [ ] Every DTO named in `docs/02-API-CONTRACT.md` exists with matching property names/types
- [ ] Mapster config registered and covered by at least one mapping test per entity→DTO pair
- [ ] `dotnet build` succeeds

### [ ] TASK-007: PaginatedList<T> and JobSearchSpecification
Implement `Application/Common/Models/PaginatedList.cs` exactly per
`docs/02-API-CONTRACT.md`, with a static `CreateAsync(IQueryable<T>, page, size)`
helper. Implement `Application/Jobs/Specifications/JobSearchSpecification.cs`
composing an `Expression<Func<JobPost,bool>>`-based filter per
`docs/00-ARCHITECTURE.md` §7 (keyword, categoryId, city, isRemote,
employmentType, salaryMin/Max, status).

**Acceptance criteria:**
- [ ] `PaginatedList<T>` matches the contract doc exactly (property names, `TotalPages` calc)
- [ ] `JobSearchSpecification` has a unit test per filter dimension (keyword-only, category-only, combined filters, no filters)
- [ ] `dotnet test tests/JobBoard.Application.UnitTests` passes

### [ ] TASK-008: Jobs feature — Commands & Queries
Implement in `Application/Jobs/`:
- `Commands/CreateJobPost/` (`CreateJobPostCommand`, `Handler`, `Validator`)
- `Commands/UpdateJobPost/`
- `Commands/PublishJobPost/` (enforces domain rule #1 from `docs/01-DOMAIN-MODEL.md`)
- `Commands/CloseJobPost/`
- `Commands/DeleteJobPost/` (only if `Status == Draft`, else throws)
- `Queries/SearchJobs/` (`SearchJobsQuery` returning `PaginatedList<JobPostSummaryDto>`)
- `Queries/GetJobById/` (returns `JobPostDetailDto?`)
- `Queries/GetApplicantsForJob/` (returns `PaginatedList<ApplicantSummaryDto>`)

Every command validator lives beside its command. Every handler uses
`IUnitOfWork`, never `ApplicationDbContext` directly.

**Acceptance criteria:**
- [ ] Every command/query in `docs/02-API-CONTRACT.md` Jobs table has a corresponding handler
- [ ] `PublishJobPost` throws `InvalidJobStatusTransitionException` on invalid transitions (test both valid and invalid paths)
- [ ] `DeleteJobPost` throws when `Status != Draft`
- [ ] Handlers are covered by unit tests using `Moq` on `IUnitOfWork`
- [ ] `dotnet test tests/JobBoard.Application.UnitTests` passes, no skipped tests

### [ ] TASK-009: Applications feature — Commands & Queries
Implement in `Application/Applications/`:
- `Commands/ApplyToJob/` (enforces domain rules #2 and #3)
- `Commands/WithdrawApplication/` (owner-only enforced by handler checking `ICurrentUserService`)
- `Commands/UpdateApplicationStatus/` (writes an `ApplicationStatusLog` row in the same transaction)
- `Queries/GetMyApplications/`

**Acceptance criteria:**
- [ ] `ApplyToJobCommandHandler` throws `JobNotAcceptingApplicationsException` when job isn't `Published` or is expired
- [ ] `ApplyToJobCommandHandler` throws `DuplicateApplicationException` on a second active application to the same job
- [ ] `UpdateApplicationStatusCommandHandler` always inserts an `ApplicationStatusLog` row
- [ ] Unit tests cover both the happy path and every thrown exception path
- [ ] `dotnet test tests/JobBoard.Application.UnitTests` passes

### [ ] TASK-010: Profiles, Categories, Admin features — Commands & Queries
Implement remaining feature slices per `docs/02-API-CONTRACT.md`: Profiles
(`UpdateJobSeekerProfile`, `UploadResume` — enforces domain rule #5,
`DeleteResume`, `UpdateEmployerProfile`), Categories (`CreateCategory`,
`UpdateCategory`, `DeleteCategory` — blocks if referenced by any `JobPost`),
Admin (`GetUsers`, `DeactivateUser`, `ReactivateUser`, `GetSiteSettings`,
`UpdateSiteSetting`).

**Acceptance criteria:**
- [ ] Every remaining row in `docs/02-API-CONTRACT.md` (Profiles/Categories/Admin) has a handler
- [ ] `UploadResume` handler unsets any previous `IsPrimary` resume in the same transaction when the new one is primary
- [ ] `DeleteCategory` throws a conflict exception if any `JobPost.CategoryId` references it
- [ ] Unit tests for each handler
- [ ] `dotnet test tests/JobBoard.Application.UnitTests` passes

---

## Phase 3 — Infrastructure Layer

### [ ] TASK-011: ApplicationDbContext, entity configurations, Identity setup
Implement `ApplicationDbContext`, `ApplicationUser`, and every
`IEntityTypeConfiguration<T>` exactly per `docs/03-DATABASE-SCHEMA.md`.
Configure Identity in `Infrastructure/DependencyInjection.cs`
(`AddIdentityCore<ApplicationUser>` + role store, password policy: min 8
chars, requires digit + uppercase + lowercase, no default lockout changes).

**Acceptance criteria:**
- [ ] `ApplicationDbContext` matches `docs/03-DATABASE-SCHEMA.md` exactly (DbSets, `OnModelCreating`)
- [ ] Every FK/DeleteBehavior/index/column-type rule in that doc is implemented
- [ ] `dotnet build` succeeds

### [ ] TASK-012: Initial migration + seed data
Generate the initial EF Core migration. Implement role seeding (JobSeeker,
Employer, Admin with fixed GUIDs) and the starter `Category` list via
migration `HasData` or a startup-only `DbInitializer` per
`docs/03-DATABASE-SCHEMA.md` "Seed data" section.

**Acceptance criteria:**
- [ ] `dotnet ef migrations add InitialCreate` produces a migration with no manual edits needed to apply cleanly
- [ ] `dotnet ef database update` against a local SQL Server (or LocalDB) succeeds
- [ ] Roles and starter categories are present after `database update`
- [ ] Admin dev user is seeded only when `ASPNETCORE_ENVIRONMENT=Development`

### [ ] TASK-013: Repository & Unit of Work implementations
Implement `Repository<T>`, `JobPostRepository` (implements `SearchAsync`
using `JobSearchSpecification` against `IQueryable<JobPost>`), and
`UnitOfWork` in `Infrastructure/Persistence/`. Register via DI as scoped.

**Acceptance criteria:**
- [ ] `JobPostRepository.SearchAsync` returns correct `(items, totalCount)` for each specification test case from TASK-007, now against a real (or Testcontainers) SQL Server
- [ ] `UnitOfWork.SaveChangesAsync` wraps multi-repository writes in a single transaction
- [ ] Integration test in `tests/JobBoard.API.IntegrationTests` confirms a rollback on handler exception mid-transaction

### [ ] TASK-014: JWT token service, current-user service, file storage, email
Implement `JwtTokenService` (signs with a key from configuration, embeds
`sub`, `role`, `email`, `jobSeekerProfileId`/`employerProfileId` claims as
applicable), `CurrentUserService` (reads `HttpContext.User` claims),
`BlobStorageService` (Azure Blob Storage, container `resumes`), and a
`EmailService` stub (log-only implementation is acceptable for v1 — do not
integrate a real provider unless a later task says so).

**Acceptance criteria:**
- [ ] Refresh tokens are generated as cryptographically random 256-bit values, stored **hashed** (SHA-256) in a new `RefreshTokens` table (add via a follow-up migration in this task), never stored plaintext
- [ ] `JwtTokenService` unit tests confirm token contains expected claims and expires per `docs/00-ARCHITECTURE.md` §6 timings
- [ ] `BlobStorageService` unit-testable via an abstraction over `BlobContainerClient` (mockable)
- [ ] `dotnet build` succeeds, `dotnet test` passes

---

## Phase 4 — API Layer

### [ ] TASK-015: Program.cs composition root, auth, Swagger, middleware
Wire up `Program.cs`: `AddApplicationServices`, `AddInfrastructureServices`,
JWT Bearer authentication, the `OwnsJobPosting` and `IsAdmin` authorization
policies, Swagger with a Bearer auth scheme, CORS policy allowing the Client
origin (from configuration), Serilog, global exception-handling middleware
mapping `DomainException` subtypes → `ProblemDetails` with correct status
codes (per the mapping table below), and rate limiting per
`docs/02-API-CONTRACT.md` "Rate limiting" section.

**Exception → status code mapping (implement in middleware):**
| Exception | Status |
|---|---|
| `ValidationException` (FluentValidation) | 400 |
| `InvalidJobStatusTransitionException` | 409 |
| `JobNotAcceptingApplicationsException` | 409 |
| `DuplicateApplicationException` | 409 |
| Not-found (use a `NotFoundException` you add) | 404 |
| Unhandled | 500 (log full exception, return generic ProblemDetails, no stack trace to client) |

**Acceptance criteria:**
- [ ] `dotnet run --project src/JobBoard.API` starts and serves Swagger UI at `/swagger`
- [ ] Every exception in the table above returns the specified status code (integration test per row)
- [ ] Unauthenticated request to a protected endpoint returns 401; authenticated-but-wrong-role returns 403
- [ ] Rate limits match `docs/02-API-CONTRACT.md` exactly (test at least the login endpoint's 10/min limit)

### [ ] TASK-016: AuthController
Implement `/api/auth/*` exactly per `docs/02-API-CONTRACT.md`. Registration
creates the `ApplicationUser` **and** the corresponding
`JobSeekerProfile`/`EmployerProfile` in one transaction based on `Role`.

**Acceptance criteria:**
- [ ] Every row in the Auth table of `docs/02-API-CONTRACT.md` implemented with matching request/response shapes
- [ ] Registering as `Employer` creates an `EmployerProfile`; as `JobSeeker` creates a `JobSeekerProfile` — never both, never neither
- [ ] Refresh token rotation: using a refresh token invalidates it and issues a new one (test reuse of an old token fails)
- [ ] Integration tests cover register → login → refresh → logout happy path

### [ ] TASK-017: JobsController
Implement `/api/jobs/*` exactly per `docs/02-API-CONTRACT.md`, dispatching
to the handlers from TASK-008. Apply `[Authorize(Roles = "Employer")]` and
the `OwnsJobPosting` policy exactly as specified.

**Acceptance criteria:**
- [ ] Every route/verb/auth combination in the Jobs table is implemented and integration-tested
- [ ] `GET /api/jobs` supports every query parameter listed and returns correct pagination metadata
- [ ] An employer cannot `PUT`/`DELETE`/`publish`/`close` another employer's job (403, integration-tested)

### [ ] TASK-018: ApplicationsController
Implement `/api/applications/*` per `docs/02-API-CONTRACT.md`, dispatching
to TASK-009 handlers.

**Acceptance criteria:**
- [ ] Every route/verb/auth combination implemented and integration-tested
- [ ] Duplicate application attempt returns 409 with a clear `ProblemDetails.detail`
- [ ] A job seeker cannot withdraw another job seeker's application (403)

### [ ] TASK-019: ProfilesController, CategoriesController, AdminController
Implement remaining controllers per `docs/02-API-CONTRACT.md`, dispatching
to TASK-010 handlers. Resume upload uses `IFormFile` + `IFileStorageService`.

**Acceptance criteria:**
- [ ] Every remaining route/verb/auth combination implemented and integration-tested
- [ ] Non-admin requests to any `/api/admin/*` route return 403
- [ ] Category deletion blocked (409) when referenced by a `JobPost`, integration-tested

### [ ] TASK-020: Full integration test sweep
Add `tests/JobBoard.API.IntegrationTests` coverage using
`WebApplicationFactory<Program>` + `Testcontainers.MsSql`, covering every
endpoint in `docs/02-API-CONTRACT.md` at least once (happy path) plus the
auth/ownership edge cases already required by TASK-016 through TASK-019.

**Acceptance criteria:**
- [ ] Every endpoint row in `docs/02-API-CONTRACT.md` has at least one integration test
- [ ] Test suite runs against an ephemeral containerized SQL Server, not a shared/dev database
- [ ] `dotnet test` (full solution) passes with zero failures, zero skipped

---

## Phase 5 — Blazor WebAssembly Client

### [ ] TASK-021: Client project setup, auth state, typed API clients
Set up `JobBoard.Client` (hosted WASM) + `JobBoard.Client.Shared` (DTOs
mirrored from `docs/02-API-CONTRACT.md` — reuse the exact same shape as the
API's `Application/DTOs`, do not duplicate-and-drift). Implement JWT storage
via `Blazored.LocalStorage`, a custom `AuthenticationStateProvider` reading
the stored access token's claims, and typed `HttpClient` wrappers (one per
feature area: `JobApiClient`, `ApplicationApiClient`, `ProfileApiClient`,
`AuthApiClient`, `AdminApiClient`) with an `AuthorizationMessageHandler`
attaching the bearer token and handling silent refresh on 401.

**Acceptance criteria:**
- [ ] `dotnet run --project src/JobBoard.Client` serves the app locally against the API
- [ ] Login persists tokens and subsequent API calls carry the `Authorization: Bearer` header
- [ ] A 401 response triggers exactly one silent refresh attempt before surfacing an error (no infinite retry loop)
- [ ] `CascadingAuthenticationState` correctly reflects role-based UI (test by logging in as each of the 3 roles)

### [ ] TASK-022: Public pages — job search, job detail, registration/login
Build `/`, `/jobs` (search + filter + pagination per the earlier
`JobSearch.razor` pattern), `/jobs/{id}`, `/register`, `/login`. Enable
prerendering on `/` , `/jobs`, and `/jobs/{id}` per
`docs/00-ARCHITECTURE.md` §2.

**Acceptance criteria:**
- [ ] `/jobs` reflects every filter in the API contract with debounced input (300ms) rather than a request per keystroke
- [ ] Pagination controls work and reflect `PaginatedList` metadata
- [ ] Prerendered HTML for `/jobs` contains the job titles in the initial server-rendered markup (view-source check)
- [ ] Registration correctly branches the form fields by selected role (JobSeeker vs Employer)

### [ ] TASK-023: Job seeker dashboard — profile, resumes, my applications
Build `/dashboard/jobseeker/profile`, `/dashboard/jobseeker/resumes`
(upload/list/delete/set-primary), `/dashboard/jobseeker/applications`
(status filter, withdraw action). Route-guard with `[Authorize(Roles =
"JobSeeker")]` on the routable component.

**Acceptance criteria:**
- [ ] All three pages implemented and route-guarded (verify a non-JobSeeker is redirected/denied)
- [ ] Resume upload shows progress and enforces a client-side file-type/size check matching what the API accepts
- [ ] Withdraw action requires a confirmation step before calling the API

### [ ] TASK-024: Employer dashboard — job management, applicant tracking
Build `/dashboard/employer/jobs` (list/create/edit/publish/close/delete,
`Draft` vs `Published` states clearly distinguished in the UI),
`/dashboard/employer/jobs/{id}/applicants` (list with status filter, status
update action, writes to `ApplicationStatusLog` via the API). Route-guard
with `[Authorize(Roles = "Employer")]`. Lazy-load this module (per
`docs/00-ARCHITECTURE.md` §2 bundle-size mitigation).

**Acceptance criteria:**
- [ ] Full job CRUD + status-transition workflow functions end-to-end against the API
- [ ] Applicant status changes are reflected immediately in the UI without a full page reload
- [ ] This route module is verified to be lazy-loaded (not present in the initial bundle — check network tab / build output)

### [ ] TASK-025: Admin dashboard — users, categories, site settings
Build `/dashboard/admin/users` (list/filter/deactivate/reactivate),
`/dashboard/admin/categories` (CRUD), `/dashboard/admin/settings` (edit key/value
pairs). Route-guard with `[Authorize(Roles = "Admin")]`. Lazy-load this
module.

**Acceptance criteria:**
- [ ] All three admin pages functional end-to-end against the API
- [ ] Category delete correctly surfaces the 409 conflict message from the API when a category is in use
- [ ] Route guard verified (non-Admin cannot reach these routes even via direct URL)

---

## Phase 6 — Cross-Cutting Hardening

### [ ] TASK-026: Structured logging, Application Insights, health checks
Wire Serilog sinks (console + Application Insights, connection string from
config) in the API. Add `/health` and `/health/ready` endpoints
(`Microsoft.Extensions.Diagnostics.HealthChecks`, checking SQL connectivity).

**Acceptance criteria:**
- [ ] Every HTTP request logged with method, path, status, elapsed ms, and (if authenticated) user id
- [ ] `/health/ready` returns 503 when the database is unreachable (test by pointing at a bad connection string)

### [ ] TASK-027: Output caching on search endpoint
Add ASP.NET Core Output Caching to `GET /api/jobs` with a short TTL (60s)
and cache invalidation tagged by category, so a new job publish doesn't
serve stale results for a full minute in that category (evaluate: either
short TTL is acceptable for v1, or implement explicit tag-based eviction on
publish — document your choice in the PR).

**Acceptance criteria:**
- [ ] Repeated identical `GET /api/jobs` requests within the TTL window are served from cache (verify via response header or timing)
- [ ] Cache correctly varies by query string (different filters ≠ same cache entry)

### [ ] TASK-028: Security pass
Review and confirm: no secrets in source control, HTTPS redirection
enforced, HSTS enabled in non-Development, security headers middleware
(`X-Content-Type-Options`, `Referrer-Policy`, `X-Frame-Options`) added,
password reset/email confirmation flows exist or are explicitly deferred
(document decision), CORS restricted to the exact Client origin(s) — not
`AllowAnyOrigin`.

**Acceptance criteria:**
- [ ] `git log -p | grep -i` sweep for connection strings/keys returns nothing
- [ ] Security headers present on responses (integration test)
- [ ] CORS policy is an explicit origin allowlist from configuration, never `*`

---

## Phase 7 — CI/CD & Deployment

### [ ] TASK-029: GitHub Actions CI pipeline
Add `.github/workflows/ci.yml`: on PR/push to `main`, restore → build
(`-warnaserror`) → run all test projects → publish test results as a check.

**Acceptance criteria:**
- [ ] Workflow runs successfully on a clean PR
- [ ] A failing test blocks the PR from showing green

### [ ] TASK-030: CD pipeline — API to Azure App Service, Client to Static Web Apps
Add `.github/workflows/cd.yml`, triggered on merge to `main`: build + publish
API artifact → deploy to Azure App Service via `azure/webapps-deploy`; build
Client → deploy to Azure Static Web Apps via
`Azure/static-web-apps-deploy`; run `dotnet ef database update` against
Azure SQL as a pipeline step using a connection string from GitHub Secrets.
Document required repo secrets (`AZURE_WEBAPP_PUBLISH_PROFILE`,
`AZURE_STATIC_WEB_APPS_API_TOKEN`, `AZURE_SQL_CONNECTION_STRING`,
`JWT_SIGNING_KEY`) in `README.md`.

**Acceptance criteria:**
- [ ] Pipeline is syntactically valid (`actionlint` or GitHub's own workflow validation passes)
- [ ] All required secrets are referenced by name, never hardcoded, and documented in README
- [ ] Migration step runs before the API deployment step (correct ordering)

---

## Notes for autonomous execution

- If a task's referenced doc is ambiguous on a specific detail not covered
  above, make the smallest reasonable decision, note it explicitly in the
  PR/commit description, and continue — do not block waiting for
  clarification.
- Do not attempt Phase 7 tasks without real Azure resource names/secrets
  available; if they aren't available in this environment, implement the
  workflow files completely and correctly but note in the PR that they are
  untested against live Azure resources.
