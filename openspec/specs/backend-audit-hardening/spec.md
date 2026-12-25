# backend-audit-hardening Specification

## Purpose
Backend safeguards found by an audit: unclear tables, book-list drift and double ingestion requests fail safely and visibly.

## Requirements

### Requirement: Ambiguous table resolution SHALL fail safe

When a resolver suffix lookup (`.table.<slug>` / `.table.<slug>-spells`) matches MORE than one `StructuredTables` row, the resolver SHALL return `needsReview` for that component instead of picking an arbitrary match.

#### Scenario: Cross-book same-slug tables

- **WHEN** two books both contain a table whose id ends with the resolver's suffix
- **THEN** the component resolves `needsReview` ("ambiguous"), never a silently-wrong book's data with `ok` confidence

### Requirement: Book-catalog drift SHALL fail loud

`BookCatalog` SHALL include every ingested official book, and the startup scope-health guard SHALL warn when `dnd_blocks` contains blocks whose `source_key` matches no catalog key.

#### Scenario: An ingested-but-unregistered book is detected

- **WHEN** blocks exist with a `source_key` absent from the catalog
- **THEN** startup logs a warning naming the count, instead of the book being silently invisible

### Requirement: Duplicate ingestion enqueues SHALL be rejected

The ingestion queue SHALL reject enqueueing a book that is already queued or in flight for the same kind of work; the endpoint that tried to enqueue it SHALL return 409.

#### Scenario: Double-submit of an ingestion job

- **WHEN** an ingestion job (for example `ingest-blocks` or `ingest-entities`) is requested for a book that already has the same job queued or running
- **THEN** the second request gets 409 and no duplicate job is enqueued
