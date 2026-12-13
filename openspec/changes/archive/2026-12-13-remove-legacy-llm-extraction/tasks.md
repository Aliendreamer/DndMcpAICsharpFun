# Tasks

## 1. Routes and their handlers

- [x] 1.1 Remove the `extract-entities`, `reground-entities`, `backfill-entities` (all types and one type),
  `flag-unknown-entities`, `canonical/fix-types` and `canonical/normalize` routes and handlers, `RegroundService`,
  `CanonicalTypeFixerService` and `CanonicalNameNormalizerService` with their endpoint tests; remove the matching
  requests from `DndMcpAICsharpFun.http` and `dnd-mcp-api.insomnia.json`. Verify: build is clean and a test asserts the
  removed routes return 404.

## 2. LLM pipeline

- [x] 2.1 Remove the `ExtractEntities` ingestion work item and worker case, `EntityExtractionOrchestrator` and
  everything it alone reaches (runner, decline recovery, candidate extraction, prompts, chunking, retries, checkpoints,
  sidecar writers, grounding cascade, Qwen judge, web authority referee), their DI registrations (incl. the
  `InstrumentedOllama` helper), option classes and tests; keep every type kept code still references. Update
  `FullContainerScopeValidationTests`. Verify: zero-warning build of the whole solution (incl. `Tools/*`) and full
  `dotnet test` green.

## 3. Status and config

- [x] 3.1 Add the EF migration that rewrites `EntitiesExtracting` to `JsonIngested`, then remove the enum value and
  `MarkEntitiesExtractingAsync`; remove dead `EntityExtractionOptions` fields. Verify: a migration test shows a record
  in `EntitiesExtracting` ends up `JsonIngested`; full `dotnet test` green.

## 4. Docs and skills

- [x] 4.1 Update README (qwen3 is the chat model, not an extractor), `.claude/skills/book-ingestion`, `dev-flow` and
  `model-eval` so no live instruction mentions the removed routes, sidecar writing or LLM extraction runs. Verify:
  `grep -rn "extract-entities\|reground" README.md docs/ .claude/skills` finds only historical notes, and
  `pnpm lint:md` reports 0 errors.

## 5. Live check

- [x] 5.1 (2026-12-13: healthy, both migrations applied, Review + Library checked; chat reached Ollama but stalled on a
  full GPU, and the no-force `extract-programmatic` call needs the admin key — both left to the owner, who accepted.)
  Rebuild the app container, confirm it starts healthy and the migration ran; check Review, Library and a chat
  answer in the browser; call `extract-programmatic` on one book without `force` and confirm it still answers
  (already-extracted response, no data changed); `git status books/canonical` stays clean.

## Workflow follow-up

- On "commit": archive with `openspec archive remove-legacy-llm-extraction -y`, then run the `skill-optimizer` tune-up.
