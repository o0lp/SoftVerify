namespace Softly.AssertionsHelpers;

/// <summary>Numeric operations that use generic math where available and fall back to <see cref="IComparable{T}"/> and <see cref="IConvertible"/> otherwise.</summary>
internal static class NumberOperations
{
#if NET7_0_OR_GREATER
    public static bool AreEqual<T>(T left, T right) where T : INumber<T> => left == right;

    public static bool IsGreaterThan<T>(T left, T right) where T : INumber<T> => left > right;

    public static bool IsLessThan<T>(T left, T right) where T : INumber<T> => left < right;

    public static bool IsNegative<T>(T value) where T : INumber<T> => value < T.Zero;
#else
    public static bool AreEqual<T>(T left, T right) where T : struct, IComparable<T>, IConvertible =>
        !IsNaN(left) && !IsNaN(right) && left.CompareTo(right) == 0;

    public static bool IsGreaterThan<T>(T left, T right) where T : struct, IComparable<T>, IConvertible =>
        !IsNaN(left) && !IsNaN(right) && left.CompareTo(right) > 0;

    public static bool IsLessThan<T>(T left, T right) where T : struct, IComparable<T>, IConvertible =>
        !IsNaN(left) && !IsNaN(right) && left.CompareTo(right) < 0;

    public static bool IsNegative<T>(T value) where T : struct, IComparable<T>, IConvertible => value switch
    {
        double d => d < 0d,
        float f => f < 0f,
        decimal m => m < 0m,
        _ => ToBigInteger(value).Sign < 0,
    };

    public static bool IsWithinTolerance<T>(T actual, T expected, T tolerance) where T : struct, IComparable<T>, IConvertible
    {
        if (actual is float actualFloat)
        {
            var expectedFloat = (float)(object)expected;
            var toleranceFloat = (float)(object)tolerance;
            return actualFloat == expectedFloat
                || (!float.IsNaN(actualFloat) && !float.IsInfinity(actualFloat) && !float.IsNaN(expectedFloat) && !float.IsInfinity(expectedFloat)
                    && MathF.Abs(actualFloat - expectedFloat) <= toleranceFloat);
        }

        if (actual is double)
        {
            var actualValue = actual.ToDouble(CultureInfo.InvariantCulture);
            var expectedValue = expected.ToDouble(CultureInfo.InvariantCulture);
            var toleranceValue = tolerance.ToDouble(CultureInfo.InvariantCulture);
            return actualValue == expectedValue
                || (!double.IsNaN(actualValue) && !double.IsInfinity(actualValue) && !double.IsNaN(expectedValue) && !double.IsInfinity(expectedValue)
                    && Math.Abs(actualValue - expectedValue) <= toleranceValue);
        }

        if (actual is decimal)
        {
            try
            {
                return Math.Abs(actual.ToDecimal(CultureInfo.InvariantCulture) - expected.ToDecimal(CultureInfo.InvariantCulture)) <= tolerance.ToDecimal(CultureInfo.InvariantCulture);
            } catch (OverflowException)
            {
                return false;
            }
        }

        var difference = BigInteger.Abs(ToBigInteger(actual) - ToBigInteger(expected));
        return difference <= ToBigInteger(tolerance);
    }

    private static bool IsNaN<T>(T value) where T : struct, IComparable<T>, IConvertible => value switch
    {
        double d => double.IsNaN(d),
        float f => float.IsNaN(f),
        _ => false,
    };

    private static BigInteger ToBigInteger<T>(T value) where T : struct, IComparable<T>, IConvertible => value is ulong u
        ? new BigInteger(u)
        : new BigInteger(value.ToInt64(CultureInfo.InvariantCulture));
#endif
}
