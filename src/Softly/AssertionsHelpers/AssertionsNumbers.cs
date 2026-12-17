namespace Softly.AssertionsHelpers;

/// <summary>Provides generic numeric assertions.</summary>
/// <typeparam name="T">A numeric type.</typeparam>
public sealed class AssertionsNumbers<T>(T actual, BaseLog logging, bool failHard = false, AssertionOptions? assertionOptions = null) : IAssertionsNumbers<T>
#if NET7_0_OR_GREATER
    where T : INumber<T>
#else
    where T : struct, IComparable<T>, IConvertible
#endif
{
    private readonly AssertionOptions? _assertionOptions = assertionOptions;
    /// <summary>Gets the actual value.</summary>
    public T Actual { get; } = actual;

    /// <summary>Gets the log used to record assertion results.</summary>
    public BaseLog Logging { get; } = logging;

    /// <inheritdoc/>
    public void Equals(T expected, string? message = null) => Record(Eq(Actual, expected), message, $"Expected '{expected}', actual '{Actual}'.", "Equals", expected, Actual);

    /// <inheritdoc/>
    public void DoesNotEqual(T expected, string? message = null) => Record(!Eq(Actual, expected), message, $"Expected value to differ from '{expected}', actual '{Actual}'.", "DoesNotEqual", expected, Actual);

    /// <inheritdoc/>
    public void IsGreaterThan(T expected, string? message = null) => Record(Gt(Actual, expected), message, $"Expected '{Actual}' to be greater than '{expected}'.", "IsGreaterThan", $"greater than {expected}", Actual);

    /// <inheritdoc/>
    public void IsGreaterThanOrEqualTo(T expected, string? message = null) => Record(Ge(Actual, expected), message, $"Expected '{Actual}' to be greater than or equal to '{expected}'.", "IsGreaterThanOrEqualTo", $"greater than or equal to {expected}", Actual);

    /// <inheritdoc/>
    public void IsLessThan(T expected, string? message = null) => Record(Lt(Actual, expected), message, $"Expected '{Actual}' to be less than '{expected}'.", "IsLessThan", $"less than {expected}", Actual);

    /// <inheritdoc/>
    public void IsLessThanOrEqualTo(T expected, string? message = null) => Record(Le(Actual, expected), message, $"Expected '{Actual}' to be less than or equal to '{expected}'.", "IsLessThanOrEqualTo", $"less than or equal to {expected}", Actual);

    /// <inheritdoc/>
    public void IsInRange(T minimum, T maximum, string? message = null)
    {
        if (Gt(minimum, maximum))
        {
            throw new ArgumentException("The minimum value cannot be greater than the maximum value.", nameof(minimum));
        }

        Record(Ge(Actual, minimum) && Le(Actual, maximum), message, $"Expected '{Actual}' to be in the inclusive range [{minimum}, {maximum}].", "IsInRange", $"[{minimum}, {maximum}]", Actual);
    }

    /// <inheritdoc/>
    public void IsCloseTo(T expected, T tolerance, string? message = null)
    {
        if (NumberOperations.IsNegative(tolerance))
        {
            throw new ArgumentOutOfRangeException(nameof(tolerance), "Tolerance cannot be negative.");
        }

        Record(IsWithinTolerance(expected, tolerance), message,
            $"Expected '{Actual}' to be within tolerance '{tolerance}' of '{expected}'.", "IsCloseTo", $"{expected} ± {tolerance}", Actual);
    }

    private static bool Eq(T left, T right) => NumberOperations.AreEqual(left, right);

    private static bool Gt(T left, T right) => NumberOperations.IsGreaterThan(left, right);

    private static bool Lt(T left, T right) => NumberOperations.IsLessThan(left, right);

    private static bool Ge(T left, T right) => Gt(left, right) || Eq(left, right);

    private static bool Le(T left, T right) => Lt(left, right) || Eq(left, right);

#if !NET7_0_OR_GREATER
    private bool IsWithinTolerance(T expected, T tolerance) => NumberOperations.IsWithinTolerance(Actual, expected, tolerance);
#else
    private bool IsWithinTolerance(T expected, T tolerance)
    {
        if (typeof(T) == typeof(double))
        {
            var actualValue = (double)(object)Actual;
            var expectedValue = (double)(object)expected;
            var toleranceValue = (double)(object)tolerance;
            return actualValue == expectedValue || (double.IsFinite(actualValue) && double.IsFinite(expectedValue) && Math.Abs(actualValue - expectedValue) <= toleranceValue);
        }

        if (typeof(T) == typeof(float))
        {
            var actualValue = (float)(object)Actual;
            var expectedValue = (float)(object)expected;
            var toleranceValue = (float)(object)tolerance;
            return actualValue == expectedValue || (float.IsFinite(actualValue) && float.IsFinite(expectedValue) && MathF.Abs(actualValue - expectedValue) <= toleranceValue);
        }

        if (typeof(T) == typeof(Half))
        {
            var actualValue = (Half)(object)Actual;
            var expectedValue = (Half)(object)expected;
            var toleranceValue = (Half)(object)tolerance;
            return actualValue == expectedValue || (Half.IsFinite(actualValue) && Half.IsFinite(expectedValue) && Half.Abs(actualValue - expectedValue) <= toleranceValue);
        }

        if (typeof(T) == typeof(decimal))
        {
            try
            {
                return decimal.Abs((decimal)(object)Actual - (decimal)(object)expected) <= (decimal)(object)tolerance;
            } catch (OverflowException)
            {
                return false;
            }
        }

        if (T.IsInteger(Actual) && T.IsInteger(expected) && T.IsInteger(tolerance))
        {
            var difference = BigInteger.Abs(BigInteger.CreateChecked(Actual) - BigInteger.CreateChecked(expected));
            return difference <= BigInteger.CreateChecked(tolerance);
        }

        return T.Abs(Actual - expected) <= tolerance;
    }
#endif

    private void Record(bool passed, string? message, string failureReason, string assertion, object expected, object actual)
    {
        var details = new StringBuilder()
            .AppendLine(CultureInfo.InvariantCulture, $"Assertion: {assertion}")
            .AppendLine(CultureInfo.InvariantCulture, $"Expected: {expected}")
            .AppendLine(CultureInfo.InvariantCulture, $"Actual: {actual}")
            .ToString();

        if (passed)
        {
            Logging.Pass(message, failureReason, true, details, _assertionOptions);
        } else
        {
            Logging.Fail(message, new ErrorMessage(failureReason), true, failHard, details, _assertionOptions);
        }
    }
}
