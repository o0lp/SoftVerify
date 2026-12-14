# Copilot Instructions

## Project Guidelines
- Follow the coding style, analyzer severities, and code-quality suggestions configured in the root `.editorconfig`; do not bypass diagnostics just to make a build pass.
- Resolve all build warnings in the affected project before considering a change complete. Do not suppress, downgrade, or ignore warnings to obtain a clean build unless the suppression is narrowly justified, documented, and approved by repository conventions.
- Prefer adding project-wide imports to the existing `Usings.cs` global usings file rather than repeating `using` directives across source files. Keep file-specific imports local when they are genuinely needed only in that file.
- Build multiline messages with `StringBuilder.AppendLine()` instead of concatenating `Environment.NewLine`.
- When redacting sensitive URL query parameters in logged URLs, handle password, client_secret, and pw parameters.
- Keep `src/SoftVerify` framework-independent; test-framework dependencies belong in separate adapter packages.
- Give each test its own `BaseLog` and call `ThrowIfFailed()` or its framework adapter at test teardown so accumulated failures fail the test.
- Add regression tests for assertion semantics, including empty and unequal collection dimensions, string comparison direction/case/null behavior, and structural object equality.
- Keep NuGet package metadata and the usage workflow in the root README accurate when changing public APIs or package boundaries.
- Maintain more than 90% line coverage for the `SoftVerify` production assembly. Add focused unit tests for new and changed behavior, and use the configured coverage threshold/report rather than estimating coverage from test count.
- Before completing a change, verify the affected project builds without warnings and run the test suite with coverage enabled; fix coverage regressions rather than weakening the threshold or excluding production code.
