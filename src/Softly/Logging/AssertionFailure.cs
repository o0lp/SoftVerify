namespace Softly.Logging;

/// <summary>Describes one failed assertion; passed to <see cref="AssertionOptions.OnFailure"/>.</summary>
/// <param name="Number">The assertion number within the log.</param>
/// <param name="Message">The assertion message after redaction.</param>
/// <param name="Reason">Why the assertion failed, after redaction.</param>
/// <param name="Details">The assertion type with expected and actual values, after redaction.</param>
/// <param name="Log">The log that recorded the failure; use it to attach files with <see cref="BaseLog.AddResultFilePath(string)"/>.</param>
public sealed record AssertionFailure(int? Number, string Message, string Reason, string? Details, BaseLog Log);
