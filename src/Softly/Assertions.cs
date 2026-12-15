using Softly.AssertionsHelpers;

namespace Softly;

/// <summary>
/// Provides static assertion methods for verifying different data types.
/// </summary>
public static class Assertions
{
    /// <summary>
    /// Writes a summary of the current asynchronous execution context's assertions and resets its assertion counts.
    /// Consumers can inspect <see cref="AssertionSummary.Failed"/> in their test teardown.
    /// </summary>
    /// <returns>The passing and failing assertion counts since the previous summary was taken.</returns>
    public static AssertionSummary TakeSummary() => TestLogs.Log.TakeAssertionSummary();

    /// <summary>
    /// Verifies a boolean value using an assertion.
    /// </summary>
    /// <param name="value">The boolean value to verify.</param>
    /// <param name="logging">The logging instance for assertion reporting. Defaults to the current test log.</param>
    /// <param name="failHard">Whether to throw immediately when an assertion fails. Defaults to false.</param>
    /// <param name="options">Passing output options for this assertion; overrides the active log options.</param>
    /// <returns>An assertion object for boolean values.</returns>
    public static IAssertionsBool Verify(bool value, BaseLog? logging = null, bool failHard = false, AssertionOptions? options = null) => new AssertionsBool(value, logging ?? TestLogs.Log, failHard, options);

    /// <summary>
    /// Verifies if two string values are equal using an assertion.
    /// </summary>
    /// <param name="actual">The actual string value.</param>
    /// <param name="logging">The logging instance for assertion reporting. Defaults to the current test log.</param>
    /// <param name="failHard">Whether to throw immediately when an assertion fails. Defaults to false.</param>
    /// <param name="options">Passing output options for this assertion; overrides the active log options.</param>
    /// <returns>An assertion object for string values.</returns>
    public static IAssertionsStrings Verify(string? actual, BaseLog? logging = null, bool failHard = false, AssertionOptions? options = null) => new AssertionsStrings(actual, logging ?? TestLogs.Log, failHard, options);

    /// <summary>
    /// Verifies if two integer values are equal using an assertion.
    /// </summary>
    /// <param name="actual">The actual integer value.</param>
    /// <param name="logging">The logging instance for assertion reporting. Defaults to the current test log.</param>
    /// <param name="failHard">Whether to throw immediately when an assertion fails. Defaults to false.</param>
    /// <param name="options">Passing output options for this assertion; overrides the active log options.</param>
    /// <returns>An assertion object for integer values.</returns>
    public static IAssertionsIntegers Verify(int actual, BaseLog? logging = null, bool failHard = false, AssertionOptions? options = null) => new AssertionsIntegers(actual, logging ?? TestLogs.Log, failHard, options);

    /// <summary>
    /// Verifies if two nested list collections are equal using an assertion.
    /// </summary>
    /// <param name="actual">The actual list collection.</param>
    /// <param name="logging">The logging instance for assertion reporting. Defaults to the current test log.</param>
    /// <param name="failHard">Whether to throw immediately when an assertion fails. Defaults to false.</param>
    /// <param name="options">Passing output options for this assertion; overrides the active log options.</param>
    /// <returns>An assertion object for nested list collections.</returns>
    public static IAssertionsCollections Verify(List<List<string>> actual, BaseLog? logging = null, bool failHard = false, AssertionOptions? options = null) => new AssertionsCollections(actual, logging ?? TestLogs.Log, failHard, options);

    /// <summary>
    /// Verifies if two lists of strings are equal using an assertion.
    /// </summary>
    /// <param name="actual">The actual list of strings.</param>
    /// <param name="logging">The logging instance for assertion reporting. Defaults to the current test log.</param>
    /// <param name="failHard">Whether to throw immediately when an assertion fails. Defaults to false.</param>
    /// <param name="options">Passing output options for this assertion; overrides the active log options.</param>
    /// <returns>An assertion object for lists of strings.</returns>
    public static IAssertionsLists Verify(List<string> actual, BaseLog? logging = null, bool failHard = false, AssertionOptions? options = null) => new AssertionsLists(actual, logging ?? TestLogs.Log, failHard, options);

    /// <summary>
    /// Verifies if two objects are equal using an assertion.
    /// </summary>
    /// <param name="actual">The actual dynamic object.</param>
    /// <param name="logging">The logging instance for assertion reporting.</param>
    /// <param name="failHard">Whether to throw immediately when an assertion fails. Defaults to false.</param>
    /// <param name="options">Passing output options for this assertion; overrides the active log options.</param>
    /// <returns>An assertion object for dynamic objects.</returns>
    public static IAssertionsObjects Verify(object? actual, BaseLog? logging = null, bool failHard = false, AssertionOptions? options = null) => new AssertionsObjects(actual, logging ?? TestLogs.Log, failHard, options);

    /// <summary>
    /// Factory method for creating an instance of AssertionsStatusCodes.
    /// This method initializes a new AssertionsStatusCodes object using the provided
    /// expected and actual HTTP status codes, as well as a logging mechanism.
    /// It serves as a convenient way to instantiate the AssertionsStatusCodes class.
    /// </summary>
    /// <param name="actual">The actual HTTP status code to be verified.</param>
    /// <param name="logging">The logging mechanism used to record assertion details. Defaults to the current test log.</param>
    /// <param name="failHard">Whether to throw immediately when an assertion fails. Defaults to false.</param>
    /// <param name="options">Passing output options for this assertion; overrides the active log options.</param>
    /// <returns>An instance of IAssertionsStatusCodes initialized with the provided parameters.</returns>
    public static IAssertionsStatusCodes Verify(HttpStatusCode actual, BaseLog? logging = null, bool failHard = false, AssertionOptions? options = null) => new AssertionsStatusCodes(actual, logging ?? TestLogs.Log, failHard, options);

    /// <summary>Creates assertions for any enumerable collection.</summary>
    /// <typeparam name="T">The collection element type.</typeparam>
    /// <param name="actual">The sequence to verify.</param>
    /// <param name="logging">The log used to record assertion results. Defaults to the current test log.</param>
    /// <param name="failHard">Whether to throw immediately on an assertion failure.</param>
    /// <param name="options">Passing output options for this assertion; overrides the active log options.</param>
    /// <returns>Assertions for the sequence.</returns>
    public static IAssertionsEnumerable<T> Verify<T>(IEnumerable<T>? actual, BaseLog? logging = null, bool failHard = false, AssertionOptions? options = null) => new AssertionsEnumerable<T>(actual, logging ?? TestLogs.Log, failHard, options);

    /// <summary>Creates generic numeric assertions.</summary>
    /// <typeparam name="T">The numeric type.</typeparam>
    /// <param name="actual">The value to verify.</param>
    /// <param name="logging">The log used to record assertion results. Defaults to the current test log.</param>
    /// <param name="failHard">Whether to throw immediately on an assertion failure.</param>
    /// <param name="options">Passing output options for this assertion; overrides the active log options.</param>
    /// <returns>Numeric assertions.</returns>
    public static IAssertionsNumbers<T> Verify<T>(T actual, BaseLog? logging = null, bool failHard = false, AssertionOptions? options = null) where T : INumber<T> => new AssertionsNumbers<T>(actual, logging ?? TestLogs.Log, failHard, options);

    /// <summary>Creates assertions for <see cref="DateTime"/> values.</summary>
    /// <param name="actual">The date/time value to verify.</param>
    /// <param name="logging">The log used to record assertion results. Defaults to the current test log.</param>
    /// <param name="failHard">Whether to throw immediately on an assertion failure.</param>
    /// <param name="options">Passing output options for this assertion; overrides the active log options.</param>
    public static IAssertionsDateTimes<DateTime> Verify(DateTime actual, BaseLog? logging = null, bool failHard = false, AssertionOptions? options = null) =>
        new AssertionsDateTimes<DateTime>(actual, logging ?? TestLogs.Log, (left, right) => left - right, failHard, options);

    /// <summary>Creates assertions for <see cref="DateTimeOffset"/> values, comparing instants by UTC time.</summary>
    /// <param name="actual">The date/time offset value to verify.</param>
    /// <param name="logging">The log used to record assertion results. Defaults to the current test log.</param>
    /// <param name="failHard">Whether to throw immediately on an assertion failure.</param>
    /// <param name="options">Passing output options for this assertion; overrides the active log options.</param>
    public static IAssertionsDateTimes<DateTimeOffset> Verify(DateTimeOffset actual, BaseLog? logging = null, bool failHard = false, AssertionOptions? options = null) =>
        new AssertionsDateTimes<DateTimeOffset>(actual, logging ?? TestLogs.Log, (left, right) => left - right, failHard, options);

    /// <summary>Creates assertions for enum values.</summary>
    /// <typeparam name="TEnum">An enum type.</typeparam>
    /// <param name="actual">The value to verify.</param>
    /// <param name="logging">The log used to record assertion results. Defaults to the current test log.</param>
    /// <param name="failHard">Whether to throw immediately on an assertion failure.</param>
    /// <param name="options">Passing output options for this assertion; overrides the active log options.</param>
    /// <returns>Enum assertions.</returns>
    public static IAssertionsEnums<TEnum> VerifyEnums<TEnum>(TEnum actual, BaseLog? logging = null, bool failHard = false, AssertionOptions? options = null) where TEnum : struct, Enum => new AssertionsEnums<TEnum>(actual, logging ?? TestLogs.Log, failHard, options);

    /// <summary>Records whether an action throws the requested exception type.</summary>
    /// <typeparam name="TException">The expected exception type.</typeparam>
    /// <param name="action">The action to invoke.</param>
    /// <param name="logging">The log used to record assertion results.</param>
    /// <param name="message">A descriptive assertion message.</param>
    /// <param name="failHard">Whether a failed assertion throws immediately.</param>
    /// <param name="exactType">Whether derived exception types should be rejected.</param>
    /// <param name="options">Passing output options for this assertion; overrides the active log options.</param>
    /// <returns>The expected exception when thrown; otherwise null.</returns>
    public static TException? Throws<TException>(Action action, BaseLog logging, string message, bool failHard = false, bool exactType = false, AssertionOptions? options = null)
        where TException : Exception
    {
        ArgumentNullException.ThrowIfNull(action);
        ArgumentNullException.ThrowIfNull(logging);

        try
        {
            action();
        } catch (Exception exception)
        {
            if (exception is TException expectedException && (!exactType || exception.GetType() == typeof(TException)))
            {
                logging.Pass(message, $"Expected exception '{typeof(TException).Name}' was thrown.", true,
                    FormatExceptionDetails(typeof(TException), exception, exactType), options);
                return expectedException;
            }

            logging.Fail(message, new ErrorMessage($"Expected exception '{typeof(TException).Name}', but '{exception.GetType().Name}' was thrown."), true, failHard,
                FormatExceptionDetails(typeof(TException), exception, exactType), options);
            return null;
        }

        logging.Fail(message, new ErrorMessage($"Expected exception '{typeof(TException).Name}', but no exception was thrown."), true, failHard,
            FormatExceptionDetails(typeof(TException), null, exactType), options);
        return null;
    }

    /// <summary>Records whether an action throws the requested exception type using the current test log.</summary>
    /// <typeparam name="TException">The expected exception type.</typeparam>
    /// <param name="action">The action to invoke.</param>
    /// <param name="message">A descriptive assertion message.</param>
    /// <param name="failHard">Whether a failed assertion throws immediately.</param>
    /// <param name="exactType">Whether derived exception types should be rejected.</param>
    /// <param name="options">Passing output options for this assertion; overrides the active log options.</param>
    public static TException? Throws<TException>(Action action, string message, bool failHard = false, bool exactType = false, AssertionOptions? options = null)
        where TException : Exception => Throws<TException>(action, TestLogs.Log, message, failHard, exactType, options);

    /// <summary>Records whether an asynchronous action throws the requested exception type.</summary>
    /// <typeparam name="TException">The expected exception type.</typeparam>
    /// <param name="action">The asynchronous action to invoke.</param>
    /// <param name="logging">The log used to record assertion results.</param>
    /// <param name="message">A descriptive assertion message.</param>
    /// <param name="failHard">Whether a failed assertion throws immediately.</param>
    /// <param name="exactType">Whether derived exception types should be rejected.</param>
    /// <param name="options">Passing output options for this assertion; overrides the active log options.</param>
    /// <returns>The expected exception when thrown; otherwise null.</returns>
    public static async Task<TException?> ThrowsAsync<TException>(Func<Task> action, BaseLog logging, string message, bool failHard = false, bool exactType = false, AssertionOptions? options = null)
        where TException : Exception
    {
        ArgumentNullException.ThrowIfNull(action);
        ArgumentNullException.ThrowIfNull(logging);

        try
        {
            await action().ConfigureAwait(false);
        } catch (Exception exception)
        {
            if (exception is TException expectedException && (!exactType || exception.GetType() == typeof(TException)))
            {
                logging.Pass(message, $"Expected exception '{typeof(TException).Name}' was thrown.", true,
                    FormatExceptionDetails(typeof(TException), exception, exactType), options);
                return expectedException;
            }

            logging.Fail(message, new ErrorMessage($"Expected exception '{typeof(TException).Name}', but '{exception.GetType().Name}' was thrown."), true, failHard,
                FormatExceptionDetails(typeof(TException), exception, exactType), options);
            return null;
        }

        logging.Fail(message, new ErrorMessage($"Expected exception '{typeof(TException).Name}', but no exception was thrown."), true, failHard,
            FormatExceptionDetails(typeof(TException), null, exactType), options);
        return null;
    }

    /// <summary>Records whether an asynchronous action throws the requested exception type using the current test log.</summary>
    /// <typeparam name="TException">The expected exception type.</typeparam>
    /// <param name="action">The asynchronous action to invoke.</param>
    /// <param name="message">A descriptive assertion message.</param>
    /// <param name="failHard">Whether a failed assertion throws immediately.</param>
    /// <param name="exactType">Whether derived exception types should be rejected.</param>
    /// <param name="options">Passing output options for this assertion; overrides the active log options.</param>
    public static Task<TException?> ThrowsAsync<TException>(Func<Task> action, string message, bool failHard = false, bool exactType = false, AssertionOptions? options = null)
        where TException : Exception => ThrowsAsync<TException>(action, TestLogs.Log, message, failHard, exactType, options);

    private static string FormatExceptionDetails(Type expected, Exception? actual, bool exactType) => new StringBuilder()
        .AppendLine(CultureInfo.InvariantCulture, $"Assertion: {(exactType ? "ThrowsExactly" : "Throws")}")
        .AppendLine(CultureInfo.InvariantCulture, $"Expected: {expected.Name}")
        .Append(CultureInfo.InvariantCulture, $"Actual: {(actual is null ? "<no exception>" : $"{actual.GetType().Name}: {actual.Message}")}")
        .ToString();
}
