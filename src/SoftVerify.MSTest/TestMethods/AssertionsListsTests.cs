namespace SoftVerify.MSTest.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Lists)]
public sealed class AssertionsListsTests : BaseTest
{
    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void EmptyNestedCollectionsAreEqual()
    {
        var log = new BaseLog(output: TextWriter.Null);
        Assertions.Verify(new List<List<string>>(), log).Equals([], "both empty");

        log.ThrowIfFailed();
        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void NestedCollectionDimensionMismatchFails()
    {
        var log = new BaseLog(output: TextWriter.Null);
        Assertions.Verify(new List<List<string>> { new() { "same" } }, log)
            .Equals(new List<List<string>> { new() { "same", "extra" } }, "different cell count");

        Assert.AreEqual(1, log.FailCount);
        Assert.ThrowsExactly<SoftAssertionException>(log.ThrowIfFailed);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void NestedCollectionValueMismatchFailsWhenDimensionsMatch()
    {
        var log = new BaseLog(output: TextWriter.Null);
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

        Assertions.Verify(actual, log).Equals(expected, "different nested values");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void ListEqualityPreservesWhitespaceAndDuplicateCounts()
    {
        var log = new BaseLog(output: TextWriter.Null);
        Assertions.Verify(new List<string> { " value " }, log)
            .Equals(new List<string> { "value" }, "preserve list whitespace");
        Assertions.Verify(new List<string> { "same", "same" }, log)
            .Equals(new List<string> { "same" }, "preserve duplicate count");

        Assert.AreEqual(2, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void StringListEqualityAcceptsSameItemsInSameOrder()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(new List<string> { "one", "two" }, log).Equals(new List<string> { "one", "two" }, "same order");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void StringListEqualityCanIgnoreOrder()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(new List<string> { "one", "two" }, log).Equals(new List<string> { "two", "one" }, "ignore order", sortLists: true);

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void StringListEqualityIsCaseSensitive()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(new List<string> { "Value" }, log).Equals(new List<string> { "value" }, "different casing");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void StringListEqualityDetectsLengthMismatch()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(new List<string> { "one" }, log).Equals(new List<string> { "one", "two" }, "extra expected item");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void SortingForComparisonDoesNotMutateInputLists()
    {
        var actual = new List<string> { "z", "a" };
        var expected = new List<string> { "a", "z" };
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(actual, log).Equals(expected, "sorted comparison", sortLists: true);

        Assert.AreEqual("z", actual[0]);
        Assert.AreEqual("a", expected[0]);
        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void SortedComparisonStillDetectsDifferentDuplicateCounts()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(new List<string> { "x", "x", "y" }, log)
            .Equals(new List<string> { "x", "y", "y" }, "different duplicate counts", sortLists: true);

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void EmptyListDiffersFromSingleEmptyString()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(new List<string>(), log).Equals(new List<string> { string.Empty }, "empty dimensions differ");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void ListFailureShowsIndexedDifferencesBeforeMessage()
    {
        var output = new StringWriter(new StringBuilder());
        using var scope = TestLogs.BeginScope(output);

        Assertions.Verify(new List<string> { "same", "actual" })
            .Equals(new List<string> { "same", "expected" }, "The second item should match.");

        var text = output.ToString();
        Assert.IsTrue(text.Contains("[1]: expected 'expected', actual 'actual'", StringComparison.Ordinal));
        Assert.IsTrue(text.TrimEnd().EndsWith("Message: The second item should match.", StringComparison.Ordinal));
    }
}