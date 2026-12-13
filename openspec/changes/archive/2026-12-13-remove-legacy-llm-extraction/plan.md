# Remove Legacy LLM Extraction Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or
> superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Delete the dead qwen3 LLM entity-extraction path and its repair routes without changing any live behavior.

**Architecture:** Pure removal. Routes first, then the pipeline they reached (deleting by "unreferenced after
removal", proven by the compiler), then the status enum value behind an EF data migration, then docs.

**Tech Stack:** .NET 11, ASP.NET Core minimal APIs, EF Core + Npgsql, xUnit + AwesomeAssertions, Testcontainers.

**Spec:** `openspec/changes/remove-legacy-llm-extraction/` (proposal.md, design.md, specs/, tasks.md)

## Global Constraints

- Work on `main`; commit each reviewed task straight to main. Commit messages end with
  `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.
- **CRITICAL — Serena:** call `initial_instructions` first. ALL code reads and edits (`.cs`, `.razor`) go through
  Serena (`find_symbol`, `find_referencing_symbols`, `replace_symbol_body`, `safe_delete_symbol`,
  `replace_content` in **literal** mode). Do NOT edit `.cs` with sed, python or Bash. Deleting a whole file with
  `git rm` is allowed. Check `git diff` of every touched file before committing.
- Never read `Config/appsettings*.json` or `.env*`.
- `dotnet build` / `dotnet test` need `dangerouslyDisableSandbox: true` (git-crypt). Docker must run for the
  persistence tests.
- Warnings are errors. Build the whole solution (`dotnet build DndMcpAICsharpFun.slnx` or the `.sln` at the root),
  which includes `Tools/*`.
- **Keep list — never delete these** even if they look extraction-related: `CanonicalJson`, `CanonicalJsonWriter`,
  `CanonicalJsonLoader`, `EntityNameIndex`, `EntityNameMatcher`, `MonsterStatLineName`, `MagicItemStatLineName`,
  `ExtractionNeedsReview`, `EntityNameNormalizer`, `EntityBackfillService` and the `*BackfillProvider`s,
  `EntityFieldFillService`, `FivetoolsCoverageService`, `FivetoolsCoverageHealthCheck`, `ReviewReindexQueue`,
  `ReviewReindexWorker`, `CanonicalSidecarFiles`, `EntityExtractionOptions` (`CanonicalDirectory`,
  `SchemasDirectory`, `ConversionCacheDirectory`, `FivetoolsDataDirectory`), `PdfConversionDiskCache`,
  `OllamaClientKeys.Ingest`, everything under `Features/Ingestion/Programmatic/`, `books/canonical/*`,
  `Schemas/canonical/*`.
- Every `.http` change is mirrored in `dnd-mcp-api.insomnia.json` in the same commit.

## Review Focus

- A kept feature reached a deleted type only through DI → `FullContainerScopeValidationTests` and a live container start
  must pass (Task 2, Task 5).
- A `Tools/*` console referenced a deleted type → whole-solution build (Task 2).
- An `IngestionRecords` row still in `EntitiesExtracting` after deploy → migration test (Task 3).
- A removed route silently still mapped (e.g. a second `Map*` call) → 404 test (Task 1).
- The programmatic runner's cleanup of OLD sidecar files still works → existing `CanonicalSidecarFilesTests` and
  programmatic runner tests stay green (Task 2).

---

### Task 1: Remove the legacy routes and their services

**Files:**

- Modify: `Features/Admin/BooksAdminEndpoints.cs` (remove the `Map*` lines for `extract-entities`,
  `backfill-entities`, `flag-unknown-entities`, `reground-entities` and the handlers `ExtractEntities`,
  `BackfillEntities`, `BackfillAllTypes`, `FlagUnknownEntities`, `Reground`)
- Delete: `Features/Admin/CanonicalTypeFixerEndpoints.cs`, `Features/Admin/CanonicalNameNormalizerEndpoints.cs`,
  `Features/Admin/RegroundService.cs`, `Features/Admin/RegroundResult.cs`, `CanonicalTypeFixerService`,
  `CanonicalNameNormalizerService` (find their files with Serena)
- Modify: `Program.cs:141-142` (drop `MapCanonicalTypeFixerEndpoints()` / `MapCanonicalNameNormalizerEndpoints()`),
  their DI registrations, `DndMcpAICsharpFun.http`, `dnd-mcp-api.insomnia.json`
- Delete tests: `Tests/Admin/RegroundEndpointTests.cs`, `RegroundServiceIntegrationTests.cs`,
  `RegroundServiceTests.cs`, `Tests/Entities/Admin/CanonicalTypeFixerTests.cs`,
  `CanonicalNameNormalizerServiceTests.cs`, `ExtractEntitiesEndpointTests.cs`, `EntityBackfillEndpointTests.cs`
- Keep: `EntityBackfillServiceTests.cs`, `MonsterBackfillServiceTests.cs` (the services stay). Trim only the
  removed-route cases from `Tests/Entities/ProgrammaticGuardTests.cs` and `Tests/Embedding/EmbeddingCacheTests.cs`
  if they reference removed members.
- Test: `Tests/Admin/RemovedLegacyRoutesTests.cs` (new)

**Interfaces:** Produces nothing new. After this task `RegroundService`, the type fixer and the normalizer services
no longer exist.

- [ ] **Step 1: Write the failing test** `RemovedLegacyRoutesTests` using the project's existing admin
  WebApplicationFactory pattern (copy the setup of an existing admin endpoint test such as
  `Tests/Admin/RegroundEndpointTests.cs` before deleting it). A `[Theory]` over
  `POST /admin/books/1/extract-entities`, `/admin/books/1/reground-entities`, `/admin/books/1/backfill-entities`,
  `/admin/books/1/backfill-entities?type=Spell`, `/admin/books/1/flag-unknown-entities`,
  `/admin/canonical/fix-types`, `/admin/canonical/normalize`, each sent WITH a valid admin key, asserting
  `response.StatusCode.Should().Be(HttpStatusCode.NotFound)`.
- [ ] **Step 2: Run it** — `dotnet test --filter RemovedLegacyRoutesTests`; expected FAIL (routes answer 202/400/200).
- [ ] **Step 3: Remove** the routes, handlers, endpoint files, services, DI registrations and tests listed above.
- [ ] **Step 4: Update** `DndMcpAICsharpFun.http` (drop the requests for the seven routes, incl. the `force`,
  `errorsOnly` and judge variants) and the matching `dnd-mcp-api.insomnia.json` entries; keep both files valid
  (`python3 -m json.tool dnd-mcp-api.insomnia.json > /dev/null`).
- [ ] **Step 5: Verify** — whole-solution build has 0 warnings; `dotnet test --filter "RemovedLegacyRoutesTests|Admin"`
  passes.
- [ ] **Step 6: Commit** `refactor(admin): remove legacy LLM extraction and repair routes`.

### Task 2: Remove the LLM pipeline

**Files:**

- Modify: `Features/Ingestion/IIngestionQueue.cs` (drop `IngestionWorkType.ExtractEntities`),
  `IngestionQueueWorker` (drop its `case`), `Extensions/ServiceCollectionExtensions.cs` (`AddEntityExtraction`,
  about lines 305-414: drop the LLM registrations and the `InstrumentedOllama` helper; keep the keep-list
  registrations), `Tests/Di/FullContainerScopeValidationTests.cs`, `Features/Ingestion/Pdf/HeadingTocMapper.cs`
  (comments that name `EntityCandidateScanner`: reword to describe the category list itself)
- Delete from `Features/Ingestion/EntityExtraction/` (only once unreferenced): `EntityExtractionOrchestrator`,
  `IEntityExtractionOrchestrator`, `EntityExtractionRunner`, `DeclineRecovery`, `RecoveryHeadingGuard`,
  `CandidateExtractor`, `UnionExtraction`, `ExtractionUnionSchemaBuilder`, `SemanticChunker`, `EntityFieldMerger`,
  `PartialJsonRecoverer`, `ExtractionRetryPolicy`, `ExtractionPromptBuilder`, `IEntityExtractionLlmClient`,
  `OllamaEntityExtractionClient`, `ExtractionRequest`, `ExtractionResponse`, `EntitySchemaProvider`,
  `EntityCandidate`, `EntityCandidateBuilder`, `EntityCandidateScanner`, `ScannerInput`, `StatBlockScanner`,
  `ExtractionCandidateDeduplicator`, `DeterministicTypeResolver`, `ExtractionEntityIds`, `ExtractionSignatures`,
  `ExtractionDispositionPolicy`, `IntraBookReferenceClassifier`, `MinerUTableCollector`, `FivetoolsEntityTypeMap`,
  `ExtractionErrorsFile`, `ExtractionWarningsFile`, `ExtractionDeclinedFile`, `SidecarJsonFileWriter`,
  `ExtractionCheckpointStore`, the grounding types (`GroundingCascade`, `IGroundingCascade`, `GroundingCombiner`,
  `GroundingVerdict`, `GroundingActionPolicy`, `GroundingOptions`, `ITier1Grounding`, `Tier0FieldGrounding`,
  `Tier1EmbeddingGrounding`, `IGroundingJudge`, `QwenGroundingJudge`), `Authority/WebAuthorityReferee`,
  `IWebAuthorityReferee`, `WebAuthorityRefereeOptions`; `Schemas/examples/` if nothing else reads it
- Delete their tests under `Tests/Entities/Extraction/` and `Tests/Ingestion/EntityExtraction/` (keep
  `CanonicalJsonWriterTests`, `EntityNameNormalizerTests`, `EntityNameIndexTests`, `EntityNameMatcherTests`,
  `EntityNameMatcherSourcePreferenceTests`, `MonsterNameCleanupTests`, `MagicItemStatLineNameTests`,
  `MonsterStatLineNameTests`); trim the `ExtractEntities` cases from `Tests/Ingestion/IngestionQueueWorkerTests.cs`
- Modify: `EntityExtractionOptions` — remove `MaxRetriesPerEntity`, `MaxOutputTokensPerEntity`,
  `ProgressLogIntervalSeconds`, `CheckpointIntervalCandidates`, `ExamplesDirectory`, `MaxTokensPerChunk`,
  `MaxTypeDecisionChars` once unreferenced

**Interfaces:** Consumes Task 1 (no route reaches the orchestrator any more). Produces: `IngestionWorkType` has only
`IngestBlocks` and `IngestEntities`.

- [ ] **Step 1:** Remove `IngestionWorkType.ExtractEntities`, its worker case and the orchestrator; build to list what
  breaks.
- [ ] **Step 2:** Repeat: `find_referencing_symbols` on each candidate above; delete it (and its tests and DI line)
  when it has no reference outside the candidates; build. Stop when the build is clean and no candidate is left
  with only test references. A candidate still referenced by keep-list code stays — note it in the commit message.
- [ ] **Step 3:** Update `FullContainerScopeValidationTests.BuildServiceCollection` to match `Program`'s `Add*`
  sequence after the DI change.
- [ ] **Step 4: Verify** — whole-solution build 0 warnings; FULL `dotnet test` green (not filtered);
  `grep -rn "OllamaEntityExtractionClient\|GroundingCascade\|ExtractionCheckpointStore" --include=*.cs .` (excluding
  bin/obj) finds nothing.
- [ ] **Step 5: Commit** `refactor(extraction): remove the legacy LLM extraction pipeline`.

### Task 3: Remove the EntitiesExtracting status

**Files:**

- Create: `Migrations/<timestamp>_RemoveEntitiesExtractingStatus.cs` (+ Designer, snapshot update) via
  `dotnet ef migrations add RemoveEntitiesExtractingStatus`
- Modify: `Domain/IngestionStatus.cs` (drop `EntitiesExtracting`), `Features/Ingestion/Tracking/IIngestionTracker.cs`
  and `IngestionTracker.cs` (drop `MarkEntitiesExtractingAsync`), `BooksAdminEndpoints.EnqueueOrFailAsync` (drop the
  status check)
- Test: `Tests/Persistence/RemoveEntitiesExtractingMigrationTests.cs` (new)

**Interfaces:** Consumes Task 2 (the orchestrator, the only caller of `MarkEntitiesExtractingAsync`, is gone).

- [ ] **Step 1: Write the failing test** following `Tests/Persistence/CampaignEditionMigrationTests.cs` (throwaway
  database on the shared container, migrate to `PreviousMigration = "20261213153548_BastionVersion"`, raw-SQL insert
  of an `IngestionRecords` row with `"Status" = 'EntitiesExtracting'` and one with `'EntitiesIngested'`, apply the
  migration under test). Assert the first row's `Status` is `'JsonIngested'` and the second is still
  `'EntitiesIngested'`.
- [ ] **Step 2: Run it** — expected FAIL (migration does not exist).
- [ ] **Step 3:** Remove the enum value and tracker method, then add the migration. Its `Up` contains only
  `migrationBuilder.Sql("UPDATE \"IngestionRecords\" SET \"Status\" = 'JsonIngested' WHERE \"Status\" = 'EntitiesExtracting';")`;
  `Down` is empty. Confirm the generated migration has no schema operations.
- [ ] **Step 4: Verify** — the new test passes; FULL `dotnet test` green.
- [ ] **Step 5: Commit** `refactor(ingestion): drop the EntitiesExtracting status (migration rewrites leftovers)`.

### Task 4: Docs and skills

**Files:** `README.md`, `.claude/skills/book-ingestion/SKILL.md`, `.claude/skills/dev-flow/SKILL.md`,
`.claude/skills/model-eval/SKILL.md` (the `.claude/skills` folder is write-protected in the sandbox: edit with the
Edit tool or a command run with `dangerouslyDisableSandbox: true`; these files are git-crypt, `git diff --text`
shows them).

- [ ] **Step 1:** README: qwen3 is the chat model; drop the "entity extraction" wording and any LLM-extraction route
  rows. book-ingestion: drop the `extract-entities` / legacy-LLM route text, the `.declined.json` sidecar, and the
  backfill / flag-unknown route mentions (keep `fill-fields`). dev-flow: drop the `extract-entities` live smoke,
  `.progress.json` checkpoint and "~8.5 h/book" notes. model-eval: drop "qwen3:8b also does entity extraction".
- [ ] **Step 2: Verify** — `grep -rn "extract-entities\|reground\|backfill-entities\|flag-unknown" README.md docs/
  .claude/skills CLAUDE.md` finds nothing outside dated history notes; `pnpm lint:md:fix && pnpm lint:md` reports
  `0 error(s)`.
- [ ] **Step 3: Commit** `docs: remove legacy LLM extraction from README and skills`.

### Task 5: Live check (controller)

- [ ] **Step 1:** `docker compose -f docker-compose.yml up -d --build app`; `docker inspect` shows the container newer
  than the last commit; `/ready` is healthy; app log shows the migration applied.
- [ ] **Step 2:** Playwright: sign in as `test`/`test`; Review page lists items; Library opens a page; one chat answer
  comes back.
- [ ] **Step 3:** `POST /admin/books/{id}/extract-programmatic` (no `force`) on one book answers the already-extracted
  response; `git status books/canonical` is clean. (Needs the admin key: ask the owner to run it from the `.http`
  file if it is not available.)
- [ ] **Step 4:** Tick `tasks.md` 1.1–5.1 and commit.
