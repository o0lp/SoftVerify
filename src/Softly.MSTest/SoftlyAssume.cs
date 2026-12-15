namespace Softly.MSTest;

/// <summary>Marks a test inconclusive instead of failed when a precondition does not hold.</summary>
public static class SoftlyAssume
{
    /// <summary>Ends the test as inconclusive when <paramref name="condition"/> is false.</summary>
    /// <param name="condition">The precondition that must hold for the test to be meaningful.</param>
    /// <param name="message">Why the precondition is required, for example "feature flag enabled".</param>
    public static void That(bool condition, string? message = null)
    {
        if (!condition)
        {
            Assert.Inconclusive(message ?? "Assumption failed.");
        }
    }
}
