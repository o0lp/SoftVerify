namespace SoftVerify.Assertions;

/// <summary>
/// Provides static assertion methods for verifying different data types.
/// </summary>
public static class Assertions
{
    /// <summary>
    /// Verifies a boolean value using an assertion.
    /// </summary>
    /// <param name="value">The boolean value to verify.</param>
    /// <param name="logging">The logging instance for assertion reporting.</param>
    /// <param name="failHard">Whether to throw immediately when an assertion fails. Defaults to false.</param>
    /// <returns>An assertion object for boolean values.</returns>
    public static IAssertionsBool Verify(bool value, BaseLog logging, bool failHard = false) => new AssertionsBool(value, logging, failHard);

    /// <summary>
    /// Verifies if two string values are equal using an assertion.
    /// </summary>
    /// <param name="actual">The actual string value.</param>
    /// <param name="logging">The logging instance for assertion reporting.</param>
    /// <param name="failHard">Whether to throw immediately when an assertion fails. Defaults to false.</param>
    /// <returns>An assertion object for string values.</returns>
    public static IAssertionsStrings Verify(string? actual, BaseLog logging, bool failHard = false) => new AssertionsStrings(actual, logging, failHard);

    /// <summary>
    /// Verifies if two integer values are equal using an assertion.
    /// </summary>
    /// <param name="actual">The actual integer value.</param>
    /// <param name="logging">The logging instance for assertion reporting.</param>
    /// <param name="failHard">Whether to throw immediately when an assertion fails. Defaults to false.</param>
    /// <returns>An assertion object for integer values.</returns>
    public static IAssertionsIntegers Verify(int actual, BaseLog logging, bool failHard = false) => new AssertionsIntegers(actual, logging, failHard);

    /// <summary>
    /// Verifies if two nested list collections are equal using an assertion.
    /// </summary>
    /// <param name="actual">The actual list collection.</param>
    /// <param name="logging">The logging instance for assertion reporting.</param>
    /// <param name="failHard">Whether to throw immediately when an assertion fails. Defaults to false.</param>
    /// <returns>An assertion object for nested list collections.</returns>
    public static IAssertionsCollections Verify(List<List<string>> actual, BaseLog logging, bool failHard = false) => new AssertionsCollections(actual, logging, failHard);

    /// <summary>
    /// Verifies if two lists of strings are equal using an assertion.
    /// </summary>
    /// <param name="actual">The actual list of strings.</param>
    /// <param name="logging">The logging instance for assertion reporting.</param>
    /// <param name="failHard">Whether to throw immediately when an assertion fails. Defaults to false.</param>
    /// <returns>An assertion object for lists of strings.</returns>
    public static IAssertionsLists Verify(List<string> actual, BaseLog logging, bool failHard = false) => new AssertionsLists(actual, logging, failHard);

    /// <summary>
    /// Verifies if two objects are equal using an assertion.
    /// </summary>
    /// <param name="actual">The actual dynamic object.</param>
    /// <param name="logging">The logging instance for assertion reporting.</param>
    /// <param name="failHard">Whether to throw immediately when an assertion fails. Defaults to false.</param>
    /// <returns>An assertion object for dynamic objects.</returns>
    public static IAssertionsObjects Verify(object? actual, BaseLog logging, bool failHard = false) => new AssertionsObjects(actual, logging, failHard);

    /// <summary>
    /// Factory method for creating an instance of AssertionsStatusCodes.
    /// This method initializes a new AssertionsStatusCodes object using the provided
    /// expected and actual HTTP status codes, as well as a logging mechanism.
    /// It serves as a convenient way to instantiate the AssertionsStatusCodes class.
    /// </summary>
    /// <param name="actual">The actual HTTP status code to be verified.</param>
    /// <param name="logging">The logging mechanism used to record assertion details.</param>
    /// <param name="failHard">Whether to throw immediately when an assertion fails. Defaults to false.</param>
    /// <returns>An instance of IAssertionsStatusCodes initialized with the provided parameters.</returns>
    public static IAssertionsStatusCodes Verify(HttpStatusCode actual, BaseLog logging, bool failHard = false) => new AssertionsStatusCodes(actual, logging, failHard);

    /// <summary>Creates assertions for any enumerable collection.</summary>
    /// <typeparam name="T">The collection element type.</typeparam>
    /// <param name="actual">The sequence to verify.</param>
    /// <param name="logging">The log used to record assertion results.</param>
    /// <param name="failHard">Whether to throw immediately on an assertion failure.</param>
    /// <returns>Assertions for the sequence.</returns>
    public static IAssertionsEnumerable<T> Verify<T>(IEnumerable<T>? actual, BaseLog logging, bool failHard = false) => new AssertionsEnumerable<T>(actual, logging, failHard);

    /// <summary>Creates generic numeric assertions.</summary>
    /// <typeparam name="T">The numeric type.</typeparam>
    /// <param name="actual">The value to verify.</param>
    /// <param name="logging">The log used to record assertion results.</param>
    /// <param name="failHard">Whether to throw immediately on an assertion failure.</param>
    /// <returns>Numeric assertions.</returns>
    public static IAssertionsNumbers<T> VerifyNumber<T>(T actual, BaseLog logging, bool failHard = false) where T : INumber<T> => new AssertionsNumbers<T>(actual, logging, failHard);

    /// <summary>Creates assertions for <see cref="DateTime"/> values.</summary>
    public static IAssertionsDateTimes<DateTime> Verify(DateTime actual, BaseLog logging, bool failHard = false) =>
        new AssertionsDateTimes<DateTime>(actual, logging, (left, right) => left - right, failHard);

    /// <summary>Creates assertions for <see cref="DateTimeOffset"/> values, comparing instants by UTC time.</summary>
    public static IAssertionsDateTimes<DateTimeOffset> Verify(DateTimeOffset actual, BaseLog logging, bool failHard = false) =>
        new AssertionsDateTimes<DateTimeOffset>(actual, logging, (left, right) => left - right, failHard);

    /// <summary>Creates assertions for enum values.</summary>
    /// <typeparam name="TEnum">An enum type.</typeparam>
    /// <param name="actual">The value to verify.</param>
    /// <param name="logging">The log used to record assertion results.</param>
    /// <param name="failHard">Whether to throw immediately on an assertion failure.</param>
    /// <returns>Enum assertions.</returns>
    public static IAssertionsEnums<TEnum> VerifyEnum<TEnum>(TEnum actual, BaseLog logging, bool failHard = false) where TEnum : struct, Enum => new AssertionsEnums<TEnum>(actual, logging, failHard);

    /// <summary>Records whether an action throws the requested exception type.</summary>
    /// <typeparam name="TException">The expected exception type.</typeparam>
    /// <param name="action">The action to invoke.</param>
    /// <param name="logging">The log used to record assertion results.</param>
    /// <param name="message">A descriptive assertion message.</param>
    /// <param name="failHard">Whether a failed assertion throws immediately.</param>
    /// <param name="exactType">Whether derived exception types should be rejected.</param>
    /// <returns>The expected exception when thrown; otherwise null.</returns>
    public static TException? Throws<TException>(Action action, BaseLog logging, string message, bool failHard = false, bool exactType = false)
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
                logging.Pass(message, $"Expected exception '{typeof(TException).Name}' was thrown.", true);
                return expectedException;
            }

            logging.Fail(message, new ErrorMessage($"Expected exception '{typeof(TException).Name}', but '{exception.GetType().Name}' was thrown."), true, failHard);
            return null;
        }

        logging.Fail(message, new ErrorMessage($"Expected exception '{typeof(TException).Name}', but no exception was thrown."), true, failHard);
        return null;
    }

    /// <summary>Records whether an asynchronous action throws the requested exception type.</summary>
    /// <typeparam name="TException">The expected exception type.</typeparam>
    /// <param name="action">The asynchronous action to invoke.</param>
    /// <param name="logging">The log used to record assertion results.</param>
    /// <param name="message">A descriptive assertion message.</param>
    /// <param name="failHard">Whether a failed assertion throws immediately.</param>
    /// <param name="exactType">Whether derived exception types should be rejected.</param>
    /// <returns>The expected exception when thrown; otherwise null.</returns>
    public static async Task<TException?> ThrowsAsync<TException>(Func<Task> action, BaseLog logging, string message, bool failHard = false, bool exactType = false)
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
                logging.Pass(message, $"Expected exception '{typeof(TException).Name}' was thrown.", true);
                return expectedException;
            }

            logging.Fail(message, new ErrorMessage($"Expected exception '{typeof(TException).Name}', but '{exception.GetType().Name}' was thrown."), true, failHard);
            return null;
        }

        logging.Fail(message, new ErrorMessage($"Expected exception '{typeof(TException).Name}', but no exception was thrown."), true, failHard);
        return null;
    }
}