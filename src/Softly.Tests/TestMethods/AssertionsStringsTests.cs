namespace Softly.Tests.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Strings)]
public sealed class AssertionsStringsTests
{
    public TestContext TestContext { get; set; } = null!;

    [TestInitialize]
    public void InitializeSoftly() => SoftlyMSTestLifecycle.Initialize(TestContext);

    [TestCleanup]
    public void CleanupSoftly() => SoftlyMSTestLifecycle.Cleanup();

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void ContainsChecksOnlyWhetherActualContainsExpected()
    {
        using (TestLogs.BeginScope(new TestContextLogWriter(TestContext)))
        {
            "prefix actual suffix".ContainsText("actual", "substring");
            TestLogs.Log.ThrowIfFailed();
        }

        using var failingScope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        "actual".ContainsText("prefix actual suffix", "reverse substring");

        ((Action)failingScope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("reverse substring fails", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void StringEqualityIsOrdinalAndDoesNotTrimWhitespace()
    {
        using (TestLogs.BeginScope(new TestContextLogWriter(TestContext)))
        {
            "Value".IsEqualTo("value", ignoreCase: true, message: "ignore case");
            TestLogs.Log.ThrowIfFailed();
        }

        using (var whitespaceScope = TestLogs.BeginScope(new TestContextLogWriter(TestContext)))
        {
            " Value ".IsEqualTo("Value", "preserve whitespace");
            ((Action)whitespaceScope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("whitespace is preserved", new AssertionOptions { FailHard = true });
        }

        using (TestLogs.BeginScope(new TestContextLogWriter(TestContext)))
        {
            ((string?)null).IsNullOrEmpty("null is empty");
            string.Empty.IsNullOrEmpty("empty is empty");
            " ".IsNotNullOrEmpty("whitespace is not empty");
            TestLogs.Log.ThrowIfFailed();
        }

        using var nullFailureScope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        ((string?)null).IsNotNullOrEmpty("null is not non-empty");
        ((Action)nullFailureScope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("null is not non-empty", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void StringAssertionsCoverPrefixesSuffixesRegexAndWhitespace()
    {
        "Order-123.json".StartsWithText("order-", ignoreCase: true, message: "prefix ignoring case")
            .EndsWithText(".json", "suffix")
            .Matches(@"^Order-\d+\.json$", "pattern")
            .IsNotNullOrWhiteSpace("has content")
            .DoesNotContainText("secret", "does not expose secret");

        " \t".IsNullOrWhiteSpace("whitespace only");
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void EqualityAcceptsMatchingNullValues()
    {
        ((string?)null).IsEqualTo(null, "both null");
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void StringEqualityPassesForIdenticalNonNullValues()
    {
        "1".IsEqualTo("1", "identical strings");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void StringEqualityFailsForDifferentValues()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        "2".IsEqualTo("1", "different strings");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("different strings fail", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void DoesNotEqualPassesForDifferentStrings()
    {
        "left".IsNotEqualTo("right", "different values");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void DoesNotEqualFailsForOrdinalCaseInsensitiveMatch()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        "Hello".IsNotEqualTo("hello", ignoreCase: true, message: "same ignoring case");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("same ignoring case fails", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void ContainsCanIgnoreCase()
    {
        "Softly".ContainsText("FTL", ignoreCase: true, message: "case-insensitive substring");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void StartsWithFailsWhenPrefixIsNotAtBeginning()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        "prefix-value".StartsWithText("value", "wrong prefix");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("wrong prefix fails", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void EndsWithFailsWhenSuffixDiffers()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        "file.json".EndsWithText(".xml", "wrong extension");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("wrong extension fails", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void EmptyPrefixAndSuffixMatchNonNullString()
    {
        "content".StartsWithText(string.Empty, "empty prefix");
        "content".EndsWithText(string.Empty, "empty suffix");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void NullExpectedSubstringThrowsArgumentNullException()
    {
        ((Action)(() => "content".ContainsText(null!, "null expected")))
            .ThrowsExactly<ArgumentNullException>("null expected substring", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Exploratory)]
    public void StringExtensionsHandleNullEmptyAndComparisonModes()
    {
        string? nullValue = null;

        nullValue!.IsNullOrEmpty().IsTrue("null is empty");
        string.Empty.IsNullOrEmpty().IsTrue("empty is empty");
        "content".IsNullOrEmpty().IsFalse("content is not empty");
        "Softly".HasValue("FTL").IsTrue("contains ignoring case");
        "Softly".HasValue("FTL", StringComparison.Ordinal).IsFalse("ordinal comparison is case-sensitive");
        string.Empty.HasValue(string.Empty).IsFalse("empty does not have a value");
    }
}
