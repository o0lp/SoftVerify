namespace Softly.Extensions;

/// <summary>
/// Provides natural-language assertion extensions that delegate to the Verify assertion factories.
/// Value assertions return the original value so multiple expectations can be chained.
/// </summary>
public static class AssertionExtensions
{
    /// <summary>Asserts that a boolean value is true.</summary>
    public static bool IsTrue(this bool actual, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).IsTrue(message));

    /// <summary>Asserts that a boolean value is false.</summary>
    public static bool IsFalse(this bool actual, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).IsFalse(message));

    /// <summary>Asserts that a string equals the expected value using ordinal comparison.</summary>
    public static string? IsEqualTo(this string? actual, string? expected, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).Equals(expected, message));

    /// <summary>Asserts that a string equals the expected value with the selected case sensitivity.</summary>
    public static string? IsEqualTo(this string? actual, string? expected, bool ignoreCase, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).Equals(expected, message, ignoreCase));

    /// <summary>Asserts that a string does not equal the expected value.</summary>
    public static string? IsNotEqualTo(this string? actual, string? expected, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).DoesNotEqual(expected, message));

    /// <summary>Asserts that a string does not equal the expected value with the selected case sensitivity.</summary>
    public static string? IsNotEqualTo(this string? actual, string? expected, bool ignoreCase, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).DoesNotEqual(expected, message, ignoreCase));

    /// <summary>Asserts that a string contains the expected text.</summary>
    public static string? ContainsText(this string? actual, string expected, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).Contains(expected, message));

    /// <summary>Asserts that a string contains the expected text with the selected case sensitivity.</summary>
    public static string? ContainsText(this string? actual, string expected, bool ignoreCase, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).Contains(expected, message, ignoreCase));

    /// <summary>Asserts that a string does not contain the expected text.</summary>
    public static string? DoesNotContainText(this string? actual, string expected, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).DoesNotContain(expected, message));

    /// <summary>Asserts that a string does not contain the expected text with the selected case sensitivity.</summary>
    public static string? DoesNotContainText(this string? actual, string expected, bool ignoreCase, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).DoesNotContain(expected, message, ignoreCase));

    /// <summary>Asserts that a string starts with the expected text.</summary>
    public static string? StartsWithText(this string? actual, string expected, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).StartsWith(expected, message));

    /// <summary>Asserts that a string starts with the expected text with the selected case sensitivity.</summary>
    public static string? StartsWithText(this string? actual, string expected, bool ignoreCase, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).StartsWith(expected, message, ignoreCase));

    /// <summary>Asserts that a string ends with the expected text.</summary>
    public static string? EndsWithText(this string? actual, string expected, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).EndsWith(expected, message));

    /// <summary>Asserts that a string ends with the expected text with the selected case sensitivity.</summary>
    public static string? EndsWithText(this string? actual, string expected, bool ignoreCase, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).EndsWith(expected, message, ignoreCase));

    /// <summary>Asserts that a string is null or empty.</summary>
    public static string? IsNullOrEmpty(this string? actual, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).IsNullOrEmpty(message));

    /// <summary>Asserts that a string is not null or empty.</summary>
    public static string? IsNotNullOrEmpty(this string? actual, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).IsNotNullOrEmpty(message));

    /// <summary>Asserts that a string is null, empty, or whitespace.</summary>
    public static string? IsNullOrWhiteSpace(this string? actual, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).IsNullOrWhiteSpace(message));

    /// <summary>Asserts that a string contains at least one non-whitespace character.</summary>
    public static string? IsNotNullOrWhiteSpace(this string? actual, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).IsNotNullOrWhiteSpace(message));

    /// <summary>Asserts that a string matches a regular expression.</summary>
    public static string? Matches(this string? actual, string pattern, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).Matches(pattern, message));

    /// <summary>Asserts that a string matches a regular expression using the specified options.</summary>
    public static string? Matches(this string? actual, string pattern, RegexOptions options, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? assertionOptions = null) => Record(actual, () => Assertions.Verify(actual, options: assertionOptions).Matches(pattern, message, options));

    /// <summary>Asserts that an integer equals the expected value.</summary>
    public static int IsEqualTo(this int actual, int expected, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).Equals(expected, message));

    /// <summary>Asserts that an integer does not equal the expected value.</summary>
    public static int IsNotEqualTo(this int actual, int expected, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).DoesNotEqual(expected, message));

    /// <summary>Asserts that a value equals the expected value. Works for numbers, booleans, enums, structs and any other type with value equality.</summary>
    public static T IsEqualTo<T>(this T actual, T expected, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => new Softly.AssertionsHelpers.AssertionsEquality<T>(actual, TestLogs.Log, options).Equals(expected, message));

    /// <summary>Asserts that a value does not equal the expected value. Works for numbers, booleans, enums, structs and any other type with value equality.</summary>
    public static T IsNotEqualTo<T>(this T actual, T expected, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => new Softly.AssertionsHelpers.AssertionsEquality<T>(actual, TestLogs.Log, options).DoesNotEqual(expected, message));

    /// <summary>Asserts that a numeric value is greater than expected.</summary>
    public static T IsGreaterThan<T>(this T actual, T expected, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null)
#if NET7_0_OR_GREATER
    where T : INumber<T> => Record(actual, () => Assertions.Verify(actual, options: options).IsGreaterThan(expected, message));
#else
    where T : struct, IComparable<T>, IConvertible => Record(actual, () => Assertions.Verify(actual, options: options).IsGreaterThan(expected, message));
#endif

    /// <summary>Asserts that a numeric value is greater than or equal to expected.</summary>
    public static T IsGreaterThanOrEqualTo<T>(this T actual, T expected, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null)
#if NET7_0_OR_GREATER
    where T : INumber<T> => Record(actual, () => Assertions.Verify(actual, options: options).IsGreaterThanOrEqualTo(expected, message));
#else
    where T : struct, IComparable<T>, IConvertible => Record(actual, () => Assertions.Verify(actual, options: options).IsGreaterThanOrEqualTo(expected, message));
#endif

    /// <summary>Asserts that a numeric value is less than expected.</summary>
    public static T IsLessThan<T>(this T actual, T expected, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null)
#if NET7_0_OR_GREATER
    where T : INumber<T> => Record(actual, () => Assertions.Verify(actual, options: options).IsLessThan(expected, message));
#else
    where T : struct, IComparable<T>, IConvertible => Record(actual, () => Assertions.Verify(actual, options: options).IsLessThan(expected, message));
#endif

    /// <summary>Asserts that a numeric value is less than or equal to expected.</summary>
    public static T IsLessThanOrEqualTo<T>(this T actual, T expected, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null)
#if NET7_0_OR_GREATER
    where T : INumber<T> => Record(actual, () => Assertions.Verify(actual, options: options).IsLessThanOrEqualTo(expected, message));
#else
    where T : struct, IComparable<T>, IConvertible => Record(actual, () => Assertions.Verify(actual, options: options).IsLessThanOrEqualTo(expected, message));
#endif

    /// <summary>Asserts that a numeric value is within the inclusive range.</summary>
    public static T IsInRange<T>(this T actual, T minimum, T maximum, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null)
#if NET7_0_OR_GREATER
    where T : INumber<T> => Record(actual, () => Assertions.Verify(actual, options: options).IsInRange(minimum, maximum, message));
#else
    where T : struct, IComparable<T>, IConvertible => Record(actual, () => Assertions.Verify(actual, options: options).IsInRange(minimum, maximum, message));
#endif

    /// <summary>Asserts that a numeric value is within tolerance of expected.</summary>
    public static T IsCloseTo<T>(this T actual, T expected, T tolerance, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null)
#if NET7_0_OR_GREATER
    where T : INumber<T> => Record(actual, () => Assertions.Verify(actual, options: options).IsCloseTo(expected, tolerance, message));
#else
    where T : struct, IComparable<T>, IConvertible => Record(actual, () => Assertions.Verify(actual, options: options).IsCloseTo(expected, tolerance, message));
#endif

    /// <summary>Asserts that a value is structurally equivalent to the expected object.</summary>
    public static object? IsEquivalentTo(this object? actual, object? expected, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).Equals(expected, message));

    /// <summary>Asserts that a value is structurally equivalent using the selected null handling and JSON formatting.</summary>
    public static object? IsEquivalentTo(this object? actual, object? expected, NullValueHandling nullValueHandling, Formatting formatting, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) =>
        Record(actual, () => Assertions.Verify(actual, options: options).Equals(expected, message, nullValueHandling, formatting));

    /// <summary>Asserts that a value is null.</summary>
    public static object? IsNull(this object? actual, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).IsNull(message));

    /// <summary>Asserts that a value is not null.</summary>
    public static object? IsNotNull(this object? actual, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).IsNotNull(message));

    /// <summary>Asserts that a value is assignable to the requested type.</summary>
    public static object? IsInstanceOf<T>(this object? actual, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).IsInstanceOf<T>(message));

    /// <summary>Asserts that a value is not assignable to the requested type.</summary>
    public static object? IsNotInstanceOf<T>(this object? actual, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).IsNotInstanceOf<T>(message));

    /// <summary>Asserts that a value is the same object reference as expected.</summary>
    public static object? IsSameAs(this object? actual, object? expected, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).AreSame(expected, message));

    /// <summary>Asserts that a value is not the same object reference as expected.</summary>
    public static object? IsNotSameAs(this object? actual, object? expected, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).AreNotSame(expected, message));

    /// <summary>Asserts that two sequences contain equal values in the same order.</summary>
    public static IEnumerable<T>? SequenceEquals<T>(this IEnumerable<T>? actual, IEnumerable<T> expected, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).Equals(expected, message));

    /// <summary>Asserts that two sequences contain equal values in the same order using a comparer.</summary>
    public static IEnumerable<T>? SequenceEquals<T>(this IEnumerable<T>? actual, IEnumerable<T> expected, IEqualityComparer<T> comparer, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).Equals(expected, message, comparer: comparer));

    /// <summary>Asserts that two sequences contain the same values regardless of order.</summary>
    public static IEnumerable<T>? HasSameItemsAs<T>(this IEnumerable<T>? actual, IEnumerable<T> expected, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).Equals(expected, message, ignoreOrder: true));

    /// <summary>Asserts that two sequences contain the same values regardless of order using a comparer.</summary>
    public static IEnumerable<T>? HasSameItemsAs<T>(this IEnumerable<T>? actual, IEnumerable<T> expected, IEqualityComparer<T> comparer, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).Equals(expected, message, ignoreOrder: true, comparer: comparer));

    /// <summary>Asserts that a sequence contains the expected value.</summary>
    public static IEnumerable<T>? ContainsValue<T>(this IEnumerable<T>? actual, T expected, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).Contains(expected, message));

    /// <summary>Asserts that a sequence contains the expected value using a comparer.</summary>
    public static IEnumerable<T>? ContainsValue<T>(this IEnumerable<T>? actual, T expected, IEqualityComparer<T> comparer, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).Contains(expected, message, comparer));

    /// <summary>Asserts that a sequence does not contain the expected value.</summary>
    public static IEnumerable<T>? DoesNotContainValue<T>(this IEnumerable<T>? actual, T expected, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).DoesNotContain(expected, message));

    /// <summary>Asserts that a sequence does not contain the expected value using a comparer.</summary>
    public static IEnumerable<T>? DoesNotContainValue<T>(this IEnumerable<T>? actual, T expected, IEqualityComparer<T> comparer, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).DoesNotContain(expected, message, comparer));

    /// <summary>Asserts that two nested string collections are equal.</summary>
    public static List<List<string>> AreNestedCollectionsEqual(this List<List<string>> actual, List<List<string>> expected, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).Equals(expected, message));

    /// <summary>Asserts that a sequence has the expected number of elements.</summary>
    public static IEnumerable<T>? HasCount<T>(this IEnumerable<T>? actual, int expectedCount, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).HasCount(expectedCount, message));

    /// <summary>Asserts that a sequence is empty.</summary>
    public static IEnumerable<T>? IsEmpty<T>(this IEnumerable<T>? actual, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).IsEmpty(message));

    /// <summary>Asserts that a sequence is not empty.</summary>
    public static IEnumerable<T>? IsNotEmpty<T>(this IEnumerable<T>? actual, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).IsNotEmpty(message));

    /// <summary>Asserts that every sequence element satisfies the predicate.</summary>
    public static IEnumerable<T>? AllSatisfy<T>(this IEnumerable<T>? actual, Func<T, bool> predicate, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).AllSatisfy(predicate, message));

    /// <summary>Asserts that at least one sequence element satisfies the predicate.</summary>
    public static IEnumerable<T>? AnySatisfy<T>(this IEnumerable<T>? actual, Func<T, bool> predicate, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).AnySatisfy(predicate, message));

    /// <summary>Asserts that a date/time value equals the expected value.</summary>
    public static DateTime IsEqualTo(this DateTime actual, DateTime expected, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).Equals(expected, message));

    /// <summary>Asserts that a date/time offset equals the expected instant.</summary>
    public static DateTimeOffset IsEqualTo(this DateTimeOffset actual, DateTimeOffset expected, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).Equals(expected, message));

    /// <summary>Asserts that a date/time value precedes expected.</summary>
    public static DateTime IsBefore(this DateTime actual, DateTime expected, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).IsBefore(expected, message));

    /// <summary>Asserts that a date/time offset precedes expected.</summary>
    public static DateTimeOffset IsBefore(this DateTimeOffset actual, DateTimeOffset expected, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).IsBefore(expected, message));

    /// <summary>Asserts that a date/time value follows expected.</summary>
    public static DateTime IsAfter(this DateTime actual, DateTime expected, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).IsAfter(expected, message));

    /// <summary>Asserts that a date/time offset follows expected.</summary>
    public static DateTimeOffset IsAfter(this DateTimeOffset actual, DateTimeOffset expected, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).IsAfter(expected, message));

    /// <summary>Asserts that a date/time value is within tolerance of expected.</summary>
    public static DateTime IsWithin(this DateTime actual, DateTime expected, TimeSpan tolerance, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).IsWithin(expected, tolerance, message));

    /// <summary>Asserts that a date/time offset is within tolerance of expected.</summary>
    public static DateTimeOffset IsWithin(this DateTimeOffset actual, DateTimeOffset expected, TimeSpan tolerance, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).IsWithin(expected, tolerance, message));

    /// <summary>Asserts that an enum value equals the expected value.</summary>
    public static TEnum IsEnumValue<TEnum>(this TEnum actual, TEnum expected, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) where TEnum : struct, Enum => Record(actual, () => Assertions.VerifyEnums(actual, options: options).Equals(expected, message));

    /// <summary>Asserts that an enum value is defined by its enum type.</summary>
    public static TEnum IsDefinedValue<TEnum>(this TEnum actual, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) where TEnum : struct, Enum => Record(actual, () => Assertions.VerifyEnums(actual, options: options).IsDefined(message));

    /// <summary>Asserts that an enum value is not defined by its enum type.</summary>
    public static TEnum IsNotDefinedValue<TEnum>(this TEnum actual, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) where TEnum : struct, Enum => Record(actual, () => Assertions.VerifyEnums(actual, options: options).IsNotDefined(message));

    /// <summary>Asserts that an HTTP status code equals the expected code.</summary>
    public static HttpStatusCode IsEqualTo(this HttpStatusCode actual, HttpStatusCode expected, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).Equals(expected, message));

    /// <summary>Asserts that an HTTP status code is successful.</summary>
    public static HttpStatusCode IsSuccessStatus(this HttpStatusCode actual, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).IsSuccess(message));

    /// <summary>Asserts that an HTTP status code is a redirection.</summary>
    public static HttpStatusCode IsRedirectionStatus(this HttpStatusCode actual, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).IsRedirection(message));

    /// <summary>Asserts that an HTTP status code is a client error.</summary>
    public static HttpStatusCode IsClientErrorStatus(this HttpStatusCode actual, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).IsClientError(message));

    /// <summary>Asserts that an HTTP status code is a server error.</summary>
    public static HttpStatusCode IsServerErrorStatus(this HttpStatusCode actual, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).IsServerError(message));

    /// <summary>Asserts that an HTTP status code is within the inclusive range.</summary>
    public static HttpStatusCode IsStatusInRange(this HttpStatusCode actual, HttpStatusCode minimum, HttpStatusCode maximum, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) => Record(actual, () => Assertions.Verify(actual, options: options).IsInRange(minimum, maximum, message));

    /// <summary>Asserts that a nullable value has a value.</summary>
    public static T? HasAValue<T>(this T? actual, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) where T : struct => Record(actual, () => Assertions.Verify((object?)actual, options: options).IsNotNull(message));

    /// <summary>Asserts that a nullable value is null.</summary>
    public static T? IsNull<T>(this T? actual, [CallerArgumentExpression(nameof(actual))] string message = "", AssertionOptions? options = null) where T : struct => Record(actual, () => Assertions.Verify((object?)actual, options: options).IsNull(message));

    /// <summary>Asserts that an action throws the expected exception type.</summary>
    public static TException? Throws<TException>(this Action action, [CallerArgumentExpression(nameof(action))] string message = "", AssertionOptions? options = null) where TException : Exception => Assertions.Throws<TException>(action, message, options: options);

    /// <summary>Asserts that an action throws exactly the expected exception type.</summary>
    public static TException? ThrowsExactly<TException>(this Action action, [CallerArgumentExpression(nameof(action))] string message = "", AssertionOptions? options = null) where TException : Exception => Assertions.Throws<TException>(action, message, exactType: true, options: options);

    /// <summary>Asserts that an asynchronous action throws the expected exception type.</summary>
    public static Task<TException?> ThrowsAsync<TException>(this Func<Task> action, [CallerArgumentExpression(nameof(action))] string message = "", AssertionOptions? options = null) where TException : Exception => Assertions.ThrowsAsync<TException>(action, message, options: options);

    /// <summary>Asserts that an asynchronous action throws exactly the expected exception type.</summary>
    public static Task<TException?> ThrowsExactlyAsync<TException>(this Func<Task> action, [CallerArgumentExpression(nameof(action))] string message = "", AssertionOptions? options = null) where TException : Exception => Assertions.ThrowsAsync<TException>(action, message, exactType: true, options: options);

    private static T Record<T>(T actual, Action assertion)
    {
        assertion();
        return actual;
    }
}
