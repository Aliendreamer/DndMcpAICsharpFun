# Tasks

## 1. Log masking

- [x] 1.1 Pin `Serilog.Enrichers.Sensitive` 2.1.0 in `Directory.Packages.props` and reference it from the app project
- [x] 1.2 Build the masking options in one static helper (default operators, `dndmcp_` and `Password=` regex operators,
  masked property names, `***MASKED***`)
- [x] 1.3 Apply it globally in the `UseSerilog` chain in `Program.cs`
- [x] 1.4 Tests through a Serilog test sink: `dndmcp_` key, email, connection string password, each masked property
  name, and an ordinary request-style event (with an IP) unchanged
- [x] 1.5 Full suite green with 0 warnings

## 2. Live check and close

- [x] 2.1 Rebuild the app container; baseline searches byte-identical; `/metrics` works; no masking noise in logs
- [x] 2.2 Roadmap: Microsoft Table 5 packages marked "no — Serilog everywhere"; Table 6 next (IBAN default dropped after the live check)
