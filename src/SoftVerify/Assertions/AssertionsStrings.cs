namespace SoftVerify.Assertions;

/// <summary>
/// Provides assertion methods for string values, including equality, containment, and null/empty checks.
/// Logs assertion results using the provided logging mechanism.
/// </summary>
public class AssertionsStrings(string actual, BaseLog logging) : IAssertionsStrings
{
    /// <summary>
    /// Gets the logging mechanism used to record assertion results.
    /// </summary>
    public BaseLog Logging { get; } = logging;

    /// <summary>
    /// Gets or sets the expected string value for assertions.
    /// </summary>
    public string Expected { get; set; } = string.Empty;

    /// <summary>
    /// Gets the actual string value to be validated.
    /// </summary>
    public string Actual { get; } = actual;

    /// <inheritdoc/>
    public void Equals(string expected, string message, bool ignoreCase = false)
    {
        Expected = expected;
        AreEqual(message, ignoreCase);
    }

    /// <inheritdoc/>
    public void DoesNotEqual(string expected, string message, bool ignoreCase = false)
    {
        Expected = expected;
        AreNotEqual(message, ignoreCase);
    }

    /// <inheritdoc/>
    public void Contains(string expected, string message, bool ignoreCase = false)
    {
        Expected = expected;
        ArePartiallyEqual(message, ignoreCase);
    }

    /// <inheritdoc/>
    public void IsNullOrEmpty(string message, bool ignoreCase = false)
    {
        // Count the number of assertions for logging purposes.
        var count = Logging.LogEntries.Count(x => x.IsAssertion) + 1;
        var description = new StringBuilder();

        description.AppendLine();
        description.AppendLine($"{count}. ASSERTION: Checking String Is Null Or Empty '{message}'");
        description.AppendLine($"Actual: {Actual}");
        Logging.Write(description.ToString());

        if (Actual.IsNullOrEmpty())
        {
            Logging.Pass(message, $"Actual String Is Null Or Empty for '{message}'", true);
        } else
        {
            var errorMessage = new ErrorMessage(new StringBuilder().AppendLine($"Actual String Is NOT Null or Empty: {Actual}").ToString());
            Logging.Fail(message, errorMessage, true);
        }
    }

    /// <inheritdoc/>
    public void IsNotNullOrEmpty(string message, bool ignoreCase = false)
    {
        // Count the number of assertions for logging purposes.
        var count = Logging.LogEntries.Count(x => x.IsAssertion) + 1;
        var description = new StringBuilder();
        description.AppendLine();
        description.AppendLine($"{count}. ASSERTION: Checking String Is NOT Null Or Empty '{message}'");
        description.AppendLine($"Expected: {Expected}");
        Logging.Write(description.ToString());

        if (Actual.IsNullOrEmpty())
        {
            var errorMessage = new ErrorMessage(
                new StringBuilder().AppendLine($"Actual String Is Null or Empty: {Actual}").ToString());
            Logging.Fail(message, errorMessage, true);
        } else
        {
            Logging.Pass(message, $"Actual String Is NOT Null Or Empty for '{message}'", true);
        }
    }

    /// <summary>
    /// Asserts that the expected string and the actual string are equal.
    /// Logs detailed information and captures pass/fail results.
    /// </summary>
    /// <param name="message">The assertion message to display.</param>
    /// <param name="ignoreCase">Specifies whether the comparison should ignore case.</param>
    private void AreEqual(string message, bool ignoreCase = false)
    {
        // Handles string equality assertion and logs the result.
        try
        {
            try
            {
                var count = Logging.LogEntries.Count(x => x.IsAssertion) + 1;
                var actual = Actual.Trim();
                var expected = Expected.Trim();
                actual = actual.IsNullOrEmpty() ? "<BLANK STRING>" : actual;
                expected = expected.IsNullOrEmpty() ? "<BLANK STRING>" : expected;

                var description = new StringBuilder();
                description.AppendLine();
                description.AppendLine($"{count}. ASSERTION: Checking Strings are equal for '{message}'");
                description.AppendLine($"Expected: {expected}");
                description.AppendLine($"Actual: {actual}");
                Logging.Write(description.ToString());

                Assert.IsTrue(ignoreCase
                    ? string.Equals(actual, expected, StringComparison.InvariantCultureIgnoreCase)
                    : string.Equals(actual, expected));
                Logging.Pass(message, $"Actual String and Expected string are equal for '{message}'", true);
            } catch (AssertFailedException)
            {
                var failMessage = new StringBuilder();
                failMessage.AppendLine();
                failMessage.AppendLine("String values are NOT equal.");
                failMessage.AppendLine($"Expected: {Expected}");
                failMessage.AppendLine($"Actual: {Actual}");
                var errorMessage = new ErrorMessage(failMessage.ToString());
                Logging.Fail(message, errorMessage, true);
            }
        } catch (Exception e)
        {
            var errorMessage = new ErrorMessage(e);
            Logging.Error(message, errorMessage, true);
        }
    }

    /// <summary>
    /// Asserts that the expected string is partially equal to the actual string.
    /// Logs detailed information and captures pass/fail results.
    /// </summary>
    /// <param name="message">The assertion message to display.</param>
    /// <param name="ignoreCase">Specifies whether the comparison should ignore case.</param>
    private void ArePartiallyEqual(string message, bool ignoreCase = false)
    {
        // Handles partial string equality assertion and logs the result.
        if (Expected.IsNullOrEmpty())
        {
            var errorMessage = new ErrorMessage(new StringBuilder().AppendLine("Expected string is null or empty").ToString());

            Logging.Fail(message, errorMessage, true);
            return;
        }

        if (Actual.IsNullOrEmpty())
        {
            var errorMessage = new ErrorMessage(new StringBuilder().AppendLine("Actual string is null or empty").ToString());

            Logging.Fail(message, errorMessage, true);
            return;
        }

        try
        {
            var actual = Actual.Trim();
            var count = Logging.LogEntries.Count(x => x.IsAssertion) + 1;
            var expected = Expected.Trim();

            try
            {
                if (ignoreCase)
                {
                    actual = actual.ToLower();
                    expected = expected.ToLower();
                }

                var description = new StringBuilder()
                    .AppendLine()
                    .AppendLine($"{count}. ASSERTION: Checking strings are partially equal for '{message}'")
                    .AppendLine($"Expected: {expected}")
                    .AppendLine($"Actual: {actual}");

                Logging.Write(description.ToString());

                if (actual.HasValue(expected) || expected.HasValue(actual))
                {
                    Logging.Pass(message, $"Actual String and Expected String are partially equal for '{message}'", true);
                    return;
                }

                Assert.Fail();
            } catch (AssertFailedException)
            {
                var failMessage = new StringBuilder()
                    .AppendLine("Actual is not contained within Expected")
                    .AppendLine($"Expected: {expected}")
                    .AppendLine($"Actual: {actual}");
                var errorMessage = new ErrorMessage(failMessage.ToString());

                Logging.Fail(message, errorMessage, true);
            }
        } catch (Exception e)
        {
            var errorMessage = new ErrorMessage(e);
            Logging.Error(message, errorMessage, true);
        }
    }

    /// <summary>
    /// Asserts that the expected string and the actual string are not equal.
    /// Logs detailed information and captures pass/fail results.
    /// </summary>
    /// <param name="message">The assertion message to display.</param>
    /// <param name="ignoreCase">Specifies whether the comparison should ignore case.</param>
    private void AreNotEqual(string message, bool ignoreCase = false)
    {
        // Handles string inequality assertion and logs the result.
        try
        {
            try
            {
                var actual = Actual.Trim();
                var count = Logging.LogEntries.Count(x => x.IsAssertion) + 1;
                var expected = Expected.Trim();

                actual = actual.IsNullOrEmpty() ? "<BLANK STRING From Application>" : actual;
                expected = expected.IsNullOrEmpty() ? "<BLANK STRING From Test Verification>" : expected;

                var description = new StringBuilder()
                    .AppendLine()
                    .AppendLine($"{count}. ASSERTION: Checking strings are not equal for '{message}'")
                    .AppendLine($"Expected: {expected}")
                    .AppendLine($"Actual: {actual}");
                Logging.Write(description.ToString());

                Assert.IsFalse(ignoreCase
                    ? actual.Equals(expected, StringComparison.OrdinalIgnoreCase)
                    : actual.Equals(expected));
                Logging.Pass(message, $"Actual String and Expected String are NOT equal for '{message}'", true);
            } catch (AssertFailedException)
            {
                var failMessage = new StringBuilder()
                    .AppendLine("Actual and Expected are equal but should be different")
                    .AppendLine($"Expected: {Expected}")
                    .AppendLine($"Actual: {Actual}");
                var errorMessage = new ErrorMessage(failMessage.ToString());
                Logging.Fail(message, errorMessage, true);
            }
        } catch (Exception e)
        {
            var errorMessage = new ErrorMessage(e);
            Logging.Error(message, errorMessage, true);
        }
    }
}