namespace JobBoard.Domain.Exceptions;

/// <summary>
/// Thrown when a job seeker attempts to apply to the same job posting multiple times with active applications.
/// </summary>
public class DuplicateApplicationException : DomainException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DuplicateApplicationException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public DuplicateApplicationException(string message) : base(message)
    {
    }
}
