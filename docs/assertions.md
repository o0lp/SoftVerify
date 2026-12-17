# Assertion API

Softly exposes two styles over the same assertion behavior: fluent extensions for concise tests and `Assertions.Verify` factories for explicit control.

## Fluent extensions

Import `Softly.Extensions`:

```csharp
using Softly.Extensions;

customer.Name.IsNotNullOrWhiteSpace();
customer.Age.IsInRange(18, 120, "customer age");
new[] { "created", "validated" }.ContainsValue("validated");
```

The source expression becomes the default message. Supply a message to make a failure easier to understand in test output. Fluent assertions return the original value when possible, so multiple checks can be chained:

```csharp
"ready"
    .StartsWithText("re", "status prefix")
    .EndsWithText("dy", "status suffix");
```

String comparisons use ordinal, case-sensitive comparison by default. Set `ignoreCase: true` on supported methods or set `AssertionOptions.IgnoreCase` for a log to change the default; a per-call setting takes precedence.

## Explicit factories

Use factories when a call needs a specific log, `failHard` behavior, or assertion options:

```csharp
using Softly;
using Softly.Logging;

var options = new AssertionOptions { LogDetailedPassingAssertions = false };
Assertions.Verify(response.StatusCode, log, options: options).IsOk("response status");
Assertions.Verify(payload).IsEquivalentTo(expected, ignoreMembers: ["RequestId"]);
```

Most value types have a `Verify` overload. Generic numeric values use `INumber<T>`. Use `VerifyEnums<TEnum>` for enums and `VerifyDictionary<TKey, TValue>` for dictionaries or other key/value sequences. A factory with no explicit logger uses the current `TestLogs.Log`.

## Assertion catalog

| Value or operation | Common checks |
|---|---|
| Boolean | `IsTrue`, `IsFalse` |
| Strings | `Equals`, `DoesNotEqual`, `Contains`, `DoesNotContain`, `StartsWith`, `EndsWith`, `Matches`, null/empty/whitespace checks |
| Numbers | equality, ordering, inclusive `IsInRange`, tolerance-based `IsCloseTo` |
| Dates and times | `DateTime` / `DateTimeOffset` equality, ordering, and tolerance |
| `TimeSpan` | equality, ordering, range, and tolerance |
| `Guid` | equality and empty/non-empty checks |
| Objects | structural equality/equivalence, null/type checks, and reference identity |
| Sequences | count, empty, contains, equality, ordering, duplicates, and predicate checks |
| Dictionaries | key/value presence, count, empty, and expected entries |
| Enums | equality, flags, membership, and defined values |
| HTTP status | exact status, status class, and common status codes |
| `HttpResponseMessage` | status, headers, content type, and asynchronous body text |
| Actions | `Throws`, `ThrowsAsync`, `ThrowsWithMessage`, `DoesNotThrow`, and async variants |
| Workflow | `EventuallyAsync`, `Soft`, and `SoftAsync` |

The [API reference map](api-reference.md) points to each public assertion interface and factory.

## Sequence semantics

`Equals(expected)` is order-sensitive by default. Set `ignoreOrder: true` to compare as a multiset: duplicate counts still matter. Pass an `IEqualityComparer<T>` when the element type needs custom equality. Sorted checks accept an `IComparer<T>`.

`AllSatisfy` follows universal-quantification semantics: it passes for an empty sequence. `AnySatisfy` fails and `NoneSatisfy` passes for an empty sequence. A null sequence is not treated as an empty sequence; use `IsNull` or `IsEmpty` according to the expectation.

Some sequence assertions enumerate values for both evaluation and diagnostics. Prefer arrays, lists, or other repeatable collections over one-shot or side-effecting enumerables.

## Structural object checks

`Assertions.Verify(actual).Equals(expected)` and `IsEquivalentTo(expected)` compare JSON representations using `System.Text.Json`. The default null handling omits null-valued properties. `IsEquivalentTo` can ignore JSON property names recursively, case-insensitively:

```csharp
Assertions.Verify(actualOrder).IsEquivalentTo(
    expectedOrder,
    "orders match except generated fields",
    ignoreMembers: ["Id", "CreatedAt"]);
```

Ignored names refer to serialized JSON property names, including names changed by serialization attributes. Structural equality is not CLR reference equality; use `AreSame` or `AreNotSame` when object identity is what matters.

## Exceptions and workflow assertions

`Throws<TException>` accepts derived exception types unless exact matching is requested. `ThrowsWithMessage<TException>` also checks that the exception message contains the expected text. These methods return the caught exception on success, or `null` when the expected exception was not observed.

`EventuallyAsync` polls until a condition succeeds or the timeout expires, then records one assertion result. Exceptions from the condition count as unsuccessful attempts, except `OperationCanceledException`, which is allowed to propagate. Pass a cancellation token to stop the polling delay.

`Soft` and `SoftAsync` group a step: assertions and unexpected exceptions inside the block are collected, then the block throws once if it recorded failures. Use this when later steps should not run after a prerequisite step fails; use ordinary soft assertions when all independent checks should continue.

## Soft versus fail-hard behavior

Soft failures are the default. Set `failHard: true` on a factory or `AssertionOptions.FailHard` to throw immediately for a failed assertion. A test log still contains the assertion result; the adapter or teardown can report accumulated failures as well.
