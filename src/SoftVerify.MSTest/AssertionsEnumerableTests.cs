using SoftVerify.Logging;
using SoftAssertions = SoftVerify.Assertions.Assertions;

namespace SoftVerify.MSTest;

[TestClass]
[TestCategory("Assertions.Enumerable")]
public sealed class AssertionsEnumerableTests
{
    [TestMethod]
    public void GenericCollectionAssertionsHandleNullOrderingDuplicatesAndPredicates()
    {
        var log = new BaseLog(output: TextWriter.Null);
        var sequence = SoftAssertions.Verify(new[] { 1, 2, 2 }, log);
        sequence.HasCount(3, "count");
        sequence.Contains(2, "contains value");
        sequence.DoesNotContain(3, "missing value");
        sequence.Equals(new[] { 2, 1, 2 }, "same multiset", ignoreOrder: true);
        sequence.AllSatisfy(value => value > 0, "all positive");
        sequence.AnySatisfy(value => value == 1, "contains one");
        sequence.IsNotEmpty("non-empty");
        SoftAssertions.Verify(Array.Empty<int>(), log).AllSatisfy(value => value > 0, "all elements of an empty sequence satisfy the predicate");

        var nullLog = new BaseLog(output: TextWriter.Null);
        SoftAssertions.Verify<int>(null, nullLog).IsEmpty("null is not treated as empty");

        Assert.AreEqual(0, log.FailCount);
        Assert.AreEqual(1, nullLog.FailCount);
    }
}