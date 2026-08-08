# Domain Model Specification

Exact entity shapes. Copilot must implement these as-is in
`JobBoard.Domain/Entities/` and `JobBoard.Domain/Enums/`. Do not add fields
that aren't listed here without flagging it; do not omit fields listed here.

## Base types

```csharp
// Domain/Entities/Common/BaseEntity.cs
public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
}

// Domain/Entities/Common/AuditableEntity.cs
public abstract class AuditableEntity : BaseEntity
{
    public DateTimeOffset CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTimeOffset? LastModifiedAt { get; set; }
    public string? LastModifiedBy { get; set; }
}
```

## Enums (`Domain/Enums/`)

```csharp
public enum UserRole { JobSeeker, Employer, Admin }

public enum JobStatus { Draft, PendingReview, Published, Closed, Expired }

public enum EmploymentType { FullTime, PartTime, Contract, Internship, Temporary }

public enum ApplicationStatus { Submitted, UnderReview, Shortlisted, Rejected, Hired, Withdrawn }
```

## Entities

### ApplicationUser (extends `IdentityUser<Guid>`, in Infrastructure — see note)
Lives in `Infrastructure/Identity/ApplicationUser.cs` since it extends
`IdentityUser<Guid>` (an Infrastructure/Identity concern), not in Domain.
```csharp
public class ApplicationUser : IdentityUser<Guid>
{
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; }
}
```

### JobSeekerProfile (Domain)
```csharp
public class JobSeekerProfile : AuditableEntity
{
    public Guid UserId { get; set; }              // FK -> ApplicationUser.Id
    public string? Headline { get; set; }
    public string? Bio { get; set; }
    public string? LocationCity { get; set; }
    public string? LocationCountry { get; set; }
    public int? YearsOfExperience { get; set; }

    public ICollection<Resume> Resumes { get; set; } = [];
    public ICollection<JobApplication> Applications { get; set; } = [];
}
```

### Resume (Domain)
```csharp
public class Resume : AuditableEntity
{
    public Guid JobSeekerProfileId { get; set; }
    public JobSeekerProfile JobSeekerProfile { get; set; } = default!;
    public string FileUrl { get; set; } = default!;   // Azure Blob Storage path
    public string FileName { get; set; } = default!;
    public bool IsPrimary { get; set; }
}
```

### EmployerProfile (Domain)
```csharp
public class EmployerProfile : AuditableEntity
{
    public Guid UserId { get; set; }               // FK -> ApplicationUser.Id
    public string CompanyName { get; set; } = default!;
    public string? CompanyDescription { get; set; }
    public string? LogoUrl { get; set; }
    public string? WebsiteUrl { get; set; }
    public string? Industry { get; set; }

    public ICollection<JobPost> JobPosts { get; set; } = [];
}
```

### Category (Domain)
```csharp
public class Category : BaseEntity
{
    public string Name { get; set; } = default!;
    public Guid? ParentCategoryId { get; set; }
    public Category? ParentCategory { get; set; }
    public ICollection<Category> SubCategories { get; set; } = [];
}
```

### JobPost (Domain)
```csharp
public class JobPost : AuditableEntity
{
    public Guid EmployerProfileId { get; set; }
    public EmployerProfile EmployerProfile { get; set; } = default!;
    public Guid CategoryId { get; set; }
    public Category Category { get; set; } = default!;

    public string Title { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string? Responsibilities { get; set; }
    public string? Requirements { get; set; }

    public string? LocationCity { get; set; }
    public string? LocationCountry { get; set; }
    public bool IsRemote { get; set; }

    public EmploymentType EmploymentType { get; set; }

    public decimal? SalaryMin { get; set; }
    public decimal? SalaryMax { get; set; }
    public string SalaryCurrency { get; set; } = "USD";

    public JobStatus Status { get; set; } = JobStatus.Draft;
    public DateTimeOffset? PostedAt { get; set; }
    public DateTimeOffset? ExpiresAt { get; set; }
    public DateTimeOffset? ClosedAt { get; set; }

    public ICollection<JobApplication> Applications { get; set; } = [];
}
```

### JobApplication (Domain)
```csharp
public class JobApplication : AuditableEntity
{
    public Guid JobPostId { get; set; }
    public JobPost JobPost { get; set; } = default!;
    public Guid JobSeekerProfileId { get; set; }
    public JobSeekerProfile JobSeekerProfile { get; set; } = default!;
    public Guid ResumeId { get; set; }
    public Resume Resume { get; set; } = default!;

    public string? CoverLetter { get; set; }
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Submitted;
    public DateTimeOffset AppliedAt { get; set; }

    public ICollection<ApplicationStatusLog> StatusHistory { get; set; } = [];
}
```

### ApplicationStatusLog (Domain)
```csharp
public class ApplicationStatusLog : BaseEntity
{
    public Guid JobApplicationId { get; set; }
    public JobApplication JobApplication { get; set; } = default!;
    public ApplicationStatus OldStatus { get; set; }
    public ApplicationStatus NewStatus { get; set; }
    public Guid ChangedByUserId { get; set; }
    public DateTimeOffset ChangedAt { get; set; }
}
```

### SiteSetting (Domain)
```csharp
public class SiteSetting
{
    public string Key { get; set; } = default!;   // PK
    public string Value { get; set; } = default!;
    public string? Description { get; set; }
}
```

## Domain rules to encode as guard clauses / domain exceptions

Implement these as checks inside `Application` command handlers (not in the
entities themselves — keep entities as simple POCOs per the approved
dependency list), throwing a `DomainException` (or a specific subclass) that
the API's exception-handling middleware maps to HTTP 400/409:

1. A `JobPost` cannot transition `Published → Draft` directly (must go
   through `Closed` first). Invalid transitions throw
   `InvalidJobStatusTransitionException`.
2. A `JobApplication` cannot be created if the target `JobPost.Status !=
   Published` or `ExpiresAt < now`. Throws `JobNotAcceptingApplicationsException`.
3. A `JobSeekerProfile` cannot submit more than one active (non-Withdrawn,
   non-Rejected) `JobApplication` for the same `JobPostId`. Throws
   `DuplicateApplicationException`.
4. Only the `EmployerProfile` that owns a `JobPost` (or an `Admin`) may
   change its `Status` or view its applicants — enforced via the
   `OwnsJobPosting` authorization policy at the API layer, not duplicated in
   Domain.
5. A `Resume` marked `IsPrimary = true` must be the only primary resume for
   that `JobSeekerProfile` — enforce by unsetting any previous primary in
   the same command handler transaction.
