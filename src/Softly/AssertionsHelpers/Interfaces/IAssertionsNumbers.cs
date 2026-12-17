namespace Softly.AssertionsHelpers.Interfaces;

/// <summary>Defines numeric comparison assertions.</summary>
/// <typeparam name="T">A numeric type.</typeparam>
public interface IAssertionsNumbers<T>
#if NET7_0_OR_GREATER
    where T : INumber<T>
#else
    where T : struct, IComparable<T>, IConvertible
#endif
{
    /// <summary>Asserts numeric equality.</summary>
    void Equals(T expected, string? message = null);

    /// <summary>Asserts numeric inequality.</summary>
    void DoesNotEqual(T expected, string? message = null);

    /// <summary>Asserts that the actual value is greater than expected.</summary>
    void IsGreaterThan(T expected, string? message = null);

    /// <summary>Asserts that the actual value is greater than or equal to expected.</summary>
    void IsGreaterThanOrEqualTo(T expected, string? message = null);

    /// <summary>Asserts that the actual value is less than expected.</summary>
    void IsLessThan(T expected, string? message = null);

    /// <summary>Asserts that the actual value is less than or equal to expected.</summary>
    void IsLessThanOrEqualTo(T expected, string? message = null);

    /// <summary>Asserts that the actual value is within the inclusive range.</summary>
    void IsInRange(T minimum, T maximum, string? message = null);

    /// <summary>Asserts that the actual value is within the non-negative tolerance of expected.</summary>
    void IsCloseTo(T expected, T tolerance, string? message = null);
}
