namespace JobBoard.Domain.Enums;

/// <summary>
/// Defines the roles that a user can have in the system.
/// </summary>
public enum UserRole
{
    /// <summary>
    /// A user looking for jobs.
    /// </summary>
    JobSeeker = 0,

    /// <summary>
    /// A user/company posting jobs.
    /// </summary>
    Employer = 1,

    /// <summary>
    /// A platform administrator.
    /// </summary>
    Admin = 2
}
