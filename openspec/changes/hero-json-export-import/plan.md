# Hero JSON Export/Import Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: superpowers:subagent-driven-development.

**Goal:** Export a hero's latest sheet as JSON and import such a file as a new practice hero.

**Architecture:** Pure `HeroJson` validates; `HeroTransferService` reads/writes through `HeroRepository` under RLS;
the page only picks files and downloads blobs.

**Tech Stack:** .NET 11, EF Core/Postgres (RLS), Blazor Server, xunit.v3, AwesomeAssertions, bUnit.

**Spec:** `openspec/changes/hero-json-export-import/design.md`, `specs/practice-heroes/spec.md`.

## Global Constraints

- Serena for C#/razor edits; warnings are errors; no magic strings (format name, version, limits and messages are
  named constants); edition parsed once ("2014"/"2024" exactly).
- Limits exactly: file ≤ 256 KB; name 1–100 chars trimmed; total level 1–20; ability scores 1–30; class level ≥ 1;
  max HP ≥ 1; AC 1–40; `version` 1; `format` "dnd-hero". Snapshot label "Imported".
- The file never chooses owner, id or campaign. Never log file contents or sheets.
- Database tests run as `dnd_app`. Stage by name; commit on main with
  `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`. Never stage `Config/*`, `.vscode/settings.json`,
  `.claude/loop.md`, `.claude/output-styles`.

## Review Focus

- Export must refuse a hero the caller does not own (another user's, or one they only view in a campaign).
- A file with extra properties (userId, campaignId) must import as the caller's practice hero.
- A huge or malformed file must give a message, not an exception page.
- Round trip: export → import gives an equal sheet (serialize both, compare).
- Abilities 0 or 31, level 0 or 21, edition "2016" all refused.

---

### Task 1: Format and service

**Files:** Create `Features/Campaigns/HeroJson.cs`, `Features/Campaigns/HeroTransferService.cs`; register the
service where `HeroRepository` is registered. Tests `DndMcpAICsharpFun.Tests/Campaigns/HeroJsonTests.cs`,
`HeroTransferServiceTests.cs`.

**Interfaces — Produces:**
`HeroJson.Write(string name, DndVersion edition, CharacterSheet sheet) : string`;
`HeroJson.Read(string json) : HeroImport` where `record HeroImport(string? Name, DndVersion Edition, CharacterSheet? Sheet, string? Error)` (Error non-null = refused, others unset);
`HeroTransferService.ExportAsync(long userId, long heroId) : Task<HeroExport?>` with `record HeroExport(string FileName, string Json)` (null = not the caller's own hero or no snapshot);
`HeroTransferService.ImportAsync(long userId, string json) : Task<HeroImportResult>` with `record HeroImportResult(long? HeroId, string? Error)`.

- [ ] Tests: every refusal in the constraints (one each, with its message); extra properties ignored; round trip
  equal; export of another user's hero → null; export of a campaign hero you only view → null; import creates a
  practice hero owned by the caller with the file's edition and snapshot label "Imported".
- [ ] Implement; run `dotnet test --filter "FullyQualifiedName~HeroJson|FullyQualifiedName~HeroTransfer"`; commit
  `feat(heroes): hero JSON export and import service (roadmap 41)`.

### Task 2: Heroes page

**Files:** `CompanionUI/Pages/Heroes.razor`, a download helper in `wwwroot/` (e.g. `heroes.js` or added to an
existing script loaded by the layout); tests `DndMcpAICsharpFun.Tests/Components/HeroesPageTests.cs`.

**Interfaces — Consumes:** Task 1's `HeroTransferService`.

- [ ] bUnit tests: "Export JSON" shows on the user's own heroes only and calls the JS download with the file name
  and JSON (bUnit JSInterop); "Import JSON" with a valid file adds the hero to the list; a bad file shows the error
  message and adds nothing; a file over 256 KB shows the size message.
- [ ] Implement (InputFile with `accept=".json"`, read up to the limit); page still fits one screen.
- [ ] Run the component tests; commit `feat(ui): export and import heroes as JSON (roadmap 41)`.
