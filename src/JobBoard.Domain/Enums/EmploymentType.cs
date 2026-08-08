namespace JobBoard.Domain.Enums;

/// <summary>
/// Defines the types of employment for a job posting.
/// </summary>
public enum EmploymentType
{
    /// <summary>
    /// Full-time employment.
    /// </summary>
    FullTime = 0,

    /// <summary>
    /// Part-time employment.
    /// </summary>
    PartTime = 1,

    /// <summary>
    /// Contract-based employment.
    /// </summary>
    Contract = 2,

    /// <summary>
    /// Internship position.
    /// </summary>
    Internship = 3,

    /// <summary>
    /// Temporary employment.
    /// </summary>
    Temporary = 4
}
