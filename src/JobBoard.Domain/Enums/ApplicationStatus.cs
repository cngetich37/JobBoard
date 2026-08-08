namespace JobBoard.Domain.Enums;

/// <summary>
/// Defines the status states of a job application.
/// </summary>
public enum ApplicationStatus
{
    /// <summary>
    /// Application has been submitted.
    /// </summary>
    Submitted = 0,

    /// <summary>
    /// Application is under review.
    /// </summary>
    UnderReview = 1,

    /// <summary>
    /// Applicant has been shortlisted.
    /// </summary>
    Shortlisted = 2,

    /// <summary>
    /// Application has been rejected.
    /// </summary>
    Rejected = 3,

    /// <summary>
    /// Applicant has been hired.
    /// </summary>
    Hired = 4,

    /// <summary>
    /// Application was withdrawn by the applicant.
    /// </summary>
    Withdrawn = 5
}
