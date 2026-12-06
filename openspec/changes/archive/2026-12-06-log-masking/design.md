# Design

## Context

Serilog is the sole logging provider (`structured-logging` spec); `Program.cs` configures it with
`UseSerilog((ctx, cfg) => cfg.ReadFrom.Configuration(...).MinimumLevel.Override(...))`. Microsoft's Compliance.Redaction
and Telemetry enrichment hook `ExtendedLoggerFactory`, which `UseSerilog` replaces, so they cannot run here. A recon on
2026-12-06 found no log line that writes a key, a player question or an email today; the request log writes path only.

## Goals / Non-Goals

**Goals:**

- One global mask over every Serilog event (app and library logs), before any sink.
- Cover the secrets this app has: personal `dndmcp_` keys, the admin and shared MCP keys (by property name), connection
  string passwords, emails.

**Non-Goals:**

- Masking exception text (package limitation; accepted gap).
- Masking IP addresses (needed for rate-limit and request diagnostics).
- Microsoft Compliance.Redaction, Telemetry enrichment, ExceptionSummarization (do not fit Serilog everywhere).
- Changing what is logged.

## Decisions

- **D1 Package, not own code:** `Serilog.Enrichers.Sensitive` 2.1.0 (owner). Maintained (Aug 2025), netstandard2.0.
- **D2 Global masking:** applied in the `UseSerilog` chain so every event is masked, not only events inside a scope.
- **D3 Operators:** package defaults email and credit card kept, IBAN removed (its regex has no word
  boundaries and masked fragments of hex cache-key hashes in the live check; the app holds no bank data); IP operator not added; two regex operators added:
  `dndmcp_` personal keys and the `Password=` value in connection strings.
- **D4 Property names:** `ApiKey`, `AdminApiKey`, `McpApiKey`, `Password`, `Token` are masked by name, because the admin
  and shared MCP keys are free-form strings no pattern can match.
- **D5 Mask text:** package default `***MASKED***`.
- **D6 Testability:** the masking options are built in one static place that both `Program.cs` and the tests use, so the
  tests check the production rules, not a copy.

## Risks / Trade-offs

- Exception messages are not masked → mitigated by today's code not putting keys in exceptions.
- A regex over every event costs CPU → our log volume is low; accepted.
- Over-masking (e.g. a `Token` property that is not secret) hides diagnostics → none exists today; revisit if seen.
