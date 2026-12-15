namespace Softly.Tests.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit)]
public sealed class AdvancedAssertionsTests
{
    private sealed record Person(int Id, string Name, DateTime Created, Person? Parent = null);

    [TestMethod]
    public void IsEquivalentToIgnoresNamedMembersAtAnyDepth()
    {
        var log = new BaseLog();
        var actual = new Person(1, "Ann", new DateTime(2020, 1, 1), new Person(2, "Bo", new DateTime(2000, 1, 1)));
        var expected = new Person(9, "Ann", new DateTime(1999, 1, 1), new Person(8, "Bo", new DateTime(1990, 1, 1)));

        Assertions.Verify(actual, log).IsEquivalentTo(expected, "ignoring volatile", ["id", "CREATED"]);
        Assert.AreEqual(1, log.PassCount);
        Assert.AreEqual(0, log.AssertionFailCount);

        Assertions.Verify(actual, log).IsEquivalentTo(expected, "id not ignored", ["Created"]);
        Assertions.Verify(actual, log).IsEquivalentTo(new Person(1, "Zed", actual.Created, actual.Parent), "no ignores");
        Assertions.Verify((object?)null, log).IsEquivalentTo(null, "nulls", ["x"]);
        Assert.AreEqual(2, log.AssertionFailCount);
        Assert.Contains("$.Id", log.ToReport());
        Assert.Contains("Ignored members: Created", log.ToReport());
    }

    [TestMethod]
    public void ListsShareTheEnumerableAssertions()
    {
        var log = new BaseLog();
        List<string> list = ["a", "b", "c"];
        var assertions = Assertions.Verify(list, log);
        assertions.IsNull();
        assertions.IsNotNull();
        assertions.IsEmpty();
        assertions.IsNotEmpty();
        assertions.HasCount(3);
        assertions.Contains("a");
        assertions.DoesNotContain("z");
        assertions.Equals(["c", "b", "a"], "any order", true);
        assertions.Equals(list, "list equality");
        assertions.AllSatisfy(x => x.Length == 1);
        assertions.AnySatisfy(x => x == "b");
        assertions.NoneSatisfy(x => x == "q");
        assertions.ContainsAll(["a", "c"]);
        assertions.HasNoDuplicates();
        assertions.IsInOrder();
        assertions.IsInDescendingOrder();

        Assert.AreEqual(13, log.PassCount);
        Assert.AreEqual(3, log.AssertionFailCount);
    }

    [TestMethod]
    public void SoftBlockRecordsEverythingThenFailsOnce()
    {
        var log = new BaseLog();
        var ex = Assert.ThrowsExactly<SoftlyException>(() => Assertions.Soft(() =>
        {
            Assertions.Verify(1, log).Equals(2, "first");
            Assertions.Verify(2, log).Equals(2, "second");
            Assertions.Verify(3, log).Equals(4, "third");
            throw new InvalidOperationException("step blew up");
        }, "login step", log));

        Assert.HasCount(3, ex.Failures);
        Assert.AreEqual(1, log.PassCount);

        Assertions.Soft(() => Assertions.Verify(1, log).Equals(1, "ok"), logging: log);
    }

    [TestMethod]
    public async Task SoftAsyncBlockFailsOnlyWhenSomethingFailed()
    {
        var log = new BaseLog();
        await Assertions.SoftAsync(() =>
        {
            Assertions.Verify(1, log).Equals(1, "ok");
            return Task.CompletedTask;
        }, logging: log);

        await Assert.ThrowsExactlyAsync<SoftlyException>(() => Assertions.SoftAsync(async () =>
        {
            await Task.Yield();
            Assertions.Verify(1, log).Equals(2, "bad");
        }, "async step", log));
        await Assert.ThrowsExactlyAsync<SoftlyException>(() => Assertions.SoftAsync(() => throw new InvalidOperationException("boom"), logging: log));
        Assert.ThrowsExactly<ArgumentNullException>(() => Assertions.Soft(null!));
    }

    [TestMethod]
    public void OnFailureHookReceivesFailuresAndCannotBreakTheTest()
    {
        var captured = new List<AssertionFailure>();
        var options = new AssertionOptions { OnFailure = failure => captured.Add(failure) };
        var log = new BaseLog(assertionOptions: options);

        Assertions.Verify(1, log).Equals(1, "passes");
        Assertions.Verify(1, log).Equals(2, "fails");

        Assert.HasCount(1, captured);
        Assert.AreEqual("fails", captured[0].Message);
        Assert.AreSame(log, captured[0].Log);
        Assert.IsNotNull(captured[0].Details);

        var throwing = new BaseLog(assertionOptions: new AssertionOptions { OnFailure = _ => throw new InvalidOperationException("hook broke") });
        Assertions.Verify(1, throwing).Equals(2, "fails");
        Assert.AreEqual(1, throwing.AssertionFailCount);
        Assert.Contains("hook broke", throwing.ToReport());
    }

    [TestMethod]
    public void AssumeEndsTheTestAsInconclusive()
    {
        SoftlyAssume.That(true, "never inconclusive");
        Assert.ThrowsExactly<AssertInconclusiveException>(() => SoftlyAssume.That(false, "feature off"));
    }
}
