namespace Softly.Tests.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit, TestTrait.Verify)]
public sealed class AssertionExtensionsTests
{
    public TestContext TestContext { get; set; } = null!;

    [TestInitialize]
    public void InitializeSoftly() => SoftlyMSTestLifecycle.Initialize(TestContext);

    [TestCleanup]
    public void CleanupSoftly() => SoftlyMSTestLifecycle.Cleanup();

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void BooleanAndStringExtensionsWritePassingAndFailingAssertionLogs()
    {
        var output = new StringWriter(new StringBuilder());
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext, output));

        true.IsTrue("enabled");
        false.IsFalse("disabled");
        "ready".IsEqualTo("ready", "same text");
        "ready".IsNotEqualTo("pending", "different text");
        "ready now".ContainsText("now", "contains text");
        "ready now".DoesNotContainText("later", "does not contain text");
        "ready".StartsWithText("re", "starts with text");
        "ready".EndsWithText("dy", "ends with text");
        "ready".Matches("^ready$", "matches pattern");
        "READY".IsEqualTo("ready", ignoreCase: true, message: "case-insensitive text");
        "READY".IsNotEqualTo("pending", ignoreCase: true, message: "case-insensitive inequality");
        "READY".ContainsText("ead", ignoreCase: true, message: "case-insensitive containment");
        "READY".DoesNotContainText("pending", ignoreCase: true, message: "case-insensitive exclusion");
        "READY".StartsWithText("rea", ignoreCase: true, message: "case-insensitive prefix");
        "READY".EndsWithText("ady", ignoreCase: true, message: "case-insensitive suffix");
        ((string?)null).IsNullOrEmpty("null is empty");
        "text".IsNotNullOrEmpty("text is not empty");
        " \t".IsNullOrWhiteSpace("whitespace text");
        "text".IsNotNullOrWhiteSpace("non-whitespace text");
        var chained = "ready"
            .StartsWithText("re", "starts with text")
            .EndsWithText("dy", "ends with text");
        "ready".IsEqualTo("pending", "different text");

        var assertionOutput = output.ToString();
        var assertionFailureCount = scope.Log.AssertionFailCount;
        var passCount = scope.Log.PassCount;
        var outputPassCount = assertionOutput.Split("[PASS]", StringSplitOptions.None).Length - 1;

        chained.IsEqualTo("ready", "string extension chaining", new AssertionOptions { FailHard = true });
        assertionFailureCount.IsEqualTo(1, "one assertion failure", new AssertionOptions { FailHard = true });
        passCount.IsEqualTo(21, "passing assertion count", new AssertionOptions { FailHard = true });
        outputPassCount.IsEqualTo(21, "passing assertion output count", new AssertionOptions { FailHard = true });
        assertionOutput.Contains($"[PASS]{Environment.NewLine}Assertion #1: IsTrue", StringComparison.Ordinal).IsTrue("first numbered pass output", new AssertionOptions { FailHard = true });
        assertionOutput.Contains("[FAIL]", StringComparison.Ordinal).IsTrue("failure output is present", new AssertionOptions { FailHard = true });
        assertionOutput.Contains("Assertion #22:", StringComparison.Ordinal).IsTrue("failure assertion number is preserved", new AssertionOptions { FailHard = true });
        assertionOutput.Contains("Message: different text", StringComparison.Ordinal).IsTrue("failure message is present", new AssertionOptions { FailHard = true });
        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("soft failure is observable", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Negative)]
    public void StringAndNumericExtensionsRecordFailuresInAmbientSummary()
    {
        using var scope = TestLogs.BeginScope(new TestContextLogWriter(TestContext));

        "actual".IsEqualTo("expected", "different text");
        3.IsGreaterThan(5, "lower than expected");
        7L.IsCloseTo(10L, 1L, "outside tolerance");

        ((Action)scope.Log.ThrowIfFailed).ThrowsExactly<SoftlyException>("three soft failures are observable", new AssertionOptions { FailHard = true });
        var summary = Assertions.TakeSummary();

        summary.Failed.IsEqualTo(3, "failed assertion count", new AssertionOptions { FailHard = true });
        summary.Passed.IsEqualTo(1, "expected-exception assertion count", new AssertionOptions { FailHard = true });
        summary.Total.IsEqualTo(4, "total assertion count", new AssertionOptions { FailHard = true });
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void NumericExtensionsDelegateAllComparisonOperations()
    {
        5.IsEqualTo(5, "integer equality");
        5.IsNotEqualTo(4, "integer inequality");
        5m.IsGreaterThan(4m, "greater than");
        5m.IsGreaterThanOrEqualTo(5m, "greater than or equal");
        5m.IsLessThan(6m, "less than");
        5m.IsLessThanOrEqualTo(5m, "less than or equal");
        5m.IsInRange(4m, 6m, "in range");
        5m.IsCloseTo(5.1m, 0.1m, "within tolerance");
        var chained = 5m.IsGreaterThan(4m, "greater than in chain").IsLessThan(6m, "less than in chain");

        chained.IsEqualTo(5m, "numeric extension chaining");
    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void SequenceExtensionsCoverEqualityMembershipAndPredicates()
    {
        var sequence = new[] { 1, 2, 2 };

        sequence.SequenceEquals([1, 2, 2], "ordered equality");
        sequence.HasSameItemsAs([2, 1, 2], "unordered equality");
        new[] { "Alpha", "Beta" }.SequenceEquals(new[] { "alpha", "beta" }, StringComparer.OrdinalIgnoreCase, "ordered custom comparison");
        new[] { "Alpha", "Beta" }.HasSameItemsAs(new[] { "BETA", "alpha" }, StringComparer.OrdinalIgnoreCase, "unordered custom comparison");
        sequence.ContainsValue(2, "contains value");
        new[] { "Alpha" }.ContainsValue("alpha", StringComparer.OrdinalIgnoreCase, "contains with comparer");
        sequence.DoesNotContainValue(3, "does not contain value");
        new[] { "Alpha" }.DoesNotContainValue("beta", StringComparer.OrdinalIgnoreCase, "does not contain with comparer");
        new List<List<string>> { new() { "one" } }.AreNestedCollectionsEqual(new List<List<string>> { new() { "one" } }, "nested collections");
        sequence.HasCount(3, "expected count");
        sequence.IsNotEmpty("not empty");
        sequence.AllSatisfy(value => value > 0, "all positive");
        sequence.AnySatisfy(value => value == 1, "has one");
        Array.Empty<int>().IsEmpty("empty sequence");
        ((IEnumerable<int>?)null).IsNull("null sequence");

    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void ObjectAndNullableExtensionsDelegateToObjectAssertions()
    {
        object actual = new Dictionary<string, int> { ["count"] = 2 };
        object expected = new Dictionary<string, int> { ["count"] = 2 };
        int? present = 42;
        int? missing = null;

        actual.IsEquivalentTo(expected, "structural equality");
        actual.IsEquivalentTo(expected, NullValueHandling.Include, Formatting.None, "structural equality with options");
        actual.IsNotNull("object exists");
        actual.IsInstanceOf<IDictionary<string, int>>("object has dictionary type");
        actual.IsNotInstanceOf<string>("object is not a string");
        actual.IsSameAs(actual, "same reference");
        actual.IsNotSameAs(expected, "different reference");
        present.HasAValue("nullable has a value");
        missing.IsNull("nullable is null");

    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public void DateEnumAndStatusExtensionsDelegateToSpecializedAssertions()
    {
        var now = DateTime.UtcNow;
        var instant = DateTimeOffset.UtcNow;

        now.IsEqualTo(now, "same date");
        now.AddMinutes(-1).IsBefore(now, "earlier date");
        now.AddMinutes(1).IsAfter(now, "later date");
        now.IsWithin(now.AddMilliseconds(5), TimeSpan.FromMilliseconds(10), "date tolerance");
        instant.IsEqualTo(instant.ToOffset(TimeSpan.FromHours(2)), "same instant");
        instant.IsWithin(instant.AddMilliseconds(5), TimeSpan.FromMilliseconds(10), "instant tolerance");
        DayOfWeek.Monday.IsEnumValue(DayOfWeek.Monday, "same enum");
        DayOfWeek.Monday.IsDefinedValue("named enum");
        ((DayOfWeek)99).IsNotDefinedValue("unnamed enum");
        HttpStatusCode.OK.IsEqualTo(HttpStatusCode.OK, "same status");
        HttpStatusCode.Created.IsSuccessStatus("successful status");
        HttpStatusCode.Redirect.IsRedirectionStatus("redirect status");
        HttpStatusCode.BadRequest.IsClientErrorStatus("client status");
        HttpStatusCode.InternalServerError.IsServerErrorStatus("server status");
        HttpStatusCode.Accepted.IsStatusInRange(HttpStatusCode.OK, HttpStatusCode.Accepted, "status range");

    }

    [TestMethod]
    [TestCategory(TestTrait.Positive)]
    public async Task ExceptionExtensionsCaptureExpectedSyncAndAsyncExceptions()
    {
        var syncException = ((Action)(() => throw new InvalidOperationException("sync")))
            .Throws<InvalidOperationException>("sync exception");
        var exactException = ((Action)(() => throw new InvalidOperationException("exact")))
            .ThrowsExactly<InvalidOperationException>("exact sync exception");
        var asyncException = await ((Func<Task>)(() => Task.FromException(new InvalidOperationException("async"))))
            .ThrowsAsync<InvalidOperationException>("async exception");
        var exactAsyncException = await ((Func<Task>)(() => Task.FromException(new InvalidOperationException("exact async"))))
            .ThrowsExactlyAsync<InvalidOperationException>("exact async exception");

        syncException?.Message.IsEqualTo("sync", "sync exception message");
        exactException?.Message.IsEqualTo("exact", "exact exception message");
        asyncException?.Message.IsEqualTo("async", "async exception message");
        exactAsyncException?.Message.IsEqualTo("exact async", "exact async exception message");
    }
}
