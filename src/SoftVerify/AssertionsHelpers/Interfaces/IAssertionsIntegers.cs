namespace SoftVerify.AssertionsHelpers.Interfaces;

/// <summary>
/// Interface for performing integer-based assertions to verify equality or inequality.
/// </summary>
public interface IAssertionsIntegers : IAssertionsNumbers<int>
{
    /// <summary>
    /// Gets the expected integer value, which serves as the benchmark for validation.
    /// </summary>
    int Expected { get; }

    /// <summary>
    /// Gets the actual integer value that needs to be compared against the expected value.
    /// </summary>
    int Actual { get; }

    /// <summary>
    /// Gets the logging mechanism used to record assertion results.
    /// </summary>
    BaseLog Logging { get; }
}