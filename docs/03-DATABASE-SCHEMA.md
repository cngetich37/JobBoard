# Database Schema & EF Core Configuration Spec

Target: SQL Server (Azure SQL compatible). Code-First via EF Core migrations.
One `IEntityTypeConfiguration<T>` class per entity in
`Infrastructure/Persistence/Configurations/`. Do not put configuration in
`OnModelCreating` inline — always use `ApplyConfigurationsFromAssembly`.

## DbContext

```csharp
// Infrastructure/Persistence/ApplicationDbContext.cs
public class ApplicationDbContext
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public DbSet<JobSeekerProfile> JobSeekerProfiles => Set<JobSeekerProfile>();
    public DbSet<EmployerProfile> EmployerProfiles => Set<EmployerProfile>();
    public DbSet<Resume> Resumes => Set<Resume>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<JobPost> JobPosts => Set<JobPost>();
    public DbSet<JobApplication> JobApplications => Set<JobApplication>();
    public DbSet<ApplicationStatusLog> ApplicationStatusLogs => Set<ApplicationStatusLog>();
    public DbSet<SiteSetting> SiteSettings => Set<SiteSetting>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
```

## Table/relationship rules (encode in `IEntityTypeConfiguration<T>`)

- `JobSeekerProfile.UserId` and `EmployerProfile.UserId`: unique index, FK to
  `AspNetUsers.Id`, `DeleteBehavior.Cascade` (deleting the Identity user
  removes the profile).
- `Resume.JobSeekerProfileId`: FK, `DeleteBehavior.Cascade`.
- `JobPost.EmployerProfileId`: FK, `DeleteBehavior.Restrict` (do not cascade-delete
  job posts if an employer profile is removed — deactivate instead).
- `JobPost.CategoryId`: FK, `DeleteBehavior.Restrict`.
- `JobApplication.JobPostId`, `.JobSeekerProfileId`, `.ResumeId`: FK,
  `DeleteBehavior.Restrict` on all three (applications are an audit trail —
  never cascade-delete them).
- `ApplicationStatusLog.JobApplicationId`: FK, `DeleteBehavior.Cascade`.
- `Category.ParentCategoryId`: self-referencing FK, nullable, `DeleteBehavior.Restrict`.
- `SiteSetting.Key`: configure as the primary key (`HasKey(s => s.Key)`),
  `nvarchar(100)`.

## Column type precision (Fluent API, not data annotations)

- All `decimal` salary fields: `HasColumnType("decimal(18,2)")`.
- `JobPost.Title`: `HasMaxLength(200)`, required.
- `JobPost.Description`: `HasColumnType("nvarchar(max)")`, required.
- `EmployerProfile.CompanyName`: `HasMaxLength(200)`, required.
- `Category.Name`: `HasMaxLength(100)`, required, unique index.
- All `AuditableEntity.CreatedAt`/`LastModifiedAt`: `datetimeoffset`.

## Indexes required (performance-critical — search path)

```csharp
// JobPostConfiguration
builder.HasIndex(j => new { j.Status, j.CategoryId, j.LocationCity, j.PostedAt })
    .HasDatabaseName("IX_JobPost_Status_CategoryId_City_PostedAt");

builder.HasIndex(j => j.EmployerProfileId);

// JobApplicationConfiguration
builder.HasIndex(a => new { a.JobPostId, a.JobSeekerProfileId })
    .IsUnique(false); // uniqueness of *active* applications is a domain rule, not a DB constraint

builder.HasIndex(a => a.JobSeekerProfileId);
```

## Seed data (via `HasData` in configurations, or a `DbInitializer` run at
startup in `Development` only — do not seed in `Production`)

- Identity roles: `JobSeeker`, `Employer`, `Admin` (fixed GUIDs, seeded via
  migration so they exist before any user registers).
- `Category` starter set: "Software Engineering", "Data & Analytics",
  "Design", "Product Management", "Sales", "Marketing", "Customer Support",
  "Operations", "Finance & Accounting", "Human Resources" — flat, no
  sub-categories needed for v1.
- One `Admin` user seeded **only** in `Development` environment via
  `appsettings.Development.json` + `UserManager`, never hardcoded with a
  real password in source.

## Migration workflow (document in README too)

```bash
dotnet ef migrations add <Name> \
  --project src/JobBoard.Infrastructure \
  --startup-project src/JobBoard.API \
  --output-dir Persistence/Migrations

dotnet ef database update \
  --project src/JobBoard.Infrastructure \
  --startup-project src/JobBoard.API
```
