namespace JobBoard.Domain.Enums;

/// <summary>
/// Defines the status states of a job posting.
/// </summary>
public enum JobStatus
{
    /// <summary>
    /// Job posting is in draft form, not published.
    /// </summary>
    Draft = 0,

    /// <summary>
    /// Job posting awaits admin review.
    /// </summary>
    PendingReview = 1,

    /// <summary>
    /// Job posting is published and accepting applications.
    /// </summary>
    Published = 2,

    /// <summary>
    /// Job posting is closed and no longer accepting applications.
    /// </summary>
    Closed = 3,

    /// <summary>
    /// Job posting has expired and is no longer accepting applications.
    /// </summary>
    Expired = 4
}
