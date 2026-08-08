using JobBoard.Domain.Entities.Common;

namespace JobBoard.Domain.Entities;

/// <summary>
/// Represents a resume uploaded by a job seeker.
/// </summary>
public class Resume : AuditableEntity
{
    /// <summary>
    /// The ID of the job seeker profile that owns this resume.
    /// </summary>
    public Guid JobSeekerProfileId { get; set; }

    /// <summary>
    /// The associated job seeker profile.
    /// </summary>
    public JobSeekerProfile JobSeekerProfile { get; set; } = default!;

    /// <summary>
    /// The URL to the resume file in Azure Blob Storage.
    /// </summary>
    public string FileUrl { get; set; } = default!;

    /// <summary>
    /// The name of the resume file.
    /// </summary>
    public string FileName { get; set; } = default!;

    /// <summary>
    /// Indicates whether this is the primary resume for the job seeker.
    /// </summary>
    public bool IsPrimary { get; set; }
}
