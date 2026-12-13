#nullable enable
using SoftVerify.Exceptions;

namespace SoftVerify.Exceptions;

/// <summary>
/// Custom exception class for test-related errors with enhanced formatting and context.
/// Provides formatted error messages with visual separators for better readability in test output.
/// </summary>
[Serializable]
public class TestException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TestException"/> class with a formatted error message.
    /// The message is wrapped with visual separators (###) for better visibility in test logs.
    /// </summary>
    /// <param name="message">The error message describing the test failure.</param>
    public TestException(string message)
        : base(FormatMessage(message))
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TestException"/> class with a formatted error message and inner exception.
    /// Preserves the original exception stack trace while adding custom formatting.
    /// </summary>
    /// <param name="message">The error message describing the test failure.</param>
    /// <param name="innerException">The exception that caused this test failure.</param>
    public TestException(string message, Exception innerException)
        : base(FormatMessage(message), innerException)
    {
    }

    /// <summary>
    /// Formats the error message with visual separators for enhanced readability in test output.
    /// Returns an empty string if the input message is null or empty.
    /// </summary>
    /// <param name="message">The raw error message.</param>
    /// <returns>A formatted error message with visual separators, or empty string if input is null/empty.</returns>
    private static string FormatMessage(string? message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            return string.Empty;
        }

        return new StringBuilder()
            .AppendLine()
            .AppendLine("#########################################################")
            .AppendLine("TEST FAILURE:")
            .AppendLine(message)
            .AppendLine("#########################################################")
            .AppendLine()
            .ToString();
    }
}