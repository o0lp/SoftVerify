namespace SoftVerify.Exceptions;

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
    public string StackTrace { get; }

    /// <summary>
    /// Initializes an ErrorMessage object using an exception.
    /// </summary>
    /// <param name="e">The exception to extract failure reason and stack trace from.</param>
    public ErrorMessage(Exception e)
    {
        // Extracts the message from the exception and prepends a new line to it.
        FailureReason = Environment.NewLine + e.Message;

        // Retrieves the stack trace from the exception.
        StackTrace = e.StackTrace ?? string.Empty;
    }

    /// <summary>
    /// Initializes an ErrorMessage object using a custom message.
    /// </summary>
    /// <param name="msg">The custom failure reason.</param>
    public ErrorMessage(string msg)
    {
        // Sets the failure reason to the custom message, prepended with a new line.
        FailureReason = Environment.NewLine + msg;

        // Sets stack trace to an empty string, as no exception is provided.
        StackTrace = string.Empty;
    }

    /// <summary>
    /// Converts the error message to a full string representation containing
    /// failure reason and stack trace (if available).
    /// </summary>
    /// <returns>A string representation of the error message.</returns>
    public override string ToString()
    {
        var fullErrorMessage = ""; // Initializes an empty string to build the error message.

        // Appends the failure reason to the full error message.
        fullErrorMessage += FailureReason;

        // Appends a newline character.
        fullErrorMessage += "\r\n";

        // Appends the stack trace to the full error message.
        fullErrorMessage += StackTrace;

        // Returns the complete error message as a single string.
        return fullErrorMessage;
    }
}