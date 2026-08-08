using JobBoard.Domain.Entities.Common;
using JobBoard.Domain.Enums;

namespace JobBoard.Domain.Entities;

/// <summary>
/// Represents a job posting.
/// </summary>
public class JobPost : AuditableEntity
{
    /// <summary>
    /// The ID of the employer who created this job posting.
    /// </summary>
    public Guid EmployerProfileId { get; set; }

    /// <summary>
    /// The associated employer profile.
    /// </summary>
    public EmployerProfile EmployerProfile { get; set; } = default!;

    /// <summary>
    /// The ID of the category this job belongs to.
    /// </summary>
    public Guid CategoryId { get; set; }

    /// <summary>
    /// The associated category.
    /// </summary>
    public Category Category { get; set; } = default!;

    /// <summary>
    /// The title of the job posting.
    /// </summary>
    public string Title { get; set; } = default!;

    /// <summary>
    /// A detailed description of the job.
    /// </summary>
    public string Description { get; set; } = default!;

    /// <summary>
    /// The responsibilities for this position.
    /// </summary>
    public string? Responsibilities { get; set; }

    /// <summary>
    /// The requirements for this position.
    /// </summary>
    public string? Requirements { get; set; }

    /// <summary>
    /// The city where the job is located.
    /// </summary>
    public string? LocationCity { get; set; }

    /// <summary>
    /// The country where the job is located.
    /// </summary>
    public string? LocationCountry { get; set; }

    /// <summary>
    /// Whether the job can be done remotely.
    /// </summary>
    public bool IsRemote { get; set; }

    /// <summary>
    /// The type of employment.
    /// </summary>
    public EmploymentType EmploymentType { get; set; }

    /// <summary>
    /// The minimum salary for this position.
    /// </summary>
    public decimal? SalaryMin { get; set; }

    /// <summary>
    /// The maximum salary for this position.
    /// </summary>
    public decimal? SalaryMax { get; set; }

    /// <summary>
    /// The currency for the salary, defaulting to USD.
    /// </summary>
    public string SalaryCurrency { get; set; } = "USD";

    /// <summary>
    /// The status of the job posting.
    /// </summary>
    public JobStatus Status { get; set; } = JobStatus.Draft;

    /// <summary>
    /// The date and time when the job posting was published.
    /// </summary>
    public DateTimeOffset? PostedAt { get; set; }

    /// <summary>
    /// The date and time when the job posting expires.
    /// </summary>
    public DateTimeOffset? ExpiresAt { get; set; }

    /// <summary>
    /// The date and time when the job posting was closed.
    /// </summary>
    public DateTimeOffset? ClosedAt { get; set; }

    /// <summary>
    /// The collection of applications received for this job posting.
    /// </summary>
    public ICollection<JobApplication> Applications { get; set; } = [];
}
