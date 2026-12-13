using SoftVerify.Exceptions;
using SoftVerify.Logging;
using SoftAssertions = SoftVerify.Assertions.Assertions;

namespace SoftVerify.MSTest;

[TestClass]
[TestCategory("Assertions.Lists")]
public sealed class AssertionsListsTests
{
    [TestMethod]
    public void EmptyNestedCollectionsAreEqual()
    {
        var log = new BaseLog(output: TextWriter.Null);
        SoftAssertions.Verify(new List<List<string>>(), log).Equals([], "both empty");

        log.ThrowIfFailed();
        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    public void NestedCollectionDimensionMismatchFails()
    {
        var log = new BaseLog(output: TextWriter.Null);
        SoftAssertions.Verify(new List<List<string>> { new() { "same" } }, log)
            .Equals(new List<List<string>> { new() { "same", "extra" } }, "different cell count");

        Assert.AreEqual(1, log.FailCount);
        Assert.ThrowsExactly<SoftAssertionException>(log.ThrowIfFailed);
    }

    [TestMethod]
    public void ListEqualityPreservesWhitespaceAndDuplicateCounts()
    {
        var log = new BaseLog(output: TextWriter.Null);
        SoftAssertions.Verify(new List<string> { " value " }, log)
            .Equals(new List<string> { "value" }, "preserve list whitespace");
        SoftAssertions.Verify(new List<string> { "same", "same" }, log)
            .Equals(new List<string> { "same" }, "preserve duplicate count");

        Assert.AreEqual(2, log.FailCount);
    }
}