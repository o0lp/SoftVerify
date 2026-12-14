namespace Softly.MSTest.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Objects)]
public sealed class AssertionsObjectsTests
{
    public TestContext TestContext { get; set; } = null!;

    [TestInitialize]
    public void InitializeSoftly() => Softly.Initialize(TestContext);

    [TestCleanup]
    public void CleanupSoftly() => Softly.Cleanup();

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void ObjectEqualityIsStructuralAndCaseSensitiveForValues()
    {
        var actual = new Dictionary<string, object?> { ["name"] = "Value", ["count"] = 2 };
        var expected = new Dictionary<string, object?> { ["count"] = 2, ["name"] = "Value" };
        actual.IsEquivalentTo(expected, "same properties in different order");

        using (var scope = TestLogs.BeginScope(TextWriter.Null))
        {
            actual.IsEquivalentTo(new Dictionary<string, object?> { ["name"] = "value", ["count"] = 2 }, "different string casing");
            ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftAssertionException>("object string values are case-sensitive", new AssertionOptions { FailHard = true });
        }

        ((object?)null).IsEquivalentTo(null, "null object values");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void DtoObjectsAreComparedByTheirProperties()
    {
        var actual = new { Database = "Database1", Server = "Server1" };

        actual.IsEquivalentTo(new { Database = "Database1", Server = "Server1" }, "matching DTO properties");
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        actual.IsEquivalentTo(new { Database = "Database2", Server = "Server2" }, "different DTO properties");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftAssertionException>("different DTO properties fail", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void StructuralFailureShowsPropertyDifferenceBeforeMessage()
    {
        var output = new StringWriter(new StringBuilder());
        using var scope = TestLogs.BeginScope(output);
        var actual = new Dictionary<string, object?> { ["name"] = "actual" };
        var expected = new Dictionary<string, object?> { ["name"] = "expected" };

        actual.IsEquivalentTo(expected, "The configured name should match.");

        var text = output.ToString();
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftAssertionException>("structural mismatch is reported", new AssertionOptions { FailHard = true });
        text.ContainsText("$.name: expected", "property detail is included", new AssertionOptions { FailHard = true });
        text.ContainsText("actual", "actual value is included", new AssertionOptions { FailHard = true });
        text.TrimEnd().EndsWith("Message: The configured name should match.", StringComparison.Ordinal).IsTrue("assertion message follows details", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void ObjectAssertionsCoverTypeNullAndReferenceIdentity()
    {
        var instance = new List<int> { 1 };
        instance.IsNotNull("not null");
        instance.IsInstanceOf<IReadOnlyList<int>>("implements read-only list");
        instance.IsSameAs(instance, "same reference");
        instance.IsNotSameAs(new List<int> { 1 }, "distinct reference");

        ((object?)null).IsNotInstanceOf<string>("null is not an instance");
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void IsNullPassesForNullReference()
    {
        ((object?)null).IsNull("null reference");
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void IsNullFailsForNonNullValue()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        ((object)42).IsNull("non-null value");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftAssertionException>("non-null value is not null", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void IsNotNullFailsForNullReference()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        ((object?)null).IsNotNull("null is not non-null");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftAssertionException>("null fails IsNotNull", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void IsInstanceOfFailsForUnrelatedType()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        ((object)42).IsInstanceOf<string>("integer is not a string");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftAssertionException>("integer is not a string", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void IsNotInstanceOfFailsForAssignableType()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        new List<int>().IsNotInstanceOf<IReadOnlyCollection<int>>("list is assignable to interface");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftAssertionException>("assignable value fails IsNotInstanceOf", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void AreSameFailsForEqualButDistinctReferences()
    {
        var actual = new List<int> { 1, 2 };
        var expected = new List<int> { 1, 2 };
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        actual.IsSameAs(expected, "different references");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftAssertionException>("distinct references fail IsSameAs", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void AreNotSameFailsForSameReference()
    {
        var instance = new object();
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        instance.IsNotSameAs(instance, "same reference");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftAssertionException>("same reference fails IsNotSameAs", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void StructuralObjectEqualityDistinguishesNullAndEmptyObjects()
    {
        using var scope = TestLogs.BeginScope(TextWriter.Null);
        ((object?)null).IsEquivalentTo(new Dictionary<string, object?>(), "null differs from empty object");
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftAssertionException>("null differs from an empty object", new AssertionOptions { FailHard = true });
    }
}