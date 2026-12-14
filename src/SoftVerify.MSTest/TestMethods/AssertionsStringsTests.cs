using SoftVerify.Extensions;

namespace SoftVerify.MSTest.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Strings)]
public sealed class AssertionsStringsTests
{
    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void ContainsChecksOnlyWhetherActualContainsExpected()
    {
        var passingLog = new BaseLog(output: TextWriter.Null);
        Assertions.Verify("prefix actual suffix", passingLog).Contains("actual", "substring");
        passingLog.ThrowIfFailed();

        var failingLog = new BaseLog(output: TextWriter.Null);
        Assertions.Verify("actual", failingLog).Contains("prefix actual suffix", "reverse substring");

        Assert.AreEqual(1, failingLog.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void StringEqualityIsOrdinalAndDoesNotTrimWhitespace()
    {
        var caseInsensitiveLog = new BaseLog(output: TextWriter.Null);
        Assertions.Verify("Value", caseInsensitiveLog).Equals("value", "ignore case", ignoreCase: true);
        caseInsensitiveLog.ThrowIfFailed();

        var whitespaceLog = new BaseLog(output: TextWriter.Null);
        Assertions.Verify(" Value ", whitespaceLog).Equals("Value", "preserve whitespace");

        Assert.AreEqual(1, whitespaceLog.FailCount);

        var emptyCheckLog = new BaseLog(output: TextWriter.Null);
        Assertions.Verify((string?)null, emptyCheckLog).IsNullOrEmpty("null is empty");
        Assertions.Verify(string.Empty, emptyCheckLog).IsNullOrEmpty("empty is empty");
        Assertions.Verify(" ", emptyCheckLog).IsNotNullOrEmpty("whitespace is not empty");
        emptyCheckLog.ThrowIfFailed();

        var nullFailureLog = new BaseLog(output: TextWriter.Null);
        Assertions.Verify((string?)null, nullFailureLog).IsNotNullOrEmpty("null is not non-empty");
        Assert.AreEqual(1, nullFailureLog.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void StringAssertionsCoverPrefixesSuffixesRegexAndWhitespace()
    {
        var log = new BaseLog(output: TextWriter.Null);
        var assertion = Assertions.Verify("Order-123.json", log);
        assertion.StartsWith("order-", "prefix ignoring case", ignoreCase: true);
        assertion.EndsWith(".json", "suffix");
        assertion.Matches(@"^Order-\d+\.json$", "pattern");
        assertion.IsNotNullOrWhiteSpace("has content");
        assertion.DoesNotContain("secret", "does not expose secret");

        Assertions.Verify(" \t", log).IsNullOrWhiteSpace("whitespace only");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void EqualityAcceptsMatchingNullValues()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify((string?)null, log).Equals(null, "both null");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void StringEqualityPassesForIdenticalNonNullValues()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify("1", log).Equals("1", "identical strings");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void StringEqualityFailsForDifferentValues()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify("2", log).Equals("1", "different strings");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void DoesNotEqualPassesForDifferentStrings()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify("left", log).DoesNotEqual("right", "different values");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void DoesNotEqualFailsForOrdinalCaseInsensitiveMatch()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify("Hello", log).DoesNotEqual("hello", "same ignoring case", ignoreCase: true);

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void ContainsCanIgnoreCase()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify("SoftVerify", log).Contains("verify", "case-insensitive substring", ignoreCase: true);

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void StartsWithFailsWhenPrefixIsNotAtBeginning()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify("prefix-value", log).StartsWith("value", "wrong prefix");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void EndsWithFailsWhenSuffixDiffers()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify("file.json", log).EndsWith(".xml", "wrong extension");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void EmptyPrefixAndSuffixMatchNonNullString()
    {
        var log = new BaseLog(output: TextWriter.Null);
        var assertion = Assertions.Verify("content", log);

        assertion.StartsWith(string.Empty, "empty prefix");
        assertion.EndsWith(string.Empty, "empty suffix");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void NullExpectedSubstringThrowsArgumentNullException()
    {
        var assertion = Assertions.Verify("content", new BaseLog(output: TextWriter.Null));

        Assert.ThrowsExactly<ArgumentNullException>(() => assertion.Contains(null!, "null expected"));
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void StringExtensionsHandleNullEmptyAndComparisonModes()
    {
        string? nullValue = null;

        Assert.IsTrue(nullValue!.IsNullOrEmpty());
        Assert.IsTrue(string.Empty.IsNullOrEmpty());
        Assert.IsFalse("content".IsNullOrEmpty());
        Assert.IsTrue("SoftVerify".HasValue("verify"));
        Assert.IsFalse("SoftVerify".HasValue("verify", StringComparison.Ordinal));
        Assert.IsFalse(string.Empty.HasValue(string.Empty));
    }
}