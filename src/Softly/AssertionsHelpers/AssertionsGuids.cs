namespace Softly.AssertionsHelpers;

/// <summary>Implements soft assertions for <see cref="Guid"/> values.</summary>
public sealed class AssertionsGuids(Guid actual, BaseLog logging, bool failHard = false, AssertionOptions? assertionOptions = null) : IAssertionsGuids
{
    /// <summary>Gets the log used to record assertion results.</summary>
    public BaseLog Logging { get; } = logging;

    /// <inheritdoc/>
    public void Equals(Guid expected, string? message = null) => Record(actual == expected, message, $"Expected '{expected}', actual '{actual}'.", "Equals", expected.ToString());

    /// <inheritdoc/>
    public void DoesNotEqual(Guid expected, string? message = null) => Record(actual != expected, message, $"Expected a value other than '{expected}'.", "DoesNotEqual", $"not {expected}");

    /// <inheritdoc/>
    public void IsEmpty(string? message = null) => Record(actual == Guid.Empty, message, "Expected an empty GUID.", "IsEmpty", Guid.Empty.ToString());

    /// <inheritdoc/>
    public void IsNotEmpty(string? message = null) => Record(actual != Guid.Empty, message, "Expected a non-empty GUID.", "IsNotEmpty", "a non-empty GUID");

    private void Record(bool passed, string? message, string failureReason, string assertion, string expected) =>
        AssertionRecorder.Record(Logging, failHard, assertionOptions, passed, message, failureReason, assertion, expected, actual.ToString());
}
