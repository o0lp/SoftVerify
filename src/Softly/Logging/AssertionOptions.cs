namespace Softly.Logging;

/// <summary>Controls passing assertion output for a test log or an individual assertion.</summary>
public sealed record AssertionOptions
{
    /// <summary>Gets the default options, which write passing assertions with their details.</summary>
    public static AssertionOptions Default { get; } = new();

    /// <summary>Gets whether passing assertion lines are written. Defaults to <see langword="true"/>.</summary>
    public bool LogPassingAssertions { get; init; } = true;

    /// <summary>Gets whether expected and actual details are included with passing assertions. Defaults to <see langword="true"/>.</summary>
    public bool LogDetailedPassingAssertions { get; init; } = true;

    /// <summary>Gets whether assertion failures should throw immediately. Defaults to <see langword="false"/>.</summary>
    public bool FailHard { get; init; }

    /// <summary>Gets whether string comparisons should ignore case when no per-comparison setting is supplied. Defaults to <see langword="false"/>.</summary>
    public bool IgnoreCase { get; init; }
}