using System.Reflection;
using Softly.TestCatalog;

namespace Softly.Tests.TestMethods;

[TestClass]
[TestCategory(TestTrait.Unit)]
public sealed class SharedCatalogTests
{
    public static IEnumerable<int> Indexes => SharedCases.Indexes;

    public static string DisplayName(MethodInfo method, object[] data)
    {
        ArgumentNullException.ThrowIfNull(method);
        return SharedCases.NameOf((int)data[0]);
    }

    [TestMethod]
    [DynamicData(nameof(Indexes), DynamicDataDisplayName = nameof(DisplayName))]
    public void CatalogScenarioMatchesExpectedOutcome(int index)
    {
        var expectPass = SharedCases.All[index].ExpectPass;

        var log = SharedCases.Run(index);

        Assert.AreEqual(!expectPass, log.AssertionFailCount > 0);
        Assert.IsTrue(log.PassCount > 0 || !expectPass);
    }
}
