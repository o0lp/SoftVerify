namespace Softly.Logging;

/// <summary>Converts a <see cref="BaseLog"/> into the text that is written to a log file.</summary>
public interface ILogFormatter
{
    /// <summary>Gets the file extension, including the leading dot, used for files this formatter produces.</summary>
    string FileExtension { get; }

    /// <summary>Formats the log.</summary>
    /// <param name="log">The log to format.</param>
    /// <param name="testName">The name of the test that produced the log, when known.</param>
    /// <returns>The complete file contents.</returns>
    string Format(BaseLog log, string? testName = null);
}
