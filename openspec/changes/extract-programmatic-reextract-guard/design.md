# Design

## Context

`ExtractProgrammatic` in `BooksAdminEndpoints` looks up the book, checks the allow-list, and enqueues on the
programmatic lane. The runner writes `Path.Combine(EntityIngestionOptions.CanonicalDirectory, slug + ".json")`. The
LLM `extract-entities` endpoint already refuses an existing canonical file unless `?force=true`.

## Goals / Non-Goals

**Goals:** enforce one-time extraction per book with an explicit escape hatch; fail fast with a clear 409.

**Non-Goals:** a persisted frozen flag or admin badge; changing the review page, overrides files, or `apply-overrides`.

## Decisions

- **"Frozen" = canonical file exists.** No database column or migration; every reviewed book already has the file, and
  a new book becomes protected after its first run. Alternative (a `Frozen` flag on `IngestionRecord`) rejected: adds a
  migration for no behaviour `force=true` does not already give.
- **Same path source as the runner.** The handler reads `IOptions<EntityIngestionOptions>.CanonicalDirectory` so the
  check and the write can never disagree.
- **Check order:** 404 (unknown book) → 400 (not on the allow-list) → 409 (canonical exists, no force) → enqueue
  (409 if already queued). Mirrors `extract-entities`' `force` wording.

## Risks / Trade-offs

- A deliberate re-run now needs `?force=true`; that is the intent.
- The check is not atomic with the run (the file could appear between check and run); harmless, since only a forced or
  first run can be queued and the lane is single-writer per book.
