using Softly.TestCatalog;

namespace Softly.NUnit.Tests;

public sealed class SharedCatalogTests
{
    public static IEnumerable<TestCaseData> Cases() =>
        SharedCases.Indexes.Select(i => new TestCaseData(i).SetName(SharedCases.NameOf(i)));

    [TestCaseSource(nameof(Cases))]
    public void CatalogScenarioMatchesExpectedOutcome(int index)
    {
        var expectPass = SharedCases.All[index].ExpectPass;

        var log = SharedCases.Run(index);

        Assert.Multiple(() =>
        {
            Assert.That(log.AssertionFailCount > 0, Is.EqualTo(!expectPass));
            Assert.That(log.PassCount > 0 || !expectPass, Is.True);
            Assert.That(log.ToReport(), expectPass ? Is.Not.Contain("FAIL") : Is.Not.Empty);
        });
    }
}
