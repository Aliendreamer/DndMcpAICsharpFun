## MODIFIED Requirements

### Requirement: Test projects share their test stack via an opt-in flag
`Directory.Build.targets` SHALL provide the common test packages (xunit.v3, xunit.runner.visualstudio, Microsoft.NET.Test.Sdk, AwesomeAssertions, Microsoft.Testing.Extensions.CodeCoverage) to any project that sets `IsTestProject=true`. Test csprojs SHALL NOT declare these references individually.

#### Scenario: Test project gets the stack from the flag

- **WHEN** a csproj sets `<IsTestProject>true</IsTestProject>` and declares no xunit reference
- **THEN** its tests build and run under `dotnet test`

#### Scenario: No FluentAssertions reference remains

- **WHEN** the solution's package versions and test-stack references are inspected
- **THEN** none of them names `FluentAssertions`, and no test file has `using FluentAssertions;`
