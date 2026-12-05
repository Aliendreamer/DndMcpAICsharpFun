## MODIFIED Requirements

### Requirement: Common MSBuild properties are defined once at repo root
A root `Directory.Build.props` SHALL define `TargetFramework` (net11.0), `Nullable` (enable), `ImplicitUsings` (enable), `TreatWarningsAsErrors` (true), and `EnforceCodeStyleInBuild` (true) for every project in the solution. Individual csproj files SHALL NOT repeat these properties unless deliberately overriding with a justification comment.

#### Scenario: New project inherits solution defaults

- **WHEN** a new csproj is added under the repo root with no TargetFramework property
- **THEN** it builds targeting net11.0 with nullable reference types and warnings-as-errors enabled

#### Scenario: Solution builds warning-clean

- **WHEN** `dotnet build` runs on a clean checkout
- **THEN** the build succeeds with zero warnings (warnings fail the build)
