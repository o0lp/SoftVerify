namespace Softly.Tests.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Lists)]
public sealed class AssertionsListsTests
{
    public TestContext TestContext { get; set; } = null!;

    [TestInitialize]
    public void InitializeSoftly() => SoftlyMSTestLifecycle.Initialize(TestContext);

    [TestCleanup]
    public void CleanupSoftly() => SoftlyMSTestLifecycle.Cleanup();

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void EmptyNestedCollectionsAreEqual()
    {
        new List<List<string>>().AreNestedCollectionsEqual([], "both empty");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void NestedCollectionDimensionMismatchFails()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        new List<List<string>> { new() { "same" } }
            .AreNestedCollectionsEqual(new List<List<string>> { new() { "same", "extra" } }, "different cell count");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("different cell count fails", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void NestedCollectionValueMismatchFailsWhenDimensionsMatch()
    {
        var actual = new List<List<string>>
        {
            new() { "a", "b" },
            new() { "c", "d" }
        };
        var expected = new List<List<string>>
        {
            new() { "a", "b" },
            new() { "x", "y" }
        };

        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        actual.AreNestedCollectionsEqual(expected, "different nested values");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("different nested values fail", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void ListEqualityPreservesWhitespaceAndDuplicateCounts()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        new List<string> { " value " }.SequenceEquals(new List<string> { "value" }, "preserve list whitespace");
        new List<string> { "same", "same" }.SequenceEquals(new List<string> { "same" }, "preserve duplicate count");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("whitespace and duplicates are significant", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void StringListEqualityAcceptsSameItemsInSameOrder()
    {
        new List<string> { "one", "two" }.SequenceEquals(new List<string> { "one", "two" }, "same order");
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void StringListEqualityCanIgnoreOrder()
    {
        new List<string> { "one", "two" }.HasSameItemsAs(new List<string> { "two", "one" }, "ignore order");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void StringListEqualityIsCaseSensitive()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        new List<string> { "Value" }.SequenceEquals(new List<string> { "value" }, "different casing");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("list comparison is case-sensitive", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void StringListEqualityDetectsLengthMismatch()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        new List<string> { "one" }.SequenceEquals(new List<string> { "one", "two" }, "extra expected item");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("different list lengths fail", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void SortingForComparisonDoesNotMutateInputLists()
    {
        var actual = new List<string> { "z", "a" };
        var expected = new List<string> { "a", "z" };
        actual.HasSameItemsAs(expected, "sorted comparison");

        actual[0].IsEqualTo("z", "actual list is unchanged");
        expected[0].IsEqualTo("a", "expected list is unchanged");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void SortedComparisonStillDetectsDifferentDuplicateCounts()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        new List<string> { "x", "x", "y" }.HasSameItemsAs(new List<string> { "x", "y", "y" }, "different duplicate counts");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("duplicate counts differ", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void EmptyListDiffersFromSingleEmptyString()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        new List<string>().SequenceEquals(new List<string> { string.Empty }, "empty dimensions differ");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("empty list differs from one empty item", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void ListFailureShowsExpectedActualValuesAndMessage()
    {
        var output = new StringWriter(new StringBuilder());
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext, output));

        new List<string> { "same", "actual" }
            .SequenceEquals(new List<string> { "same", "expected" }, "The second item should match.");

        var text = output.ToString();
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("list mismatch is reported", new AssertionOptions { FailHard = true });
        text.Contains("Expected: [\"same\", \"expected\"]", StringComparison.Ordinal).IsTrue("expected sequence is included", new AssertionOptions { FailHard = true });
        text.Contains("Actual: [\"same\", \"actual\"]", StringComparison.Ordinal).IsTrue("actual sequence is included", new AssertionOptions { FailHard = true });
        text.TrimEnd().EndsWith("Message: The second item should match.", StringComparison.Ordinal).IsTrue("assertion message is included", new AssertionOptions { FailHard = true });
    }
}
