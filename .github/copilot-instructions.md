# Copilot Instructions

## Project Guidelines
- Follow the coding style, analyzer severities, and code-quality suggestions configured in the root `.editorconfig`; do not bypass diagnostics just to make a build pass.
- Prefer adding project-wide imports to the existing `Usings.cs` global usings file rather than repeating `using` directives across source files. Keep file-specific imports local when they are genuinely needed only in that file.
- When redacting sensitive URL query parameters in logged URLs, handle password, client_secret, and pw parameters.
- Keep `src/SoftVerify` framework-independent; test-framework dependencies belong in separate adapter packages.
- Give each test its own `BaseLog` and call `ThrowIfFailed()` or its framework adapter at test teardown so accumulated failures fail the test.
- Add regression tests for assertion semantics, including empty and unequal collection dimensions, string comparison direction/case/null behavior, and structural object equality.
- Keep NuGet package metadata and the usage workflow in the root README accurate when changing public APIs or package boundaries.
