namespace SoftVerify.MSTest.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Objects)]
public sealed class AssertionsObjectsTests : BaseTest
{
    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void ObjectEqualityIsStructuralAndCaseSensitiveForValues()
    {
        var equivalentLog = new BaseLog(output: TextWriter.Null);
        var actual = new Dictionary<string, object?> { ["name"] = "Value", ["count"] = 2 };
        var expected = new Dictionary<string, object?> { ["count"] = 2, ["name"] = "Value" };
        Assertions.Verify((object)actual, equivalentLog).Equals(expected, "same properties in different order");
        equivalentLog.ThrowIfFailed();

        var differentLog = new BaseLog(output: TextWriter.Null);
        Assertions.Verify(actual, differentLog).Equals(
            new Dictionary<string, object?> { ["name"] = "value", ["count"] = 2 },
            "different string casing");

        Assert.AreEqual(1, differentLog.FailCount);

        var nullLog = new BaseLog(output: TextWriter.Null);
        Assertions.Verify((object?)null, nullLog).Equals(null, "null object values");
        nullLog.ThrowIfFailed();
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void DtoObjectsAreComparedByTheirProperties()
    {
        var log = new BaseLog(output: TextWriter.Null);
        var actual = new { Database = "Database1", Server = "Server1" };

        Assertions.Verify((object)actual, log).Equals(
            new { Database = "Database1", Server = "Server1" },
            "matching DTO properties");
        Assertions.Verify((object)actual, log).Equals(
            new { Database = "Database2", Server = "Server2" },
            "different DTO properties");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void StructuralFailureShowsPropertyDifferenceBeforeMessage()
    {
        var output = new StringWriter(new StringBuilder());
        using var scope = TestLogs.BeginScope(output);
        var actual = new Dictionary<string, object?> { ["name"] = "actual" };
        var expected = new Dictionary<string, object?> { ["name"] = "expected" };

        Assertions.Verify((object)actual).Equals(expected, "The configured name should match.");

        var text = output.ToString();
        Assert.IsTrue(text.Contains("$.name: expected", StringComparison.Ordinal));
        Assert.IsTrue(text.Contains("actual", StringComparison.Ordinal));
        Assert.IsTrue(text.TrimEnd().EndsWith("Message: The configured name should match.", StringComparison.Ordinal));
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void ObjectAssertionsCoverTypeNullAndReferenceIdentity()
    {
        var instance = new List<int> { 1 };
        var log = new BaseLog(output: TextWriter.Null);
        var assertions = Assertions.Verify((object)instance, log);
        assertions.IsNotNull("not null");
        assertions.IsInstanceOf<IReadOnlyList<int>>("implements read-only list");
        assertions.AreSame(instance, "same reference");
        assertions.AreNotSame(new List<int> { 1 }, "distinct reference");

        Assertions.Verify((object?)null, log).IsNotInstanceOf<string>("null is not an instance");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void IsNullPassesForNullReference()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify((object?)null, log).IsNull("null reference");

        Assert.AreEqual(0, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void IsNullFailsForNonNullValue()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify((object)42, log).IsNull("non-null value");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void IsNotNullFailsForNullReference()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify((object?)null, log).IsNotNull("null is not non-null");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void IsInstanceOfFailsForUnrelatedType()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify((object)42, log).IsInstanceOf<string>("integer is not a string");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void IsNotInstanceOfFailsForAssignableType()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify((object)new List<int>(), log).IsNotInstanceOf<IReadOnlyCollection<int>>("list is assignable to interface");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void AreSameFailsForEqualButDistinctReferences()
    {
        var actual = new List<int> { 1, 2 };
        var expected = new List<int> { 1, 2 };
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify((object)actual, log).AreSame(expected, "different references");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void AreNotSameFailsForSameReference()
    {
        var instance = new object();
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify(instance, log).AreNotSame(instance, "same reference");

        Assert.AreEqual(1, log.FailCount);
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void StructuralObjectEqualityDistinguishesNullAndEmptyObjects()
    {
        var log = new BaseLog(output: TextWriter.Null);

        Assertions.Verify((object?)null, log).Equals(new Dictionary<string, object?>(), "null differs from empty object");

        Assert.AreEqual(1, log.FailCount);
    }
}