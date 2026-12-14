namespace SoftVerify.Extensions;

/// <summary>
/// Provides natural-language assertion extensions that delegate to the Verify assertion factories.
/// Value assertions return the original value so multiple expectations can be chained.
/// </summary>
public static class AssertionExtensions
{
    /// <summary>Asserts that a boolean value is true.</summary>
    public static bool IsTrue(this bool actual, string message) => Record(actual, () => Assertions.Verify(actual).IsTrue(message));

    /// <summary>Asserts that a boolean value is false.</summary>
    public static bool IsFalse(this bool actual, string message) => Record(actual, () => Assertions.Verify(actual).IsFalse(message));

    /// <summary>Asserts that a string equals the expected value using ordinal comparison.</summary>
    public static string? IsEqualTo(this string? actual, string? expected, string message) => Record(actual, () => Assertions.Verify(actual).Equals(expected, message));

    /// <summary>Asserts that a string equals the expected value with the selected case sensitivity.</summary>
    public static string? IsEqualTo(this string? actual, string? expected, bool ignoreCase, string message) => Record(actual, () => Assertions.Verify(actual).Equals(expected, message, ignoreCase));

    /// <summary>Asserts that a string does not equal the expected value.</summary>
    public static string? IsNotEqualTo(this string? actual, string? expected, string message) => Record(actual, () => Assertions.Verify(actual).DoesNotEqual(expected, message));

    /// <summary>Asserts that a string does not equal the expected value with the selected case sensitivity.</summary>
    public static string? IsNotEqualTo(this string? actual, string? expected, bool ignoreCase, string message) => Record(actual, () => Assertions.Verify(actual).DoesNotEqual(expected, message, ignoreCase));

    /// <summary>Asserts that a string contains the expected text.</summary>
    public static string? ContainsText(this string? actual, string expected, string message) => Record(actual, () => Assertions.Verify(actual).Contains(expected, message));

    /// <summary>Asserts that a string contains the expected text with the selected case sensitivity.</summary>
    public static string? ContainsText(this string? actual, string expected, bool ignoreCase, string message) => Record(actual, () => Assertions.Verify(actual).Contains(expected, message, ignoreCase));

    /// <summary>Asserts that a string does not contain the expected text.</summary>
    public static string? DoesNotContainText(this string? actual, string expected, string message) => Record(actual, () => Assertions.Verify(actual).DoesNotContain(expected, message));

    /// <summary>Asserts that a string does not contain the expected text with the selected case sensitivity.</summary>
    public static string? DoesNotContainText(this string? actual, string expected, bool ignoreCase, string message) => Record(actual, () => Assertions.Verify(actual).DoesNotContain(expected, message, ignoreCase));

    /// <summary>Asserts that a string starts with the expected text.</summary>
    public static string? StartsWithText(this string? actual, string expected, string message) => Record(actual, () => Assertions.Verify(actual).StartsWith(expected, message));

    /// <summary>Asserts that a string starts with the expected text with the selected case sensitivity.</summary>
    public static string? StartsWithText(this string? actual, string expected, bool ignoreCase, string message) => Record(actual, () => Assertions.Verify(actual).StartsWith(expected, message, ignoreCase));

    /// <summary>Asserts that a string ends with the expected text.</summary>
    public static string? EndsWithText(this string? actual, string expected, string message) => Record(actual, () => Assertions.Verify(actual).EndsWith(expected, message));

    /// <summary>Asserts that a string ends with the expected text with the selected case sensitivity.</summary>
    public static string? EndsWithText(this string? actual, string expected, bool ignoreCase, string message) => Record(actual, () => Assertions.Verify(actual).EndsWith(expected, message, ignoreCase));

    /// <summary>Asserts that a string is null or empty.</summary>
    public static string? IsNullOrEmpty(this string? actual, string message) => Record(actual, () => Assertions.Verify(actual).IsNullOrEmpty(message));

    /// <summary>Asserts that a string is not null or empty.</summary>
    public static string? IsNotNullOrEmpty(this string? actual, string message) => Record(actual, () => Assertions.Verify(actual).IsNotNullOrEmpty(message));

    /// <summary>Asserts that a string is null, empty, or whitespace.</summary>
    public static string? IsNullOrWhiteSpace(this string? actual, string message) => Record(actual, () => Assertions.Verify(actual).IsNullOrWhiteSpace(message));

    /// <summary>Asserts that a string contains at least one non-whitespace character.</summary>
    public static string? IsNotNullOrWhiteSpace(this string? actual, string message) => Record(actual, () => Assertions.Verify(actual).IsNotNullOrWhiteSpace(message));

    /// <summary>Asserts that a string matches a regular expression.</summary>
    public static string? Matches(this string? actual, string pattern, string message) => Record(actual, () => Assertions.Verify(actual).Matches(pattern, message));

    /// <summary>Asserts that a string matches a regular expression using the specified options.</summary>
    public static string? Matches(this string? actual, string pattern, RegexOptions options, string message) => Record(actual, () => Assertions.Verify(actual).Matches(pattern, message, options));

    /// <summary>Asserts that an integer equals the expected value.</summary>
    public static int IsEqualTo(this int actual, int expected, string message) => Record(actual, () => Assertions.Verify(actual).Equals(expected, message));

    /// <summary>Asserts that an integer does not equal the expected value.</summary>
    public static int IsNotEqualTo(this int actual, int expected, string message) => Record(actual, () => Assertions.Verify(actual).DoesNotEqual(expected, message));

    /// <summary>Asserts that a numeric value equals the expected value.</summary>
    public static T IsEqualTo<T>(this T actual, T expected, string message) where T : INumber<T> => Record(actual, () => Assertions.Verify(actual).Equals(expected, message));

    /// <summary>Asserts that a numeric value does not equal the expected value.</summary>
    public static T IsNotEqualTo<T>(this T actual, T expected, string message) where T : INumber<T> => Record(actual, () => Assertions.Verify(actual).DoesNotEqual(expected, message));

    /// <summary>Asserts that a numeric value is greater than expected.</summary>
    public static T IsGreaterThan<T>(this T actual, T expected, string message) where T : INumber<T> => Record(actual, () => Assertions.Verify(actual).IsGreaterThan(expected, message));

    /// <summary>Asserts that a numeric value is greater than or equal to expected.</summary>
    public static T IsGreaterThanOrEqualTo<T>(this T actual, T expected, string message) where T : INumber<T> => Record(actual, () => Assertions.Verify(actual).IsGreaterThanOrEqualTo(expected, message));

    /// <summary>Asserts that a numeric value is less than expected.</summary>
    public static T IsLessThan<T>(this T actual, T expected, string message) where T : INumber<T> => Record(actual, () => Assertions.Verify(actual).IsLessThan(expected, message));

    /// <summary>Asserts that a numeric value is less than or equal to expected.</summary>
    public static T IsLessThanOrEqualTo<T>(this T actual, T expected, string message) where T : INumber<T> => Record(actual, () => Assertions.Verify(actual).IsLessThanOrEqualTo(expected, message));

    /// <summary>Asserts that a numeric value is within the inclusive range.</summary>
    public static T IsInRange<T>(this T actual, T minimum, T maximum, string message) where T : INumber<T> => Record(actual, () => Assertions.Verify(actual).IsInRange(minimum, maximum, message));

    /// <summary>Asserts that a numeric value is within tolerance of expected.</summary>
    public static T IsCloseTo<T>(this T actual, T expected, T tolerance, string message) where T : INumber<T> => Record(actual, () => Assertions.Verify(actual).IsCloseTo(expected, tolerance, message));

    /// <summary>Asserts that a value is structurally equivalent to the expected object.</summary>
    public static object? IsEquivalentTo(this object? actual, object? expected, string message) => Record(actual, () => Assertions.Verify(actual).Equals(expected, message));

    /// <summary>Asserts that a value is structurally equivalent using the selected null handling and JSON formatting.</summary>
    public static object? IsEquivalentTo(this object? actual, object? expected, NullValueHandling nullValueHandling, Formatting formatting, string message) =>
        Record(actual, () => Assertions.Verify(actual).Equals(expected, message, nullValueHandling, formatting));

    /// <summary>Asserts that a value is null.</summary>
    public static object? IsNull(this object? actual, string message) => Record(actual, () => Assertions.Verify(actual).IsNull(message));

    /// <summary>Asserts that a value is not null.</summary>
    public static object? IsNotNull(this object? actual, string message) => Record(actual, () => Assertions.Verify(actual).IsNotNull(message));

    /// <summary>Asserts that a value is assignable to the requested type.</summary>
    public static object? IsInstanceOf<T>(this object? actual, string message) => Record(actual, () => Assertions.Verify(actual).IsInstanceOf<T>(message));

    /// <summary>Asserts that a value is not assignable to the requested type.</summary>
    public static object? IsNotInstanceOf<T>(this object? actual, string message) => Record(actual, () => Assertions.Verify(actual).IsNotInstanceOf<T>(message));

    /// <summary>Asserts that a value is the same object reference as expected.</summary>
    public static object? IsSameAs(this object? actual, object? expected, string message) => Record(actual, () => Assertions.Verify(actual).AreSame(expected, message));

    /// <summary>Asserts that a value is not the same object reference as expected.</summary>
    public static object? IsNotSameAs(this object? actual, object? expected, string message) => Record(actual, () => Assertions.Verify(actual).AreNotSame(expected, message));

    /// <summary>Asserts that two sequences contain equal values in the same order.</summary>
    public static IEnumerable<T>? SequenceEquals<T>(this IEnumerable<T>? actual, IEnumerable<T> expected, string message) => Record(actual, () => Assertions.Verify(actual).Equals(expected, message));

    /// <summary>Asserts that two sequences contain equal values in the same order using a comparer.</summary>
    public static IEnumerable<T>? SequenceEquals<T>(this IEnumerable<T>? actual, IEnumerable<T> expected, IEqualityComparer<T> comparer, string message) => Record(actual, () => Assertions.Verify(actual).Equals(expected, message, comparer: comparer));

    /// <summary>Asserts that two sequences contain the same values regardless of order.</summary>
    public static IEnumerable<T>? HasSameItemsAs<T>(this IEnumerable<T>? actual, IEnumerable<T> expected, string message) => Record(actual, () => Assertions.Verify(actual).Equals(expected, message, ignoreOrder: true));

    /// <summary>Asserts that two sequences contain the same values regardless of order using a comparer.</summary>
    public static IEnumerable<T>? HasSameItemsAs<T>(this IEnumerable<T>? actual, IEnumerable<T> expected, IEqualityComparer<T> comparer, string message) => Record(actual, () => Assertions.Verify(actual).Equals(expected, message, ignoreOrder: true, comparer: comparer));

    /// <summary>Asserts that a sequence contains the expected value.</summary>
    public static IEnumerable<T>? ContainsValue<T>(this IEnumerable<T>? actual, T expected, string message) => Record(actual, () => Assertions.Verify(actual).Contains(expected, message));

    /// <summary>Asserts that a sequence contains the expected value using a comparer.</summary>
    public static IEnumerable<T>? ContainsValue<T>(this IEnumerable<T>? actual, T expected, IEqualityComparer<T> comparer, string message) => Record(actual, () => Assertions.Verify(actual).Contains(expected, message, comparer));

    /// <summary>Asserts that a sequence does not contain the expected value.</summary>
    public static IEnumerable<T>? DoesNotContainValue<T>(this IEnumerable<T>? actual, T expected, string message) => Record(actual, () => Assertions.Verify(actual).DoesNotContain(expected, message));

    /// <summary>Asserts that a sequence does not contain the expected value using a comparer.</summary>
    public static IEnumerable<T>? DoesNotContainValue<T>(this IEnumerable<T>? actual, T expected, IEqualityComparer<T> comparer, string message) => Record(actual, () => Assertions.Verify(actual).DoesNotContain(expected, message, comparer));

    /// <summary>Asserts that two nested string collections are equal.</summary>
    public static List<List<string>> AreNestedCollectionsEqual(this List<List<string>> actual, List<List<string>> expected, string message) => Record(actual, () => Assertions.Verify(actual).Equals(expected, message));

    /// <summary>Asserts that a sequence has the expected number of elements.</summary>
    public static IEnumerable<T>? HasCount<T>(this IEnumerable<T>? actual, int expectedCount, string message) => Record(actual, () => Assertions.Verify(actual).HasCount(expectedCount, message));

    /// <summary>Asserts that a sequence is empty.</summary>
    public static IEnumerable<T>? IsEmpty<T>(this IEnumerable<T>? actual, string message) => Record(actual, () => Assertions.Verify(actual).IsEmpty(message));

    /// <summary>Asserts that a sequence is not empty.</summary>
    public static IEnumerable<T>? IsNotEmpty<T>(this IEnumerable<T>? actual, string message) => Record(actual, () => Assertions.Verify(actual).IsNotEmpty(message));

    /// <summary>Asserts that every sequence element satisfies the predicate.</summary>
    public static IEnumerable<T>? AllSatisfy<T>(this IEnumerable<T>? actual, Func<T, bool> predicate, string message) => Record(actual, () => Assertions.Verify(actual).AllSatisfy(predicate, message));

    /// <summary>Asserts that at least one sequence element satisfies the predicate.</summary>
    public static IEnumerable<T>? AnySatisfy<T>(this IEnumerable<T>? actual, Func<T, bool> predicate, string message) => Record(actual, () => Assertions.Verify(actual).AnySatisfy(predicate, message));

    /// <summary>Asserts that a date/time value equals the expected value.</summary>
    public static DateTime IsEqualTo(this DateTime actual, DateTime expected, string message) => Record(actual, () => Assertions.Verify(actual).Equals(expected, message));

    /// <summary>Asserts that a date/time offset equals the expected instant.</summary>
    public static DateTimeOffset IsEqualTo(this DateTimeOffset actual, DateTimeOffset expected, string message) => Record(actual, () => Assertions.Verify(actual).Equals(expected, message));

    /// <summary>Asserts that a date/time value precedes expected.</summary>
    public static DateTime IsBefore(this DateTime actual, DateTime expected, string message) => Record(actual, () => Assertions.Verify(actual).IsBefore(expected, message));

    /// <summary>Asserts that a date/time offset precedes expected.</summary>
    public static DateTimeOffset IsBefore(this DateTimeOffset actual, DateTimeOffset expected, string message) => Record(actual, () => Assertions.Verify(actual).IsBefore(expected, message));

    /// <summary>Asserts that a date/time value follows expected.</summary>
    public static DateTime IsAfter(this DateTime actual, DateTime expected, string message) => Record(actual, () => Assertions.Verify(actual).IsAfter(expected, message));

    /// <summary>Asserts that a date/time offset follows expected.</summary>
    public static DateTimeOffset IsAfter(this DateTimeOffset actual, DateTimeOffset expected, string message) => Record(actual, () => Assertions.Verify(actual).IsAfter(expected, message));

    /// <summary>Asserts that a date/time value is within tolerance of expected.</summary>
    public static DateTime IsWithin(this DateTime actual, DateTime expected, TimeSpan tolerance, string message) => Record(actual, () => Assertions.Verify(actual).IsWithin(expected, tolerance, message));

    /// <summary>Asserts that a date/time offset is within tolerance of expected.</summary>
    public static DateTimeOffset IsWithin(this DateTimeOffset actual, DateTimeOffset expected, TimeSpan tolerance, string message) => Record(actual, () => Assertions.Verify(actual).IsWithin(expected, tolerance, message));

    /// <summary>Asserts that an enum value equals the expected value.</summary>
    public static TEnum IsEnumValue<TEnum>(this TEnum actual, TEnum expected, string message) where TEnum : struct, Enum => Record(actual, () => Assertions.VerifyEnums(actual).Equals(expected, message));

    /// <summary>Asserts that an enum value is defined by its enum type.</summary>
    public static TEnum IsDefinedValue<TEnum>(this TEnum actual, string message) where TEnum : struct, Enum => Record(actual, () => Assertions.VerifyEnums(actual).IsDefined(message));

    /// <summary>Asserts that an enum value is not defined by its enum type.</summary>
    public static TEnum IsNotDefinedValue<TEnum>(this TEnum actual, string message) where TEnum : struct, Enum => Record(actual, () => Assertions.VerifyEnums(actual).IsNotDefined(message));

    /// <summary>Asserts that an HTTP status code equals the expected code.</summary>
    public static HttpStatusCode IsEqualTo(this HttpStatusCode actual, HttpStatusCode expected, string message) => Record(actual, () => Assertions.Verify(actual).Equals(expected, message));

    /// <summary>Asserts that an HTTP status code is successful.</summary>
    public static HttpStatusCode IsSuccessStatus(this HttpStatusCode actual, string message) => Record(actual, () => Assertions.Verify(actual).IsSuccess(message));

    /// <summary>Asserts that an HTTP status code is a redirection.</summary>
    public static HttpStatusCode IsRedirectionStatus(this HttpStatusCode actual, string message) => Record(actual, () => Assertions.Verify(actual).IsRedirection(message));

    /// <summary>Asserts that an HTTP status code is a client error.</summary>
    public static HttpStatusCode IsClientErrorStatus(this HttpStatusCode actual, string message) => Record(actual, () => Assertions.Verify(actual).IsClientError(message));

    /// <summary>Asserts that an HTTP status code is a server error.</summary>
    public static HttpStatusCode IsServerErrorStatus(this HttpStatusCode actual, string message) => Record(actual, () => Assertions.Verify(actual).IsServerError(message));

    /// <summary>Asserts that an HTTP status code is within the inclusive range.</summary>
    public static HttpStatusCode IsStatusInRange(this HttpStatusCode actual, HttpStatusCode minimum, HttpStatusCode maximum, string message) => Record(actual, () => Assertions.Verify(actual).IsInRange(minimum, maximum, message));

    /// <summary>Asserts that a nullable value has a value.</summary>
    public static T? HasAValue<T>(this T? actual, string message) where T : struct => Record(actual, () => Assertions.Verify((object?)actual).IsNotNull(message));

    /// <summary>Asserts that a nullable value is null.</summary>
    public static T? IsNull<T>(this T? actual, string message) where T : struct => Record(actual, () => Assertions.Verify((object?)actual).IsNull(message));

    /// <summary>Asserts that an action throws the expected exception type.</summary>
    public static TException? Throws<TException>(this Action action, string message) where TException : Exception => Assertions.Throws<TException>(action, message);

    /// <summary>Asserts that an action throws exactly the expected exception type.</summary>
    public static TException? ThrowsExactly<TException>(this Action action, string message) where TException : Exception => Assertions.Throws<TException>(action, message, exactType: true);

    /// <summary>Asserts that an asynchronous action throws the expected exception type.</summary>
    public static Task<TException?> ThrowsAsync<TException>(this Func<Task> action, string message) where TException : Exception => Assertions.ThrowsAsync<TException>(action, message);

    /// <summary>Asserts that an asynchronous action throws exactly the expected exception type.</summary>
    public static Task<TException?> ThrowsExactlyAsync<TException>(this Func<Task> action, string message) where TException : Exception => Assertions.ThrowsAsync<TException>(action, message, exactType: true);

    private static T Record<T>(T actual, Action assertion)
    {
        assertion();
        return actual;
    }
}
