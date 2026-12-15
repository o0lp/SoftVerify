namespace Softly.AssertionsHelpers.Interfaces;

/// <summary>Defines soft assertions for <see cref="TimeSpan"/> values such as durations and response times.</summary>
public interface IAssertionsTimeSpans
{
    /// <summary>Asserts that the duration equals the expected value.</summary>
    void Equals(TimeSpan expected, string? message = null);

    /// <summary>Asserts that the duration does not equal the specified value.</summary>
    void DoesNotEqual(TimeSpan expected, string? message = null);

    /// <summary>Asserts that the duration is greater than the specified value.</summary>
    void IsGreaterThan(TimeSpan expected, string? message = null);

    /// <summary>Asserts that the duration is less than the specified value.</summary>
    void IsLessThan(TimeSpan expected, string? message = null);

    /// <summary>Asserts that the duration is within the tolerance of the expected value.</summary>
    void IsCloseTo(TimeSpan expected, TimeSpan tolerance, string? message = null);

    /// <summary>Asserts that the duration is within the inclusive range.</summary>
    void IsInRange(TimeSpan minimum, TimeSpan maximum, string? message = null);
}
