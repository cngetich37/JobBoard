using JobBoard.Domain.Entities.Common;
using JobBoard.Domain.Enums;

namespace JobBoard.Domain.Entities;

/// <summary>
/// Represents a job application submitted by a job seeker.
/// </summary>
public class JobApplication : AuditableEntity
{
    /// <summary>
    /// The ID of the job posting being applied to.
    /// </summary>
    public Guid JobPostId { get; set; }

    /// <summary>
    /// The associated job posting.
    /// </summary>
    public JobPost JobPost { get; set; } = default!;

    /// <summary>
    /// The ID of the job seeker profile submitting the application.
    /// </summary>
    public Guid JobSeekerProfileId { get; set; }

    /// <summary>
    /// The associated job seeker profile.
    /// </summary>
    public JobSeekerProfile JobSeekerProfile { get; set; } = default!;

    /// <summary>
    /// The ID of the resume attached to this application.
    /// </summary>
    public Guid ResumeId { get; set; }

    /// <summary>
    /// The associated resume.
    /// </summary>
    public Resume Resume { get; set; } = default!;

    /// <summary>
    /// An optional cover letter for this application.
    /// </summary>
    public string? CoverLetter { get; set; }

    /// <summary>
    /// The current status of the application.
    /// </summary>
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Submitted;

    /// <summary>
    /// The date and time when the application was submitted.
    /// </summary>
    public DateTimeOffset AppliedAt { get; set; }

    /// <summary>
    /// The history of status changes for this application.
    /// </summary>
    public ICollection<ApplicationStatusLog> StatusHistory { get; set; } = [];
}
