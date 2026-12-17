# API reference map

This page is a task-oriented index, not a duplicate of every XML comment. The public XML documentation is included in package build output and shown by IDE IntelliSense. Follow the source links for the full member list and signatures.

## Assertion factories

`Softly.Assertions` creates the typed assertion interfaces and also provides workflow helpers.

| API | Use it for | Declaration |
|---|---|---|
| `Assertions.Verify(bool)` | Boolean checks | [Assertions.cs](../src/Softly/Assertions.cs) |
| `Assertions.Verify(string?)` | String checks | [Assertions.cs](../src/Softly/Assertions.cs) |
| `Assertions.Verify<T>(T)` where `T : INumber<T>` | Generic numeric checks | [Assertions.cs](../src/Softly/Assertions.cs) |
| `Assertions.Verify(DateTime)` / `Verify(DateTimeOffset)` | Date/time checks | [Assertions.cs](../src/Softly/Assertions.cs) |
| `Assertions.Verify(IEnumerable<T>?)` | Sequence checks | [Assertions.cs](../src/Softly/Assertions.cs) |
| `Assertions.VerifyDictionary<TKey, TValue>(...)` | Dictionary/key-value checks | [Assertions.cs](../src/Softly/Assertions.cs) |
| `Assertions.VerifyEnums<TEnum>(...)` | Enum checks | [Assertions.cs](../src/Softly/Assertions.cs) |
| `Assertions.Verify(object?)` | Structural, type, null, and identity checks | [Assertions.cs](../src/Softly/Assertions.cs) |
| `Assertions.Verify(HttpStatusCode)` / `Verify(HttpResponseMessage?)` | HTTP response checks | [Assertions.cs](../src/Softly/Assertions.cs) |
| `Assertions.Verify(Guid)` / `Verify(TimeSpan)` / `Verify(Uri?)` | Common value types | [Assertions.cs](../src/Softly/Assertions.cs) |

All factories accept an optional `BaseLog`, `failHard` setting, and `AssertionOptions` override. Without an explicit logger, the current `TestLogs.Log` is used.

## Assertion interfaces

| Interface | Main purpose | Declaration |
|---|---|---|
| `IAssertionsBool` | `IsTrue`, `IsFalse` | [IAssertionsBool.cs](../src/Softly/AssertionsHelpers/Interfaces/IAssertionsBool.cs) |
| `IAssertionsStrings` | String comparisons, containment, regex, and null/whitespace checks | [IAssertionsStrings.cs](../src/Softly/AssertionsHelpers/Interfaces/IAssertionsStrings.cs) |
| `IAssertionsNumbers<T>` / `IAssertionsIntegers` | Equality, ordering, ranges, and tolerance | [IAssertionsNumbers.cs](../src/Softly/AssertionsHelpers/Interfaces/IAssertionsNumbers.cs) |
| `IAssertionsEnumerable<T>` / `IAssertionsLists` | Sequence and string-list checks | [IAssertionsEnumerable.cs](../src/Softly/AssertionsHelpers/Interfaces/IAssertionsEnumerable.cs) |
| `IAssertionsDictionaries<TKey, TValue>` | Key/value checks | [IAssertionsDictionaries.cs](../src/Softly/AssertionsHelpers/Interfaces/IAssertionsDictionaries.cs) |
| `IAssertionsObjects` | Structural comparison, type, null, and reference checks | [IAssertionsObjects.cs](../src/Softly/AssertionsHelpers/Interfaces/IAssertionsObjects.cs) |
| `IAssertionsDateTimes<T>` / `IAssertionsTimeSpans` | Date/time and duration checks | [IAssertionsDateTimes.cs](../src/Softly/AssertionsHelpers/Interfaces/IAssertionsDateTimes.cs) |
| `IAssertionsEnums<TEnum>` | Enum values and flags | [IAssertionsEnums.cs](../src/Softly/AssertionsHelpers/Interfaces/IAssertionsEnums.cs) |
| `IAssertionsGuids` / `IAssertionsUris` | GUID and URI checks | [IAssertionsGuids.cs](../src/Softly/AssertionsHelpers/Interfaces/IAssertionsGuids.cs) |
| `IAssertionsStatusCodes` / `IAssertionsHttpResponses` | HTTP status and response checks | [IAssertionsStatusCodes.cs](../src/Softly/AssertionsHelpers/Interfaces/IAssertionsStatusCodes.cs) |
| `IAssertionsCollections` | Nested string-list comparisons | [IAssertionsCollections.cs](../src/Softly/AssertionsHelpers/Interfaces/IAssertionsCollections.cs) |

Fluent extensions are in [`Softly.Extensions.AssertionExtensions`](../src/Softly/Extensions/AssertionExtensions.cs). Their messages default to the source expression and they return the original value where possible.

## Workflow helpers

The static `Assertions` class also exposes:

- `Throws<TException>`, `ThrowsAsync<TException>`, `ThrowsWithMessage<TException>`, and `DoesNotThrow` variants.
- `EventuallyAsync` overloads for synchronous and asynchronous conditions.
- `Soft` and `SoftAsync` step blocks.
- `TakeSummary` for explicit count-and-reset integrations.

See [Assertions.cs](../src/Softly/Assertions.cs) for signatures and XML comments, and the [assertion guide](assertions.md) for behavior and examples.

## Logging and lifecycle

| Type | Purpose | Declaration |
|---|---|---|
| `BaseLog` | Stores assertion entries, writes output, formats reports, and throws on accumulated failures | [BaseLog.cs](../src/Softly/Logging/BaseLog.cs) |
| `TestLogs` / `TestLogScope` | Associates a per-test log with the current async execution context | [TestLogs.cs](../src/Softly/Logging/TestLogs.cs), [TestLogScope.cs](../src/Softly/Logging/TestLogScope.cs) |
| `AssertionOptions` | Configures pass output, hard failures, redaction, callbacks, and truncation | [AssertionOptions.cs](../src/Softly/Logging/AssertionOptions.cs) |
| `SoftlyLogFiles` / `ILogFormatter` | Writes reports and supports custom report formatting | [SoftlyLogFiles.cs](../src/Softly/Logging/SoftlyLogFiles.cs), [ILogFormatter.cs](../src/Softly/Logging/ILogFormatter.cs) |
| `AssertionSummary` | Represents counts returned by `TakeSummary` | [AssertionSummary.cs](../src/Softly/AssertionSummary.cs) |
| `SoftlyException` | Carries accumulated failed assertions | [SoftlyException.cs](../src/Softly/Exceptions/SoftlyException.cs) |

For lifecycle examples, report options, and safe handling of sensitive values, see [Logging and diagnostics](logging.md) and [Framework adapters](framework-adapters.md).
