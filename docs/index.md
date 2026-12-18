# Softly documentation

This guide expands on the [README quick start](../README.md) with practical guidance for choosing assertion APIs, integrating a test framework, and configuring logs.

## Guides

- [Getting started](getting-started.md) — install packages, create a per-test log, and choose a test lifecycle.
- [Assertions](assertions.md) — fluent and explicit APIs, assertion semantics, and common workflows.
- [Framework adapters](framework-adapters.md) — MSTest, NUnit, xUnit v2, xUnit v3, and custom integrations.
- [Logging and diagnostics](logging.md) — output options, report files, hooks, and sensitive data handling.
- [API reference map](api-reference.md) — public factories, interfaces, logging types, and links to their XML-documented declarations.

## Supported platforms

The packages target .NET Standard 2.0, .NET Standard 2.1, and .NET 8, 9, 10, and 11. This supports .NET Framework 4.6.1 and later, plus compatible Mono and Unity hosts. The core `Softly` package does not depend on a test framework; install one adapter package alongside it when using an adapter. See [Framework adapters](framework-adapters.md) for the package matrix.

Public members have XML documentation enabled in the package projects. IDEs show these comments through IntelliSense; the [API reference map](api-reference.md) groups the public surface by task and links to the declarations in the repository.

## Documentation conventions

Examples use the default soft-failure behavior: a failed assertion is recorded and execution continues; an adapter or custom teardown fails the test when it checks the log. Explicit messages in examples are descriptive labels; in normal use they can be omitted because extension methods capture the source expression.

For release-specific behavior, use the documentation shipped with the matching package version. This guide is maintained alongside the source so behavior changes can be reviewed with code changes.
