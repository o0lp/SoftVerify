namespace SoftVerify;

/// <summary>
/// Contains the number of passed and failed assertions recorded since the previous summary was taken.
/// </summary>
/// <param name="Passed">The number of passing assertions.</param>
/// <param name="Failed">The number of failing assertions.</param>
public readonly record struct AssertionSummary(int Passed, int Failed)
{
    /// <summary>Gets the total number of recorded assertions.</summary>
    public int Total => Passed + Failed;
}