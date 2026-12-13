# Proposal: Remove the legacy LLM extraction path

## Why

Every registered book now gets its entities from the programmatic extractor (`extract-programmatic`). The old qwen3
LLM extraction path and the repair routes built around its output are dead code. The admin area (next change) must not
show them, and nobody should keep maintaining them.

## What Changes

- **BREAKING** (admin API only): remove the routes `POST /admin/books/{id}/extract-entities`,
  `POST /admin/books/{id}/reground-entities`, `POST /admin/books/{id}/backfill-entities` (all types and one type),
  `POST /admin/books/{id}/flag-unknown-entities`, `POST /admin/canonical/fix-types` and
  `POST /admin/canonical/normalize`.
- Remove the LLM extraction pipeline: prompts, the Ollama extraction client, chunking, retries, checkpoints, the
  `.errors` / `.warnings` / `.declined` sidecar writers, decline recovery, the grounding cascade, the Qwen judge and the
  web authority referee.
- Remove `RegroundService`, the canonical type fixer and the canonical name normalizer services, the
  `ExtractEntities` ingestion work item, and the `EntitiesExtracting` book status. A migration moves any book still in
  that status back to a normal status first.
- Remove their tests, DI registrations, and the `Grounding` and `WebAuthorityReferee` config sections.
- Keep everything the programmatic path, Review, chat, 5etools fill, coverage and the CLI tools still use (canonical
  JSON read/write, name matching, the 5etools backfill services behind coverage and validation, apply-overrides,
  ingest-entities, project-structured, sync-related-lore, old-sidecar deletion).
- Update `DndMcpAICsharpFun.http`, `dnd-mcp-api.insomnia.json`, README and the affected skills.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

The requirements that describe the LLM path, its routes or its sidecars are removed (or trimmed) in each capability
whose spec holds them. The spec phase lists the exact set; candidates are `llm-extraction`,
`entity-extraction-pipeline`, `entity-grounding-cascade`, `automatic-decline-recovery`, `authoritative-allowlist`,
`extraction-authority-ladder`, `extraction-grounding-gate`, `extraction-vector-store-isolation`,
`canonical-type-fixer`, `canonical-name-normalizer`, `content-first-extraction`, `deterministic-type-resolution`,
`discriminated-union-extraction-decoding`, `extraction-disposition`, `extraction-cross-type-recovery`,
`fivetools-entity-backfill`, `ingestion-pipeline`, `backend-audit-hardening`, `deployment-infra` and
`programmatic-book-extraction`.

## Impact

- Code: `Features/Ingestion/EntityExtraction/` (most of it), `Features/Admin/` (books endpoints, reground, type fixer,
  normalizer), `Features/Ingestion/` queue and tracker, `Domain/IngestionStatus.cs`,
  `Extensions/ServiceCollectionExtensions.cs`, one EF migration.
- Tests: about 45 test files removed; queue, books-endpoint and DI tests trimmed.
- API: six admin routes gone; `.http` and Insomnia files updated.
- No change for chat, MCP tools, the Library, Review or the programmatic extractor.
- Out of scope: the SRD canonical file and the other unregistered books; the admin UI; the eval tab.
