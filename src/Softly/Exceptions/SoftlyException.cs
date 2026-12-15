namespace Softly.Exceptions;

/// <summary>
/// Represents one or more soft assertion failures collected during a test.
/// </summary>
public sealed class SoftlyException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SoftlyException"/> class.
    /// </summary>
    /// <param name="failures">The failed assertion log entries.</param>
    public SoftlyException(IReadOnlyCollection<BaseConsoleLog> failures)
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
            .AppendLine(CultureInfo.InvariantCulture, $"{failures.Count} soft assertion(s) failed.");

        foreach (var failure in failures)
        {
            message.AppendLine()
                .Append(BaseConsoleLog.FormatFailure(failure));
        }

        return message.ToString();
    }
}
