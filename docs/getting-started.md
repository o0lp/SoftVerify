# Getting started

## Install

Install `Softly` and the adapter matching the test framework. For example:

```sh
dotnet add package Softly
dotnet add package Softly.NUnit
```

Replace `Softly.NUnit` with `Softly.MSTest`, `Softly.XUnit`, or `Softly.XUnit.V3` as appropriate. The adapters reference the core package, so installing an adapter also brings `Softly` into the project.

## Write assertions

Import `Softly.Extensions` to use fluent extension assertions:

```csharp
using Softly.Extensions;

response.StatusCode.IsOk();
order.Total.IsGreaterThan(0);
order.Items.HasCount(3);
```

An assertion failure is recorded and does not stop the next assertion by default. Each method returns the original value when that supports chaining. Messages are optional; when omitted, Softly uses the source expression for the value under test.

For an explicit assertion object, logger, or per-assertion options, use a factory:

```csharp
using Softly;

Assertions.Verify(order.Total, Logging)
    .IsInRange(1m, 1000m, "order total is in range");
```

`Logging` in this example is provided by an adapter base class. The [API reference map](api-reference.md) lists the available `Verify` overloads.

## Test lifecycle

With an adapter, inherit its test base class or call its lifecycle methods from your own setup and cleanup hooks. The adapter creates one isolated log for the test and checks it at teardown/disposal. See [Framework adapters](framework-adapters.md) for framework-specific examples.

For a test framework without an adapter, establish and finalize a scope yourself:

```csharp
using Softly;
using Softly.Logging;

using var scope = TestLogs.BeginScope();

Assertions.Verify(42, scope.Log).IsGreaterThan(0, "positive value");
scope.Log.ThrowIfFailed();
```

`TestLogs.BeginScope` uses the current asynchronous execution context, so concurrent tests should each create their own scope. Dispose the scope after calling `ThrowIfFailed`; the `using` statement restores the previous log even when the test fails.

## Make a failure fail the test

An adapter performs this step automatically. In a custom integration, call `BaseLog.ThrowIfFailed()` once after all assertions. It throws `SoftlyException` containing the recorded failures. Alternatively, inspect `Assertions.TakeSummary()` in teardown, but note that taking a summary removes those assertion entries from the log; handle the returned failed count yourself.
