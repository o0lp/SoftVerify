namespace SoftVerify.Exceptions;

/// <summary>
/// Represents one or more soft assertion failures collected during a test.
/// </summary>
public sealed class SoftAssertionException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SoftAssertionException"/> class.
    /// </summary>
    /// <param name="failures">The failed assertion log entries.</param>
    public SoftAssertionException(IReadOnlyCollection<BaseConsoleLog> failures)
        : base(CreateMessage(failures))
    {
        ArgumentNullException.ThrowIfNull(failures);
        Failures = failures.ToArray();
    }

    /// <summary>
    /// Gets the failed assertion entries represented by this exception.
    /// </summary>
    public IReadOnlyList<BaseConsoleLog> Failures { get; }

    private static string CreateMessage(IReadOnlyCollection<BaseConsoleLog> failures)
    {
        ArgumentNullException.ThrowIfNull(failures);

        var message = new StringBuilder()
            .AppendLine($"{failures.Count} soft assertion(s) failed.");

        var index = 0;
        foreach (var failure in failures)
        {
            message.AppendLine()
                .AppendLine($"[FAIL] {++index}");

            if (!string.IsNullOrWhiteSpace(failure.AdditionalInfo))
            {
                message.AppendLine(failure.AdditionalInfo.TrimEnd());
            }

            message.AppendLine("Details:")
                .AppendLine((failure.Error?.FailureReason ?? failure.AdditionalInfo).Trim())
                .Append($"Message: {failure.Message}");
        }

        return message.ToString();
    }
}
