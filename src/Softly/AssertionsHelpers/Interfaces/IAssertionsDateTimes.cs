namespace Softly.AssertionsHelpers.Interfaces;

/// <summary>Defines date/time comparison assertions.</summary>
/// <typeparam name="T">The date/time value type.</typeparam>
public interface IAssertionsDateTimes<T> where T : struct
{
    /// <summary>Asserts that the values are equal.</summary>
    void Equals(T expected, string? message = null);

    /// <summary>Asserts that the actual value precedes expected.</summary>
    void IsBefore(T expected, string? message = null);

    /// <summary>Asserts that the actual value follows expected.</summary>
    void IsAfter(T expected, string? message = null);

    /// <summary>Asserts that the actual value is within the specified non-negative tolerance of expected.</summary>
    void IsWithin(T expected, TimeSpan tolerance, string? message = null);
}
