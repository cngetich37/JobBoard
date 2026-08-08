namespace JobBoard.Domain.Exceptions;

/// <summary>
/// Thrown when an invalid job status transition is attempted.
/// </summary>
public class InvalidJobStatusTransitionException : DomainException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidJobStatusTransitionException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public InvalidJobStatusTransitionException(string message) : base(message)
    {
    }
}
