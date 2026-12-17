# Test framework adapters

Install `Softly` plus the package for the framework used by the test project.

| Package | Framework | Integration |
|---|---|---|
| `Softly.MSTest` | MSTest | `SoftlyMSTestTest` base class or `SoftlyMSTestLifecycle` hooks |
| `Softly.NUnit` | NUnit | `SoftlyNUnitTest` base class or `SoftlyNUnitLifecycle` hooks |
| `Softly.XUnit` | xUnit v2 | `SoftlyXUnitTest` base class |
| `Softly.XUnit.V3` | xUnit v3 | `SoftlyXUnitTest` base class in `Softly.XUnit.V3` |

Each adapter creates a separate log per test, routes assertion output to the framework's test output, and fails the test once during cleanup if soft assertions failed.

## MSTest

Inherit from `SoftlyMSTestTest`; the adapter uses MSTest initialization and cleanup hooks:

```csharp
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Softly.Extensions;
using Softly.MSTest;

[TestClass]
public sealed class OrderTests : SoftlyMSTestTest
{
    [TestMethod]
    public void ChecksOrder()
    {
        42.IsGreaterThan(0, "order total is positive");
    }
}
```

Override `AssertionLogOptions` to set defaults for each test. If the test class already inherits from a project base class, call `SoftlyMSTestLifecycle.Initialize(TestContext)` and `SoftlyMSTestLifecycle.Cleanup()` from that base's hooks instead. Pass `TestContext` to cleanup when you want the log file attached to the MSTest result.

`SoftlyAssume.That(condition, message)` marks an unmet assumption inconclusive.

## NUnit

Inherit from `SoftlyNUnitTest` to use its setup and teardown:

```csharp
using NUnit.Framework;
using Softly.Extensions;
using Softly.NUnit;

public sealed class OrderTests : SoftlyNUnitTest
{
    [Test]
    public void ChecksOrder()
    {
        42.IsGreaterThan(0, "order total is positive");
    }
}
```

If you use your own base class, call `SoftlyNUnitLifecycle.Initialize()` and `SoftlyNUnitLifecycle.Cleanup()` from its hooks. `SoftlyAssume.That(condition, message)` marks an unmet assumption inconclusive.

## xUnit v2

Pass xUnit's `ITestOutputHelper` to the base class:

```csharp
using Softly.Extensions;
using Softly.XUnit;
using Xunit.Abstractions;
using Xunit;

public sealed class OrderTests(ITestOutputHelper output) : SoftlyXUnitTest(output)
{
    [Fact]
    public void ChecksOrder()
    {
        42.IsGreaterThan(0, "order total is positive");
    }
}
```

The base class checks the log when the test instance is disposed. xUnit v2 does not provide a runtime skip mechanism for an assumption failure, so this adapter does not expose `SoftlyAssume`.

## xUnit v3

Use the v3 package and namespace:

```csharp
using Softly.Extensions;
using Softly.XUnit.V3;
using Xunit;

public sealed class OrderTests(ITestOutputHelper output) : SoftlyXUnitTest(output)
{
    [Fact]
    public void ChecksOrder()
    {
        42.IsGreaterThan(0, "order total is positive");
    }
}
```

For asynchronous cleanup, override `OnDisposeAsync()` rather than implementing `DisposeAsync` or `IAsyncDisposable` yourself. Softly runs the hook before finalizing the assertion log.

## Other frameworks

The core package has no test-framework dependency. In a setup hook, create a scope and retain it for that test; in teardown, call `ThrowIfFailed()` and dispose the scope:

```csharp
using Softly.Logging;

private TestLogScope? _softlyScope;

public void SetUp()
{
    _softlyScope = TestLogs.BeginScope();
}

public void TearDown()
{
    try
    {
        _softlyScope?.Log.ThrowIfFailed();
    }
    finally
    {
        _softlyScope?.Dispose();
    }
}
```

Use the framework's own assertion method to translate `SoftlyException` if its runner requires a framework-specific failure type.
