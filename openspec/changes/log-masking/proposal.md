# Proposal

## Why

Table 5 of the dotnet/extensions roadmap (Compliance.Redaction, Telemetry log enrichment, ExceptionSummarization) assumed
Microsoft's logging pipeline. This app uses Serilog everywhere (`UseSerilog` replaces the MEL logger factory), so those
packages would do nothing. Nothing leaks today (no key, player question or email is logged), but nothing stops a future
log line or a library from leaking one. A Serilog-native mask on every log event is the guard.

## What Changes

- Add `Serilog.Enrichers.Sensitive` 2.1.0 (pinned in `Directory.Packages.props`).
- Program.cs `UseSerilog` chain adds `.Enrich.WithSensitiveDataMasking(...)`, applied globally to every event.
- Masks: the package defaults email and credit card (IBAN removed; no IP masking), plus regex rules for `dndmcp_` personal keys and
  `Password=` in connection strings, plus masking by property name: `ApiKey`, `AdminApiKey`, `McpApiKey`, `Password`,
  `Token`. Masked text is the package default `***MASKED***`.
- Known gap, accepted: exception text is not masked.
- Roadmap: Microsoft's Table 5 packages are marked "no — Serilog everywhere"; Table 6 is next.

## Capabilities

### New Capabilities

(none)

### Modified Capabilities

- `structured-logging`: adds a requirement that every log event is masked for secrets and personal data before any sink.

## Impact

- Code: `Program.cs` (one enricher setting, likely through a small static helper so tests use the same configuration).
- Dependencies: one new NuGet package (netstandard2.0, Serilog-only).
- Tests: Serilog test-sink tests per mask rule.
- No endpoint, config-key or behaviour change other than masked log text.
