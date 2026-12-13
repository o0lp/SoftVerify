using SoftVerify.Logging;

namespace SoftVerify.Assertions.Interfaces;

/// <summary>
/// Interface for performing boolean assertions to verify expected outcomes.
/// </summary>
public interface IAssertionsBool
{
    /// <summary>
    /// Gets the actual boolean value being asserted.
    /// </summary>
    bool ActualValue { get; }

    /// <summary>
    /// Gets the logging mechanism used to record assertion results.
    /// </summary>
    BaseLog Logging { get; }

    /// <summary>
    /// Asserts that the actual boolean value is true.
    /// Logs the result and assertion context using the provided message.
    /// </summary>
    /// <param name="message">A descriptive message for the assertion.</param>
    void IsTrue(string message);

    /// <summary>
    /// Asserts that the actual boolean value is false.
    /// Logs the result and assertion context using the provided message.
    /// </summary>
    /// <param name="message">A descriptive message for the assertion.</param>
    void IsFalse(string message);
}