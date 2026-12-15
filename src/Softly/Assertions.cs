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

    /// <summary>Creates assertions for a dictionary or other sequence of key/value pairs.</summary>
    /// <typeparam name="TKey">The key type.</typeparam>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="actual">The dictionary to verify.</param>
    /// <param name="logging">The log used to record assertion results. Defaults to the current test log.</param>
    /// <param name="failHard">Whether to throw immediately on an assertion failure.</param>
    /// <param name="options">Passing output options for this assertion; overrides the active log options.</param>
    public static IAssertionsDictionaries<TKey, TValue> VerifyDictionary<TKey, TValue>(IEnumerable<KeyValuePair<TKey, TValue>>? actual, BaseLog? logging = null, bool failHard = false, AssertionOptions? options = null) =>
        new AssertionsDictionaries<TKey, TValue>(actual, logging ?? TestLogs.Log, failHard, options);

    /// <summary>Creates assertions for <see cref="Guid"/> values.</summary>
    /// <param name="actual">The value to verify.</param>
    /// <param name="logging">The log used to record assertion results. Defaults to the current test log.</param>
    /// <param name="failHard">Whether to throw immediately on an assertion failure.</param>
    /// <param name="options">Passing output options for this assertion; overrides the active log options.</param>
    public static IAssertionsGuids Verify(Guid actual, BaseLog? logging = null, bool failHard = false, AssertionOptions? options = null) => new AssertionsGuids(actual, logging ?? TestLogs.Log, failHard, options);

    /// <summary>Creates assertions for <see cref="TimeSpan"/> values such as durations.</summary>
    /// <param name="actual">The value to verify.</param>
    /// <param name="logging">The log used to record assertion results. Defaults to the current test log.</param>
    /// <param name="failHard">Whether to throw immediately on an assertion failure.</param>
    /// <param name="options">Passing output options for this assertion; overrides the active log options.</param>
    public static IAssertionsTimeSpans Verify(TimeSpan actual, BaseLog? logging = null, bool failHard = false, AssertionOptions? options = null) => new AssertionsTimeSpans(actual, logging ?? TestLogs.Log, failHard, options);

    /// <summary>Creates assertions for <see cref="Uri"/> values.</summary>
    /// <param name="actual">The value to verify.</param>
    /// <param name="logging">The log used to record assertion results. Defaults to the current test log.</param>
    /// <param name="failHard">Whether to throw immediately on an assertion failure.</param>
    /// <param name="options">Passing output options for this assertion; overrides the active log options.</param>
    public static IAssertionsUris Verify(Uri? actual, BaseLog? logging = null, bool failHard = false, AssertionOptions? options = null) => new AssertionsUris(actual, logging ?? TestLogs.Log, failHard, options);

    /// <summary>Creates assertions for an <see cref="HttpResponseMessage"/>.</summary>
    /// <param name="actual">The response to verify.</param>
    /// <param name="logging">The log used to record assertion results. Defaults to the current test log.</param>
    /// <param name="failHard">Whether to throw immediately on an assertion failure.</param>
    /// <param name="options">Passing output options for this assertion; overrides the active log options.</param>
    public static IAssertionsHttpResponses Verify(HttpResponseMessage? actual, BaseLog? logging = null, bool failHard = false, AssertionOptions? options = null) => new AssertionsHttpResponses(actual, logging ?? TestLogs.Log, failHard, options);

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

    /// <summary>Records whether an action completes without throwing.</summary>
    /// <param name="action">The action to invoke.</param>
    /// <param name="message">A descriptive assertion message.</param>
    /// <param name="logging">The log used to record assertion results. Defaults to the current test log.</param>
    /// <param name="failHard">Whether a failed assertion throws immediately.</param>
    /// <param name="options">Passing output options for this assertion; overrides the active log options.</param>
    public static void DoesNotThrow(Action action, string? message = null, BaseLog? logging = null, bool failHard = false, AssertionOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(action);
        Exception? thrown = null;
        try
        {
            action();
        } catch (Exception exception)
        {
            thrown = exception;
        }

        RecordDoesNotThrow(thrown, message, logging, failHard, options);
    }

    /// <summary>Records whether an asynchronous action completes without throwing.</summary>
    /// <param name="action">The asynchronous action to invoke.</param>
    /// <param name="message">A descriptive assertion message.</param>
    /// <param name="logging">The log used to record assertion results. Defaults to the current test log.</param>
    /// <param name="failHard">Whether a failed assertion throws immediately.</param>
    /// <param name="options">Passing output options for this assertion; overrides the active log options.</param>
    public static async Task DoesNotThrowAsync(Func<Task> action, string? message = null, BaseLog? logging = null, bool failHard = false, AssertionOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(action);
        Exception? thrown = null;
        try
        {
            await action().ConfigureAwait(false);
        } catch (Exception exception)
        {
            thrown = exception;
        }

        RecordDoesNotThrow(thrown, message, logging, failHard, options);
    }

    /// <summary>Records whether an action throws the requested exception type with a message containing the expected text.</summary>
    /// <typeparam name="TException">The expected exception type.</typeparam>
    /// <param name="action">The action to invoke.</param>
    /// <param name="expectedMessageContains">Text the exception message must contain.</param>
    /// <param name="message">A descriptive assertion message.</param>
    /// <param name="logging">The log used to record assertion results. Defaults to the current test log.</param>
    /// <param name="failHard">Whether a failed assertion throws immediately.</param>
    /// <param name="options">Passing output options for this assertion; overrides the active log options.</param>
    /// <returns>The expected exception when thrown; otherwise null.</returns>
    public static TException? ThrowsWithMessage<TException>(Action action, string expectedMessageContains, string? message = null, BaseLog? logging = null, bool failHard = false, AssertionOptions? options = null)
        where TException : Exception
    {
        var log = logging ?? TestLogs.Log;
        var exception = Throws<TException>(action, log, message!, failHard, false, options);
        VerifyExceptionMessage(exception, expectedMessageContains, message, log, failHard, options);
        return exception;
    }

    /// <summary>Records whether an asynchronous action throws the requested exception type with a message containing the expected text.</summary>
    /// <typeparam name="TException">The expected exception type.</typeparam>
    /// <param name="action">The asynchronous action to invoke.</param>
    /// <param name="expectedMessageContains">Text the exception message must contain.</param>
    /// <param name="message">A descriptive assertion message.</param>
    /// <param name="logging">The log used to record assertion results. Defaults to the current test log.</param>
    /// <param name="failHard">Whether a failed assertion throws immediately.</param>
    /// <param name="options">Passing output options for this assertion; overrides the active log options.</param>
    /// <returns>The expected exception when thrown; otherwise null.</returns>
    public static async Task<TException?> ThrowsWithMessageAsync<TException>(Func<Task> action, string expectedMessageContains, string? message = null, BaseLog? logging = null, bool failHard = false, AssertionOptions? options = null)
        where TException : Exception
    {
        var log = logging ?? TestLogs.Log;
        var exception = await ThrowsAsync<TException>(action, log, message!, failHard, false, options).ConfigureAwait(false);
        VerifyExceptionMessage(exception, expectedMessageContains, message, log, failHard, options);
        return exception;
    }

    /// <summary>
    /// Polls a condition until it is true or the timeout elapses, then records a single pass or fail.
    /// Exceptions thrown by the condition count as "not yet satisfied".
    /// </summary>
    /// <param name="condition">The condition to poll.</param>
    /// <param name="timeout">The maximum time to wait.</param>
    /// <param name="message">A descriptive assertion message.</param>
    /// <param name="pollInterval">The delay between attempts. Defaults to 250 milliseconds.</param>
    /// <param name="logging">The log used to record assertion results. Defaults to the current test log.</param>
    /// <param name="failHard">Whether a failed assertion throws immediately.</param>
    /// <param name="options">Passing output options for this assertion; overrides the active log options.</param>
    /// <param name="cancellationToken">Cancels waiting.</param>
    public static async Task EventuallyAsync(Func<Task<bool>> condition, TimeSpan timeout, string? message = null, TimeSpan? pollInterval = null, BaseLog? logging = null, bool failHard = false, AssertionOptions? options = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(condition);
        ArgumentOutOfRangeException.ThrowIfLessThan(timeout, TimeSpan.Zero);
        var interval = pollInterval ?? TimeSpan.FromMilliseconds(250);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(interval, TimeSpan.Zero);

        var stopwatch = Stopwatch.StartNew();
        var attempts = 0;
        Exception? lastError = null;
        var satisfied = false;
        while (true)
        {
            attempts++;
            try
            {
                satisfied = await condition().ConfigureAwait(false);
                lastError = null;
            } catch (Exception exception) when (exception is not OperationCanceledException)
            {
                lastError = exception;
            }

            if (satisfied || stopwatch.Elapsed >= timeout)
            {
                break;
            }

            var remaining = timeout - stopwatch.Elapsed;
            await Task.Delay(remaining < interval ? remaining : interval, cancellationToken).ConfigureAwait(false);
        }

        var details = new StringBuilder()
            .AppendLine("Assertion: Eventually")
            .AppendLine(CultureInfo.InvariantCulture, $"Expected: condition true within {timeout}")
            .AppendLine(CultureInfo.InvariantCulture, $"Actual: {(satisfied ? "satisfied" : "not satisfied")} after {attempts} attempt(s) in {stopwatch.Elapsed}{(lastError is null || satisfied ? string.Empty : $" (last error: {lastError.GetType().Name}: {lastError.Message})")}")
            .ToString();
        var log = logging ?? TestLogs.Log;
        if (satisfied)
        {
            log.Pass(message, $"Condition was satisfied after {attempts} attempt(s).", true, details, options);
        } else
        {
            var reason = $"Condition was not satisfied within {timeout} ({attempts} attempt(s)).{(lastError is null ? string.Empty : $" Last error: {lastError.GetType().Name}: {lastError.Message}")}";
            log.Fail(message, new ErrorMessage(reason), true, failHard, details, options);
        }
    }

    /// <summary>Polls a synchronous condition until it is true or the timeout elapses. See <see cref="EventuallyAsync(Func{Task{bool}}, TimeSpan, string?, TimeSpan?, BaseLog?, bool, AssertionOptions?, CancellationToken)"/>.</summary>
    /// <param name="condition">The condition to poll.</param>
    /// <param name="timeout">The maximum time to wait.</param>
    /// <param name="message">A descriptive assertion message.</param>
    /// <param name="pollInterval">The delay between attempts. Defaults to 250 milliseconds.</param>
    /// <param name="logging">The log used to record assertion results. Defaults to the current test log.</param>
    /// <param name="failHard">Whether a failed assertion throws immediately.</param>
    /// <param name="options">Passing output options for this assertion; overrides the active log options.</param>
    /// <param name="cancellationToken">Cancels waiting.</param>
    public static Task EventuallyAsync(Func<bool> condition, TimeSpan timeout, string? message = null, TimeSpan? pollInterval = null, BaseLog? logging = null, bool failHard = false, AssertionOptions? options = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(condition);
        return EventuallyAsync(() => Task.FromResult(condition()), timeout, message, pollInterval, logging, failHard, options, cancellationToken);
    }

    /// <summary>
    /// Runs a block of steps and records every failure inside it, including unexpected exceptions, then fails once at the end of the block
    /// if anything failed. Use it to group assertions for one step so later steps do not run against a bad state.
    /// </summary>
    /// <param name="block">The steps to run.</param>
    /// <param name="name">A name shown in the log for the block.</param>
    /// <param name="logging">The log used to record results. Defaults to the current test log.</param>
    /// <exception cref="SoftlyException">Thrown after the block when one or more failures were recorded inside it.</exception>
    public static void Soft(Action block, string? name = null, BaseLog? logging = null)
    {
        ArgumentNullException.ThrowIfNull(block);
        var log = logging ?? TestLogs.Log;
        var start = log.Count;
        try
        {
            block();
        } catch (Exception exception) when (exception is not SoftlyException)
        {
            log.Fail(name, new ErrorMessage(exception), false);
        }

        ThrowIfBlockFailed(log, start);
    }

    /// <summary>Asynchronous version of <see cref="Soft(Action, string?, BaseLog?)"/>.</summary>
    /// <param name="block">The asynchronous steps to run.</param>
    /// <param name="name">A name shown in the log for the block.</param>
    /// <param name="logging">The log used to record results. Defaults to the current test log.</param>
    /// <exception cref="SoftlyException">Thrown after the block when one or more failures were recorded inside it.</exception>
    public static async Task SoftAsync(Func<Task> block, string? name = null, BaseLog? logging = null)
    {
        ArgumentNullException.ThrowIfNull(block);
        var log = logging ?? TestLogs.Log;
        var start = log.Count;
        try
        {
            await block().ConfigureAwait(false);
        } catch (Exception exception) when (exception is not SoftlyException)
        {
            log.Fail(name, new ErrorMessage(exception), false);
        }

        ThrowIfBlockFailed(log, start);
    }

    private static void ThrowIfBlockFailed(BaseLog log, int start)
    {
        var failures = log.LogEntries.Skip(start).Where(entry => entry.LogLevel == LogLevel.Fail).ToList();
        if (failures.Count > 0)
        {
            throw new SoftlyException(failures);
        }
    }

    private static void RecordDoesNotThrow(Exception? thrown, string? message, BaseLog? logging, bool failHard, AssertionOptions? options)
    {
        var log = logging ?? TestLogs.Log;
        var details = new StringBuilder()
            .AppendLine("Assertion: DoesNotThrow")
            .AppendLine("Expected: no exception")
            .AppendLine(CultureInfo.InvariantCulture, $"Actual: {(thrown is null ? "no exception" : $"{thrown.GetType().Name}: {thrown.Message}")}")
            .ToString();
        if (thrown is null)
        {
            log.Pass(message, "No exception was thrown.", true, details, options);
        } else
        {
            log.Fail(message, new ErrorMessage(thrown), true, failHard, details, options);
        }
    }

    private static void VerifyExceptionMessage(Exception? exception, string expectedMessageContains, string? message, BaseLog log, bool failHard, AssertionOptions? options)
    {
        if (exception is not null)
        {
            Verify(exception.Message, log, failHard, options).Contains(expectedMessageContains, string.IsNullOrWhiteSpace(message) ? "Exception message" : $"{message} (exception message)");
        }
    }
}
