namespace JobBoard.Domain.Exceptions;

/// <summary>
/// Thrown when a job application cannot be created because the job is not accepting applications.
/// </summary>
public class JobNotAcceptingApplicationsException : DomainException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="JobNotAcceptingApplicationsException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public JobNotAcceptingApplicationsException(string message) : base(message)
    {
    }
}
