# Softly

![Softly](https://raw.githubusercontent.com/o0lp/Softly/main/icon.png)

[![CI](https://github.com/o0lp/Softly/actions/workflows/ci.yml/badge.svg)](https://github.com/o0lp/Softly/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/Softly.svg)](https://www.nuget.org/packages/Softly)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](https://github.com/o0lp/Softly/blob/main/LICENSE)
[![Sponsor](https://img.shields.io/badge/sponsor-GitHub%20Sponsors-ea4aaa?logo=githubsponsors&logoColor=white)](https://github.com/sponsors/o0lp)
[![Buy Me a Coffee](https://img.shields.io/badge/Buy%20Me%20a%20Coffee-support-FFDD00?logo=buymeacoffee&logoColor=black)](https://buymeacoffee.com/greggismonb)

Soft assertions for .NET test automation. Softly records every assertion failure instead of stopping at the first one, writes one copy-paste-friendly log, and fails the test once at the end with the complete list.

> **Support Softly.** Softly is free and MIT licensed. If it saves your team time, please consider [sponsoring on GitHub](https://github.com/sponsors/o0lp) or [buying me a coffee](https://buymeacoffee.com/greggismonb). Sponsorship funds maintenance, new assertions and faster issue response.

```csharp
using Softly.Extensions;

response.StatusCode.IsOk();
order.Total.IsEqualTo(10, "order total");
order.Items.HasCount(3, "line items");
"ready".StartsWithText("re", "status text");
```

If the first line fails, the other three still run, and the test reports all failures together.

## Packages

| Package | Purpose |
|---|---|
| `Softly` | Framework-independent assertions, logging, redaction and txt report/log-file output. |
| `Softly.MSTest` | MSTest adapter: `SoftlyMSTestTest`, `SoftlyMSTestLifecycle` and `SoftlyAssume`. |
| `Softly.NUnit` | NUnit adapter: `SoftlyNUnitTest`, `SoftlyNUnitLifecycle` and `SoftlyAssume`. |
| `Softly.XUnit` | xUnit v2 adapter: `SoftlyXUnitTest`. |
| `Softly.XUnit.V3` | xUnit v3 adapter: `SoftlyXUnitTest` (namespace `Softly.XUnit.V3`). |

Install `Softly` plus the adapter for your test framework:

```powershell
dotnet add package Softly.MSTest   # or Softly.NUnit / Softly.XUnit / Softly.XUnit.V3
```

Packages target .NET 8, 9, 10 and 11. `Softly` and `Softly.NUnit` also target .NET Standard 2.1, so they work in Unity 2021.2+ (Test Framework with NUnit 3.x) and other Mono/.NET Standard 2.1 hosts. `Softly` has no third-party dependencies on .NET 8+ (JSON uses `System.Text.Json`; the .NET Standard 2.1 build adds the `System.Text.Json` package).

On .NET 7+ the numeric assertions (`IsGreaterThan`, `IsInRange`, `IsCloseTo` and so on) accept any `INumber<T>`, including `BigInteger` and `Half`. On .NET Standard 2.1 they accept the built-in numeric types (`int`, `long`, `double`, `decimal` and so on) but not `BigInteger`. .NET Framework is not supported. `Softly.MSTest`, `Softly.XUnit` and `Softly.XUnit.V3` target .NET 8+ only.

## Documentation

The [Softly documentation guide](docs/index.md) covers the assertion API, framework adapters, logging, and diagnostics in more detail than this quick start.

## Why Softly

| | Softly | Typical hard-fail `Assert` | Assertion-library scopes |
|---|---|---|---|
| Records every failure in one run | Yes, by default | No, stops at the first | Opt-in (`using` scope / `Assert.Multiple`) |
| Copy-paste bug report log | Built in (console + txt files) | No | Limited |
| Reads as a sentence | `order.Total.IsEqualTo(10, "order total")` | `Assert.AreEqual(10, order.Total)` | Yes |
| Secret masking in logs | Built in | No | No |

## Quick start

### MSTest

Inherit from `SoftlyMSTestTest`. It creates an isolated log per test, writes output to the MSTest result and fails cleanup if any soft assertion failed.

```csharp
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Softly;
using Softly.Extensions;
using Softly.MSTest;

[TestClass]
public sealed class ExampleTests : SoftlyMSTestTest
{
    [TestMethod]
    public void ValuesAreChecked()
    {
        "ready"
            .StartsWithText("re", "starts with text")
            .EndsWithText("dy", "ends with text");
        42.IsGreaterThan(0, "sample number is positive");
        new[] { "a", "b" }.ContainsValue("a", "expected item is present");
        Assertions.Verify(42, Logging).IsGreaterThan(0, "explicit logger");
    }
}
```

To keep your own base class, call `SoftlyMSTestLifecycle` from your hooks instead:

```csharp
[TestClass]
public sealed class ExampleTests
{
    public TestContext TestContext { get; set; } = null!;

    [TestInitialize]
    public void InitializeSoftly() => SoftlyMSTestLifecycle.Initialize(TestContext);

    [TestCleanup]
    public void CleanupSoftly() => SoftlyMSTestLifecycle.Cleanup();
}
```

### NUnit

```csharp
public sealed class ExampleTests : SoftlyNUnitTest   // [SetUp]/[TearDown] fail the test once
{
    [Test]
    public void ValuesAreChecked() => "ready".IsEqualTo("ready");
}
```

### Unity (NUnit 3)

Unity's Test Framework ships NUnit 3 on Mono with .NET Standard 2.1. Install `Softly` and `Softly.NUnit` (for example with NuGetForUnity, which also restores `System.Text.Json` and its dependencies), then use the same `[SoftlyTest]` workflow as for NUnit. CI runs the full NUnit suite against the .NET Standard 2.1 build with NUnit 3.14. It has not been run inside the Unity editor itself.

### xUnit (v2)

```csharp
public sealed class ExampleTests : SoftlyXUnitTest    // Dispose fails the test once
{
    public ExampleTests(ITestOutputHelper output) : base(output) { }

    [Fact]
    public void ValuesAreChecked() => "ready".IsEqualTo("ready");
}
```

For xUnit v3, inherit from `Softly.XUnit.V3.SoftlyXUnitTest`. Override `OnDisposeAsync()` for asynchronous cleanup instead of implementing `DisposeAsync` or `IAsyncDisposable` yourself; Softly checks assertions after the hook completes.

### Any other framework

Call `TestLogs.BeginScope(writer)` at setup and `log.ThrowIfFailed()` at teardown. The core package has no test-framework dependency. You can also fail with your own assertion when `Failed` is nonzero:

```csharp
var summary = Assertions.TakeSummary();   // resets the counts; take it once per test
Assert.AreEqual(0, summary.Failed, $"{summary.Failed} soft assertion(s) failed.");
```

## Writing assertions

- Import `Softly.Extensions` for natural extension methods. Value assertions return the original value, so expectations chain against the same actual value.
- The `message` argument is optional. When omitted it defaults to the source text of the value under test (for example `response.StatusCode`).
- Extensions delegate to the `Verify` factories, which remain available when you need an assertion object, an explicit logger or fail-hard behavior.
- Failed assertions are recorded and execution continues by default.

### Assertion catalog

The framework-independent API covers strings, objects, integer and generic numeric values, sequences, `DateTime`/`DateTimeOffset`, enums, exceptions (sync and async) and HTTP status codes. `AllSatisfy` follows standard universal-quantification semantics, so an empty sequence passes.

- **Strings, numbers, objects:** comparisons, inclusive ranges, tolerance (`IsCloseTo`), null, type and reference-identity checks.
- **HTTP status:** `IsOk`, `IsCreated`, `IsNoContent`, `IsBadRequest`, `IsUnauthorized`, `IsForbidden`, `IsNotFound`, plus class and range checks.
- **Sequences:** `HasCount`, `IsEmpty`, `ContainsValue`, `ContainsAll`, `HasNoDuplicates`, `IsInOrder`, `IsInDescendingOrder`, `AllSatisfy`, `NoneSatisfy`, and ordered or unordered equality.
- **Enums:** `DoesNotEqual`, `HasFlag`, `IsOneOf`, `IsDefined`.
- **Dictionaries:** `Assertions.VerifyDictionary(map)` with `ContainsKey`, `DoesNotContainKey`, `ContainsValue`, `HasValue`, `ContainsAll`, `HasCount`, `IsEmpty`, `IsNull`.
- **`Guid`, `TimeSpan`, `Uri`:** `Assertions.Verify(...)` overloads, including `IsCloseTo`/`IsInRange` for durations and `HasScheme`/`HasHost`/`HasPath`/`HasQueryParameter` for URLs.
- **`HttpResponseMessage`:** `HasStatus`, `IsSuccess`, `HasHeader`, `HasHeaderValue`, `HasContentType`, `ContentContainsAsync`.
- **Exceptions:** `Throws`, `ThrowsAsync`, `DoesNotThrow`, `DoesNotThrowAsync`, `ThrowsWithMessage`, `ThrowsWithMessageAsync`. Extension forms return the caught exception on success.
- **Structural comparison:** `Verify(obj).IsEquivalentTo(expected, "message", ignoreMembers: ["Id", "CreatedAt"])` ignores volatile members at any depth.

### Workflow helpers

- **Polling:** `await Assertions.EventuallyAsync(() => api.IsReady(), TimeSpan.FromSeconds(30), "service becomes ready")` retries until true or the timeout, then records one pass or fail with the attempt count.
- **Step blocks:** `Assertions.Soft(() => { ... }, "checkout step")` (and `SoftAsync`) records every failure and unexpected exception inside the block, then fails once at the end so later steps do not run on a bad state.
- **Assumptions:** `SoftlyAssume.That(condition, "reason")` in `Softly.MSTest` and `Softly.NUnit` ends the test as inconclusive instead of failed. xUnit v2 has no runtime skip, so it is not offered there.
- **Failure hooks:** attach screenshots, response bodies or traces after each failed assertion. Exceptions from the hook are logged as warnings.

```csharp
new AssertionOptions
{
    OnFailure = failure =>
    {
        var path = Screenshot();
        failure.Log.AddResultFilePath(path);
    }
};
```

## Log output

Log files are off by default. Enable them with `SOFTLY_ENABLE_OUTPUT_LOGS=true` (or `1`) or `SoftlyLogFiles.Enabled = true`. Each test then writes one human-readable txt report to `TestResults/Softly` under the current directory, named after the test. The report contains a header with the test name and pass/fail summary, timestamped entries with levels, assertion numbers, expected/actual details and a total line.

- Set `SOFTLY_LOG_DIRECTORY` or `SoftlyLogFiles.Directory` to change the folder.
- The MSTest and NUnit adapters attach the file to the test result; upload that folder to your reporting site.
- `log.ToReport()` returns the same text in memory, and `SoftlyLogFiles.Formatter` accepts a custom `ILogFormatter` for other formats.
- An assertion made through an explicit `BaseLog` is recorded on that log, using its options and numbering, and is mirrored into the active test scope so it still fails the test.
- Console output uses the active `Console.Out`, so test-runner capture and redirection keep working.

### Options

Passing assertions include their number and expected/actual details by default. Configure scope defaults without affecting recorded results:

```csharp
using var scope = TestLogs.BeginScope(output,
    new AssertionOptions { LogDetailedPassingAssertions = false });
```

- `LogPassingAssertions = false` suppresses passing output entirely; pass entries and numbering are still retained.
- `FailHard` throws immediately on an assertion failure.
- `IgnoreCase` sets the default for string comparisons. An explicit `ignoreCase` argument takes precedence.
- With MSTest `SoftlyMSTestTest`, override `AssertionLogOptions` to apply options to every test.

An individual assertion can replace the scope defaults for that assertion only:

```csharp
42.IsGreaterThan(0, "positive", options: new AssertionOptions { LogDetailedPassingAssertions = false });
Assertions.Verify(42, options: new AssertionOptions { LogPassingAssertions = false }).Equals(42, "expected value");
```

## Protecting sensitive data in logs

Logs are designed to be pasted into bug reports, so Softly masks `password`, `passwd`, `pwd`, `pw`, `client_secret`, `secret`, `token`, `access_token`, `refresh_token`, `api_key` and `apikey` values in URL query strings and JSON properties by default. Add your own rules or cap output size with `AssertionOptions`:

```csharp
new AssertionOptions
{
    Redact = text => text.Replace(accountNumber, "<account>"),
    MaxDetailLength = 4000,          // longer details are truncated
    RedactSensitiveValues = true     // default
};
```

## Support, versioning and sponsorship

- Versioning follows [SemVer](https://semver.org). Breaking changes only happen in major versions once 1.0 ships. Each release is recorded in the [changelog](https://github.com/o0lp/Softly/blob/main/changelog.md).
- The latest minor version receives fixes. Report security issues through the [security policy](https://github.com/o0lp/Softly/blob/main/SECURITY.md).
- Softly is free and MIT licensed. If your team relies on it, please consider [sponsoring the project](https://github.com/sponsors/o0lp). Company sponsors help fund maintenance, faster issue response and new adapters. One-off support is also welcome through [Buy Me a Coffee](https://buymeacoffee.com/greggismonb).
- See [CONTRIBUTING](https://github.com/o0lp/Softly/blob/main/CONTRIBUTING.md) to get involved. Third-party license information is in the [notices](https://github.com/o0lp/Softly/blob/main/THIRD-PARTY-NOTICES.md).
