using JobBoard.Domain.Entities.Common;
using JobBoard.Domain.Enums;

namespace JobBoard.Domain.Entities;

/// <summary>
/// Represents a log entry for a change to a job application's status.
/// </summary>
public class ApplicationStatusLog : BaseEntity
{
    /// <summary>
    /// The ID of the job application this log entry is for.
    /// </summary>
    public Guid JobApplicationId { get; set; }

    /// <summary>
    /// The associated job application.
    /// </summary>
    public JobApplication JobApplication { get; set; } = default!;

    /// <summary>
    /// The previous status.
    /// </summary>
    public ApplicationStatus OldStatus { get; set; }

    /// <summary>
    /// The new status.
    /// </summary>
    public ApplicationStatus NewStatus { get; set; }

    /// <summary>
    /// The ID of the user who made this status change.
    /// </summary>
    public Guid ChangedByUserId { get; set; }

    /// <summary>
    /// The date and time when the status change was made.
    /// </summary>
    public DateTimeOffset ChangedAt { get; set; }
}
