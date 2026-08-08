namespace JobBoard.Client.Shared.Enums;

/// <summary>
/// UI-facing copy of JobStatus for the client project. Kept in Client.Shared so the UI
/// can bind strongly-typed status values without referencing Domain projects.
/// </summary>
public enum JobStatus
{
    Draft = 0,
    PendingReview = 1,
    Published = 2,
    Closed = 3,
    Expired = 4
}

/// <summary>
/// UI-facing copy of ApplicationStatus for client-side components.
/// </summary>
public enum ApplicationStatus
{
    Submitted = 0,
    UnderReview = 1,
    Shortlisted = 2,
    Rejected = 3,
    Hired = 4,
    Withdrawn = 5
}
