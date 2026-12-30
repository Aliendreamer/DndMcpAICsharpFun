# Proposal

## Why

The audit of 2026-12-30 found places where Cosmere book words reach the logs, where one mistyped title shows an adventure to players,
where one database error empties a book until a restart, and a user purge list that misses three tables.

## What Changes

- A failed Cosmere reading, review save or review load logs only the kind of error, never its text or a record's id.
- A magazine title that would not be recognised is refused when the book is added.
- A book that could not be read because the database failed is read again at the next question.
- The three new Cosmere tables are classified in the user purge list.
- The API examples say what a Cosmere reading really writes.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `cosmere-book-records`: book words never reach a log; a magazine's adventure can't be uncovered by its title.
- `cosmere-search`: a passing failure doesn't empty a book.

## Impact

`CosmereCatalog`, `CosmereReview.razor`, `BookRegistrationService`, `UserPurgeService`, the book reader's job error,
`DndMcpAICsharpFun.http`, `dnd-mcp-api.insomnia.json`. No migration.
