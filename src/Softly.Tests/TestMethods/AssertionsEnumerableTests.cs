namespace Softly.Tests.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Enumerable)]
public sealed class AssertionsEnumerableTests
{
    public TestContext TestContext { get; set; } = null!;

    [TestInitialize]
    public void InitializeSoftly() => SoftlyMSTestLifecycle.Initialize(TestContext);

    [TestCleanup]
    public void CleanupSoftly() => SoftlyMSTestLifecycle.Cleanup();

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void GenericCollectionAssertionsHandleNullOrderingDuplicatesAndPredicates()
    {
        var sequence = new[] { 1, 2, 2 };
        sequence.HasCount(3, "count");
        sequence.ContainsValue(2, "contains value");
        sequence.DoesNotContainValue(3, "missing value");
        sequence.HasSameItemsAs([2, 1, 2], "same multiset");
        sequence.AllSatisfy(value => value > 0, "all positive");
        sequence.AnySatisfy(value => value == 1, "contains one");
        sequence.IsNotEmpty("non-empty");
        Array.Empty<int>().AllSatisfy(value => value > 0, "all elements of an empty sequence satisfy the predicate");

        using var failures = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        ((IEnumerable<int>?)null).IsEmpty("null is not treated as empty");
        ((Action)failures.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("null sequence fails IsEmpty", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void NullSequenceCanBeAssertedNull()
    {
        ((IEnumerable<int>?)null).IsNull("null sequence");
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void EmptySequencePassesIsEmpty()
    {
        Array.Empty<string>().IsEmpty("empty sequence");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void NullSequenceDoesNotPassIsEmpty()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        ((IEnumerable<string>?)null).IsEmpty("null is not an empty sequence");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("null fails IsEmpty", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void EmptySequenceFailsIsNotEmpty()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        Array.Empty<int>().IsNotEmpty("empty sequence");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("empty fails IsNotEmpty", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void SequenceCountMatchesExpectedCount()
    {
        new[] { "a", "b" }.HasCount(2, "count matches");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void SequenceCountMismatchIsRecorded()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        new[] { 1, 2 }.HasCount(3, "count mismatch");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("count mismatch is a soft failure", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void NegativeExpectedCountThrowsArgumentOutOfRangeException()
    {
        ((Action)(() => new[] { 1 }.HasCount(-1, "invalid count")))
            .ThrowsExactly<ArgumentOutOfRangeException>("negative expected count", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void SequenceEqualityUsesOrderByDefault()
    {
        new[] { 1, 2, 3 }.SequenceEquals([1, 2, 3], "same order");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void SequenceEqualityRejectsDifferentOrderByDefault()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        new[] { 1, 2, 3 }.SequenceEquals([3, 2, 1], "different order");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("order mismatch is a soft failure", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void UnorderedSequenceEqualityRejectsDimensionAndValueMismatches()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        new[] { 1, 2 }.HasSameItemsAs([1], "different dimensions");
        new[] { 1, 2 }.HasSameItemsAs([1, 3], "different values");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("unordered differences are aggregated", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void StringSequenceMembershipCanUseCustomComparer()
    {
        new[] { "Alpha", "Beta" }.ContainsValue("alpha", StringComparer.OrdinalIgnoreCase, "case-insensitive membership");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void AllSatisfyFailsWhenAnyElementViolatesPredicate()
    {
        var output = new StringWriter(new StringBuilder());
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext, output));

        new[] { 1, 2, -1 }.AllSatisfy(value => value > 0, "one non-positive element");
        var actualOutput = output.ToString();

        var expectedOutput = new StringBuilder()
            .AppendLine("[FAIL]")
            .AppendLine("Assertion #1: AllSatisfy")
            .AppendLine("Expected: every element satisfies the predicate")
            .AppendLine("Actual: [1, 2, -1]")
            .AppendLine("Message: one non-positive element")
            .AppendLine()
            .ToString();
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("AllSatisfy failure is reported", new AssertionOptions { FailHard = true });
        actualOutput.IsEqualTo(expectedOutput, "AllSatisfy output", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void AnySatisfyFailsForEmptySequence()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));
        Array.Empty<int>().AnySatisfy(value => value == 0, "no matching element");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("empty sequence has no matching element", new AssertionOptions { FailHard = true });
    }
}
