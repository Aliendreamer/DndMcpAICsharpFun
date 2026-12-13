# Design: Remove the legacy LLM extraction path

## Context

See proposal.md for why. The LLM path lives mostly in `Features/Ingestion/EntityExtraction/` and is registered in
`AddEntityExtraction` (`Extensions/ServiceCollectionExtensions.cs`). That folder and that method also hold code the
live system still uses: canonical JSON read/write (`CanonicalJson`, `CanonicalJsonWriter`), `EntityNameIndex`,
`EntityNameMatcher` (with `MonsterStatLineName` / `MagicItemStatLineName`), `ExtractionNeedsReview`,
`EntityNameNormalizer`, the 5etools backfill providers, `FivetoolsCoverageHealthCheck` and `ReviewReindexWorker`.
`IngestionRecord.Status` is stored as a string (`HasConversion<string>()`).

## Goals / Non-Goals

**Goals:**

- Delete every type, route, test, DI registration and config key that only the LLM path uses.
- Leave the live system's behavior unchanged: programmatic extraction, apply-overrides, fill-fields, ingest-entities,
  coverage, validation, Review, Library, chat and MCP.

**Non-Goals:**

- Renaming or moving the kept types out of the `EntityExtraction` folder or namespace (a later tidy-up; it would bloat
  this diff).
- The SRD canonical file, other unregistered books, `Schemas/canonical/*.schema.json` (still generated and read).

## Decisions

- **Delete, don't hide.** The routes and their code go entirely. Hiding them behind a flag keeps dead code compiling
  and tested for nothing.
- **Delete by "unreferenced after removal", verified by the compiler.** Remove the routes and the orchestrator first,
  then remove each type that no longer has a reference (Serena `find_referencing_symbols`), repeating until nothing
  new is orphaned. Warnings-as-errors and the full test suite are the safety net. A type that is still referenced by
  kept code stays, even if it was listed as a candidate.
- **`AddEntityExtraction` keeps its name** and keeps the live registrations (backfill providers, coverage health
  check, review reindex queue and worker, canonical writer). Only the LLM registrations and the `InstrumentedOllama`
  helper go. `FullContainerScopeValidationTests.BuildServiceCollection` is updated in the same step.
- **Status migration.** `EntitiesExtracting` is only set by the LLM orchestrator. An EF migration runs
  `UPDATE "IngestionRecords" SET "Status" = 'JsonIngested' WHERE "Status" = 'EntitiesExtracting'` (the state before
  extraction started), then the enum value and `MarkEntitiesExtractingAsync` are removed. The `Down` is a no-op.
  Alternative considered: leave the value in the enum — rejected, it would stay as a state nothing can reach.
- **Config.** Remove the `Grounding` and `WebAuthorityReferee` option classes and the dead `EntityExtractionOptions`
  fields. The git-crypt appsettings files cannot be read here; leftover keys in them are harmless (unbound sections are
  ignored) and the owner can drop them later.
- **Old sidecar deletion stays.** `CanonicalSidecarFiles` and the programmatic runner's cleanup of `.errors`,
  `.warnings`, `.declined` and `.progress*` files remain, so old files left on disk still get cleaned.

## Risks / Trade-offs

- [A kept feature silently depended on a deleted type through DI only] → the full `dotnet test` (including
  `FullContainerScopeValidationTests`) and a live start of the rebuilt container must pass; Review, Library, chat and
  one `extract-programmatic` run are checked live.
- [A CLI tool under `Tools/` referenced a deleted type] → build the whole solution, not just the host.
- [Large diff hides an accidental deletion of live code] → tasks are split by area, each reviewed against the kept list
  above.

## Migration Plan

Deploy is a normal rebuild: the migration runs at startup (`MigrateDatabaseAsync`). Rollback is a git revert plus a
rebuild; the status rewrite is harmless to keep.
