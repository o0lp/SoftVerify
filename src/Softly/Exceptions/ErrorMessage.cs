namespace Softly.Exceptions;

/// <summary>
/// Represents an error message containing failure reason and stack trace details.
/// </summary>
public class ErrorMessage
{
    /// <summary>
    /// The reason for the failure or error.
    /// </summary>
    public string FailureReason { get; }

    /// <summary>
    /// The stack trace associated with the error (if available).
    /// </summary>
    public string StackTrace { get; private set; }

    /// <summary>
    /// Initializes an ErrorMessage object using an exception.
    /// </summary>
    /// <param name="e">The exception to extract failure reason and stack trace from.</param>
    public ErrorMessage(Exception e)
    {
        ArgumentNullException.ThrowIfNull(e);
        FailureReason = new StringBuilder()
            .AppendLine()
            .Append(e.Message)
            .ToString();

        // Retrieves the stack trace from the exception.
        StackTrace = e.StackTrace ?? string.Empty;
    }

    /// <summary>
    /// Initializes an ErrorMessage object using a custom message.
    /// </summary>
    /// <param name="msg">The custom failure reason.</param>
    public ErrorMessage(string msg)
    {
        FailureReason = new StringBuilder()
            .AppendLine()
            .Append(msg)
            .ToString();

        // Sets stack trace to an empty string, as no exception is provided.
        StackTrace = string.Empty;
    }

    /// <summary>
    /// Initializes an ErrorMessage object using a failure reason and an existing stack trace.
    /// </summary>
    /// <param name="msg">The failure reason.</param>
    /// <param name="stackTrace">The stack trace to retain.</param>
    internal ErrorMessage(string msg, string stackTrace) : this(msg)
    {
        StackTrace = stackTrace;
    }

    /// <summary>
    /// Converts the error message to a full string representation containing
    /// failure reason and stack trace (if available).
    /// </summary>
    /// <returns>A string representation of the error message.</returns>
    public override string ToString()
    {
        return new StringBuilder()
            .Append(FailureReason)
            .AppendLine()
            .Append(StackTrace)
            .ToString();
    }
}
