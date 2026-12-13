using SoftVerify.Logging;
using SoftAssertions = SoftVerify.Assertions.Assertions;

namespace SoftVerify.MSTest;

[TestClass]
[TestCategory("Assertions.Strings")]
public sealed class AssertionsStringsTests
{
    [TestMethod]
    public void ContainsChecksOnlyWhetherActualContainsExpected()
    {
        var passingLog = new BaseLog(output: TextWriter.Null);
        SoftAssertions.Verify("prefix actual suffix", passingLog).Contains("actual", "substring");
        passingLog.ThrowIfFailed();

        var failingLog = new BaseLog(output: TextWriter.Null);
        SoftAssertions.Verify("actual", failingLog).Contains("prefix actual suffix", "reverse substring");

        Assert.AreEqual(1, failingLog.FailCount);
    }

    [TestMethod]
    public void StringEqualityIsOrdinalAndDoesNotTrimWhitespace()
    {
        var caseInsensitiveLog = new BaseLog(output: TextWriter.Null);
        SoftAssertions.Verify("Value", caseInsensitiveLog).Equals("value", "ignore case", ignoreCase: true);
        caseInsensitiveLog.ThrowIfFailed();

        var whitespaceLog = new BaseLog(output: TextWriter.Null);
        SoftAssertions.Verify(" Value ", whitespaceLog).Equals("Value", "preserve whitespace");

        Assert.AreEqual(1, whitespaceLog.FailCount);

        var emptyCheckLog = new BaseLog(output: TextWriter.Null);
        SoftAssertions.Verify((string?)null, emptyCheckLog).IsNullOrEmpty("null is empty");
        SoftAssertions.Verify(string.Empty, emptyCheckLog).IsNullOrEmpty("empty is empty");
        SoftAssertions.Verify(" ", emptyCheckLog).IsNotNullOrEmpty("whitespace is not empty");
        emptyCheckLog.ThrowIfFailed();

        var nullFailureLog = new BaseLog(output: TextWriter.Null);
        SoftAssertions.Verify((string?)null, nullFailureLog).IsNotNullOrEmpty("null is not non-empty");
        Assert.AreEqual(1, nullFailureLog.FailCount);
    }

    [TestMethod]
    public void StringAssertionsCoverPrefixesSuffixesRegexAndWhitespace()
    {
        var log = new BaseLog(output: TextWriter.Null);
        var assertion = SoftAssertions.Verify("Order-123.json", log);
        assertion.StartsWith("order-", "prefix ignoring case", ignoreCase: true);
        assertion.EndsWith(".json", "suffix");
        assertion.Matches(@"^Order-\d+\.json$", "pattern");
        assertion.IsNotNullOrWhiteSpace("has content");
        assertion.DoesNotContain("secret", "does not expose secret");

        SoftAssertions.Verify(" \t", log).IsNullOrWhiteSpace("whitespace only");

        Assert.AreEqual(0, log.FailCount);
    }
}