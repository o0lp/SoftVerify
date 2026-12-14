namespace SoftVerify.MSTest;

[TestClass]
[TestCategory("Assertions.Objects")]
public sealed class AssertionsObjectsTests
{
    [TestMethod]
    public void ObjectEqualityIsStructuralAndCaseSensitiveForValues()
    {
        var equivalentLog = new BaseLog(output: TextWriter.Null);
        var actual = new Dictionary<string, object?> { ["name"] = "Value", ["count"] = 2 };
        var expected = new Dictionary<string, object?> { ["count"] = 2, ["name"] = "Value" };
        Verify(actual, equivalentLog).Equals(expected, "same properties in different order");
        equivalentLog.ThrowIfFailed();

        var differentLog = new BaseLog(output: TextWriter.Null);
        Verify(actual, differentLog).Equals(
            new Dictionary<string, object?> { ["name"] = "value", ["count"] = 2 },
            "different string casing");

        Assert.AreEqual(1, differentLog.FailCount);

        var nullLog = new BaseLog(output: TextWriter.Null);
        Verify((object?)null, nullLog).Equals(null, "null object values");
        nullLog.ThrowIfFailed();
    }

    [TestMethod]
    public void ObjectAssertionsCoverTypeNullAndReferenceIdentity()
    {
        var instance = new List<int> { 1 };
        var log = new BaseLog(output: TextWriter.Null);
        var assertions = Verify((object)instance, log);
        assertions.IsNotNull("not null");
        assertions.IsInstanceOf<IReadOnlyList<int>>("implements read-only list");
        assertions.AreSame(instance, "same reference");
        assertions.AreNotSame(new List<int> { 1 }, "distinct reference");

        Verify((object?)null, log).IsNotInstanceOf<string>("null is not an instance");

        Assert.AreEqual(0, log.FailCount);
    }
}