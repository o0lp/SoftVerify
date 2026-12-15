using Softly.TestCatalog;

namespace Softly.XUnit.Tests;

public sealed class SharedCatalogTests
{
    public static IEnumerable<object[]> Cases() =>
        SharedCases.Indexes.Select(i => new object[] { i, SharedCases.NameOf(i) });

    [Theory]
    [MemberData(nameof(Cases))]
    public void CatalogScenarioMatchesExpectedOutcome(int index, string name)
    {
        var expectPass = SharedCases.All[index].ExpectPass;

        var log = SharedCases.Run(index);

        Assert.True(name.Length > 0);
        Assert.Equal(!expectPass, log.AssertionFailCount > 0);
        Assert.True(log.PassCount > 0 || !expectPass);
        Assert.NotEmpty(log.ToReport());
    }
}
