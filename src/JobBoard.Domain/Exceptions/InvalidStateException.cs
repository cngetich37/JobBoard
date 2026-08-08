namespace JobBoard.Domain.Exceptions;

/// <summary>
/// Thrown when an operation requires a resource to be in a state it is not currently in.
/// </summary>
public class InvalidStateException : DomainException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidStateException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public InvalidStateException(string message) : base(message)
    {
    }
}
