using JobBoard.Domain.Entities.Common;

namespace JobBoard.Domain.Entities;

/// <summary>
/// Represents a job seeker's profile.
/// </summary>
public class JobSeekerProfile : AuditableEntity
{
    /// <summary>
    /// The ID of the associated application user.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// A brief professional headline.
    /// </summary>
    public string? Headline { get; set; }

    /// <summary>
    /// A detailed biography.
    /// </summary>
    public string? Bio { get; set; }

    /// <summary>
    /// The city where the job seeker is located.
    /// </summary>
    public string? LocationCity { get; set; }

    /// <summary>
    /// The country where the job seeker is located.
    /// </summary>
    public string? LocationCountry { get; set; }

    /// <summary>
    /// The number of years of professional experience.
    /// </summary>
    public int? YearsOfExperience { get; set; }

    /// <summary>
    /// The collection of resumes owned by this job seeker.
    /// </summary>
    public ICollection<Resume> Resumes { get; set; } = [];

    /// <summary>
    /// The collection of job applications submitted by this job seeker.
    /// </summary>
    public ICollection<JobApplication> Applications { get; set; } = [];
}
