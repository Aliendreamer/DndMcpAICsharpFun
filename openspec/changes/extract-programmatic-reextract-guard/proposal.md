# Proposal

## Why

Extraction is a one-time job per book: once a book has a canonical file, its entities have been reviewed (overrides,
approvals, declines). Nothing enforces that today — any call to `POST /admin/books/{id}/extract-programmatic` re-runs
extraction, churning the book's entities and possibly leaving overrides with no matching entity. All 19 current books
are reviewed, so they should be protected without a separate "frozen" flag.

## What Changes

- `POST /admin/books/{id}/extract-programmatic` refuses (409 Conflict) a book whose canonical file
  `books/canonical/<slug>.json` already exists, unless the request passes `?force=true`.
- With `force=true`, or for a book with no canonical file yet, the endpoint behaves as it does today.
- The check runs at request time, before the run is queued.
- `DndMcpAICsharpFun.http` and `dnd-mcp-api.insomnia.json` document the `force` parameter and the 409.

Non-goals: a persisted frozen flag, review-page changes, folding or deleting overrides files, the LLM
`extract-entities` path.

## Capabilities

### New Capabilities

### Modified Capabilities

- `programmatic-book-extraction`: adds a requirement that the run endpoint refuses re-extraction of a book that already
  has a canonical file unless forced.

## Impact

- `Features/Admin/BooksAdminEndpoints.cs` (`ExtractProgrammatic` handler)
- `DndMcpAICsharpFun.Tests/Programmatic/ExtractProgrammaticEndpointTests.cs`
- `DndMcpAICsharpFun.http`, `dnd-mcp-api.insomnia.json`
