# Copilot Instructions

## Project Guidelines
- When redacting sensitive URL query parameters in logged URLs, handle password, client_secret, and pw parameters.
- Keep `src/SoftVerify` framework-independent; test-framework dependencies belong in separate adapter packages.
- Give each test its own `BaseLog` and call `ThrowIfFailed()` or its framework adapter at test teardown so accumulated failures fail the test.
- Add regression tests for assertion semantics, including empty and unequal collection dimensions, string comparison direction/case/null behavior, and structural object equality.
- Keep NuGet package metadata and the usage workflow in the root README accurate when changing public APIs or package boundaries.
