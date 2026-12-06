# Log Masking Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Every Serilog log event is masked for secrets and personal data before any sink.

**Architecture:** One static helper builds the `Serilog.Enrichers.Sensitive` options; `Program.cs` applies it globally in
the existing `UseSerilog` chain, and the tests build a logger with the same helper, so they test the production rules.

**Tech Stack:** .NET 11, Serilog (Serilog.AspNetCore 11.0.1), `Serilog.Enrichers.Sensitive` 2.1.0, xunit, FluentAssertions.

**Spec:** `openspec/changes/log-masking/specs/structured-logging/spec.md` (design: `openspec/changes/log-masking/design.md`)

## Global Constraints

- Package `Serilog.Enrichers.Sensitive` version `2.1.0`, pinned in `Directory.Packages.props` (csproj reference version-less).
- Masked text is `***MASKED***`.
- Masking is global (`MaskingMode.Globally`), not limited to a log-context area.
- Masks: package default operators (email, IBAN, credit card); regex: `dndmcp_` personal keys, the `Password=` value in
  connection strings; property names `ApiKey`, `AdminApiKey`, `McpApiKey`, `Password`, `Token`.
- IP addresses are NOT masked (no IP operator).
- Exception text is not masked (accepted gap; do not work around it).
- Serilog stays the only logging provider; no Microsoft Compliance/Telemetry packages.
- Code edits with Serena tools; warnings are errors; implementers do not commit (the controller commits after the owner OKs).

## Review Focus

- A `dndmcp_` key embedded mid-sentence or in a URL query value is still masked → test in Task 1 (`PersonalKey_InsideText_IsMasked`).
- A connection string with `Password=` as the last segment (no trailing `;`) masks only the value → test in Task 1.
- Property-name matching ignores case (`apiKey`, `token`) → test in Task 1.
- A request-style event with an IP, path and status is byte-identical with and without masking → test in Task 1.
- A non-string property named `Token` (e.g. an int) is masked and does not throw → test in Task 1.

---

### Task 1: Masking helper, wiring, tests

**Files:**

- Modify: `Directory.Packages.props` (Serilog item group), `DndMcpAICsharpFun.csproj` (Serilog package references)
- Create: `Infrastructure/Logging/LogMasking.cs`
- Modify: `Program.cs:18-22` (the `UseSerilog` chain)
- Test: `DndMcpAICsharpFun.Tests/Infrastructure/LogMaskingTests.cs`

**Interfaces:**

- Produces: `public static class LogMasking` in namespace `DndMcpAICsharpFun.Infrastructure.Logging` with
  - `public const string MaskValue = "***MASKED***";`
  - `public static readonly IReadOnlyList<string> MaskedPropertyNames` = `ApiKey`, `AdminApiKey`, `McpApiKey`, `Password`, `Token`
  - `public static LoggerConfiguration WithDndMasking(this LoggerEnrichmentConfiguration enrich)` — calls
    `enrich.WithSensitiveDataMasking(Configure)`
  - `internal static void Configure(SensitiveDataEnricherOptions options)` — `Mode = MaskingMode.Globally`,
    `MaskValue = MaskValue`, keeps the default operators already in `options.MaskingOperators` and adds two
    `RegexMaskingOperator` subclasses (private nested or internal sealed in the same file): personal key
    `dndmcp_[A-Za-z0-9_-]+`, and connection-string password `(?<=Password=)[^;]*` (case-insensitive) so only the value is
    replaced; adds each name in `MaskedPropertyNames` to `options.MaskProperties` (`MaskProperty.WithDefaults(name)`).
  - Package API facts (checked in the 2.1.0 dll): `SensitiveDataEnricherOptions` has `Mode`, `MaskValue`,
    `MaskingOperators`, `MaskProperties`, `ExcludeProperties`; types `RegexMaskingOperator`, `MaskProperty`
    (`WithDefaults`), `MaskingMode`, `EmailAddressMaskingOperator`, `IbanMaskingOperator`, `CreditCardMaskingOperator`.
    If a member signature differs from this description, follow the dll and report it as a ruling.

- [ ] **Step 1: Pin the package** — add `<PackageVersion Include="Serilog.Enrichers.Sensitive" Version="2.1.0" />` to the
  Serilog item group and a version-less `<PackageReference Include="Serilog.Enrichers.Sensitive" />` next to the other
  Serilog references. `dotnet restore` succeeds.

- [ ] **Step 2: Write the failing tests** in `LogMaskingTests.cs`. Build the logger as
  `new LoggerConfiguration().Enrich.WithDndMasking().WriteTo.Sink(collector).CreateLogger()` with a small in-file
  `ILogEventSink` that collects events; assert on `RenderMessage()` and on property values.

  | Test | Logs | Asserts |
  | --- | --- | --- |
  | `PersonalKey_InMessage_IsMasked` | `"key {K}"`, `K = "dndmcp_AbC123-x_y"` | rendered has `***MASKED***`, not `dndmcp_AbC123` |
  | `PersonalKey_InsideText_IsMasked` | `"{U}"`, `U = "http://h/mcp?k=dndmcp_abc123&x=1"` | no `dndmcp_abc123`; `&x=1` kept |
  | `Email_IsMasked` | `"{E}"`, `E = "player@example.com"` | no `player@example.com` |
  | `ConnectionStringPassword_IsMasked` | `"{C}"`, `C = "Host=db;Password=s3cret;Database=dnd"` | contains `Password=***MASKED***;Database=dnd`, `Host=db` |
  | `ConnectionStringPassword_LastSegment_IsMasked` | `C = "Host=db;Password=s3cret"` | ends with `Password=***MASKED***` |
  | `SensitivePropertyNames_AreMasked` (Theory over the 5 names) | property `name = "free-form-value"` | property value is `***MASKED***` |
  | `SensitivePropertyName_IgnoresCase` | `"{apiKey}"` and `"{token}"` | both `***MASKED***` |
  | `NonStringTokenProperty_IsMasked` | `"{Token}"`, `Token = 42` | no throw; value `***MASKED***` |
  | `OrdinaryRequestEvent_IsUnchanged` | `"HTTP {Method} {Path} responded {Status} for {ClientIp}"`, `GET`, `/retrieval/search`, `200`, `172.18.0.5` | rendered equals the same event from a logger without masking |

- [ ] **Step 3: Run them to see them fail** — `dotnet test DndMcpAICsharpFun.Tests --filter LogMaskingTests`
  Expected: build error (`WithDndMasking` not defined).

- [ ] **Step 4: Implement `LogMasking`** as in the Interfaces block.

- [ ] **Step 5: Wire it** — in `Program.cs` add `.Enrich.WithDndMasking()` to the `UseSerilog` chain after
  `ReadFrom.Configuration(...)`, with a one-line comment (masks keys/emails/passwords in every event; exception text is
  not masked).

- [ ] **Step 6: Run the tests** — `dotnet test DndMcpAICsharpFun.Tests --filter LogMaskingTests` → all pass; then the
  full suite `dotnet test` → all pass, 0 warnings.

- [ ] **Step 7: Report** — write the report; list every ruling (any deviation from this plan or the package API
  described here). Do not commit.

### Task 2 (controller): Live check and close

- [ ] Rebuild the app (`docker compose -f docker-compose.yml up -d --build app`), wait for healthy.
- [ ] Baseline searches byte-identical to `qb.txt` (scratchpad `snap.sh`); `/metrics` answers (scratchpad `met.sh`).
- [ ] `docker logs` since the rebuild: no `***MASKED***` on ordinary lines, no new WRN/ERR.
- [ ] Owner OK on rulings → commit → tick `tasks.md` → `openspec archive log-masking -y` → dev-flow skill note →
  roadmap (Microsoft Table 5 packages "no — Serilog everywhere"; Table 6 next).
