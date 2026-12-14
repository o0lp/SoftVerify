namespace Softly.MSTest.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Enumerable)]
public sealed class AssertionsEnumerableTests
{
    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void GenericCollectionAssertionsHandleNullOrderingDuplicatesAndPredicates()
    {
        var log = new BaseLog(output: TextWriter.Null);
        var sequence = Assertions.Verify([1, 2, 2], log);
        sequence.HasCount(3, "count");
        sequence.Contains(2, "contains value");
        sequence.DoesNotContain(3, "missing value");
        sequence.Equals([2, 1, 2], "same multiset", ignoreOrder: true);
        sequence.AllSatisfy(value => value > 0, "all positive");
        sequence.AnySatisfy(value => value == 1, "contains one");
        sequence.IsNotEmpty("non-empty");
        Assertions.Verify(Array.Empty<int>(), log).AllSatisfy(value => value > 0, "all elements of an empty sequence satisfy the predicate");

        var nullLog = new BaseLog(output: TextWriter.Null);
        Assertions.Verify<int>(null, nullLog).IsEmpty("null is not treated as empty");

        Assert.AreEqual(0, log.FailCount);
        Assert.AreEqual(1, nullLog.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void NullSequenceCanBeAssertedNull()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify<int>(null, log).IsNull("null sequence");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void EmptySequencePassesIsEmpty()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(Array.Empty<string>(), log).IsEmpty("empty sequence");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void NullSequenceDoesNotPassIsEmpty()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify<string>(null, log).IsEmpty("null is not an empty sequence");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void EmptySequenceFailsIsNotEmpty()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(Array.Empty<int>(), log).IsNotEmpty("empty sequence");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void SequenceCountMatchesExpectedCount()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(new[] { "a", "b" }, log).HasCount(2, "count matches");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void SequenceCountMismatchIsRecorded()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify([1, 2], log).HasCount(3, "count mismatch");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void NegativeExpectedCountThrowsArgumentOutOfRangeException()
    {
        var assertion = Assertions.Verify([1], new BaseLog(output: TextWriter.Null));

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => assertion.HasCount(-1, "invalid count"));
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void SequenceEqualityUsesOrderByDefault()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify([1, 2, 3], log).Equals([1, 2, 3], "same order");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void SequenceEqualityRejectsDifferentOrderByDefault()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify([1, 2, 3], log).Equals([3, 2, 1], "different order");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void UnorderedSequenceEqualityRejectsDimensionAndValueMismatches()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify([1, 2], log).Equals([1], "different dimensions", ignoreOrder: true);
        Assertions.Verify([1, 2], log).Equals([1, 3], "different values", ignoreOrder: true);

        Assert.AreEqual(2, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void StringSequenceMembershipCanUseCustomComparer()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(new[] { "Alpha", "Beta" }, log).Contains("alpha", "case-insensitive membership", StringComparer.OrdinalIgnoreCase);

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void AllSatisfyFailsWhenAnyElementViolatesPredicate()
    {
        var output = new StringWriter(new StringBuilder());
        using var scope = TestLogs.BeginScope(output);

        Assertions.Verify([1, 2, -1]).AllSatisfy(value => value > 0, "one non-positive element");

        Assert.AreEqual(1, scope.Log.FailCount);
        var expectedOutput = new StringBuilder()
            .AppendLine("[FAIL]")
            .AppendLine("Assertion #1: AllSatisfy")
            .AppendLine("Expected: every element satisfies the predicate")
            .AppendLine("Actual: [1, 2, -1]")
            .AppendLine("Message: one non-positive element")
            .AppendLine()
            .ToString();
        Assert.AreEqual(expectedOutput, output.ToString());
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void AnySatisfyFailsForEmptySequence()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(Array.Empty<int>(), log).AnySatisfy(value => value == 0, "no matching element");

        Assert.AreEqual(1, log.FailCount);
    }
}