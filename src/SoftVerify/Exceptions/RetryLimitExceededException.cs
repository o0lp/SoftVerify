namespace SoftVerify.Exceptions;

/// <summary>
/// represents errors that occur when an action exceeds its defined retry limit
/// </summary>
public class RetryLimitExceededException : Exception
{
    private const string RetryLimitExceeded = "The action has exceeded its defined retry limit!";

    /// <summary>
    /// Initializes a new instance of the <see cref="RetryLimitExceededException"/> class with a default error message.
    /// </summary>
    public RetryLimitExceededException() : this(RetryLimitExceeded)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RetryLimitExceededException"/> class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public RetryLimitExceededException(string message) : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RetryLimitExceededException"/> class with a reference to the inner exception
    /// that is the cause of this exception.
    /// </summary>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public RetryLimitExceededException(Exception innerException) : base(innerException != null ? innerException.Message : RetryLimitExceeded, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RetryLimitExceededException"/> class with a specified error message and inner exception.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public RetryLimitExceededException(string message, Exception innerException) : base(message, innerException)
    {
    }
}