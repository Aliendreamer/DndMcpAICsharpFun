# block-ingestion Specification

## Purpose
How a registered book's text blocks are embedded and stored for search without a language model.
## Requirements
### Requirement: A registered book can be ingested directly as embedded blocks
The system SHALL expose `POST /admin/books/{id}/ingest-blocks` that enqueues a no-LLM ingestion run for the given book. The handler SHALL return HTTP 202 with the record's URL on a successful enqueue, HTTP 404 if the record does not exist, and HTTP 409 if the record's status is `Processing`.

#### Scenario: Valid record is enqueued for block ingestion

- **WHEN** a `POST /admin/books/{id}/ingest-blocks` request is sent for an existing record whose status is not `Processing`
- **THEN** the system enqueues an `IngestionWorkItem` of type `IngestBlocks` for that record id and returns HTTP 202 with `Location: /admin/books/{id}`

#### Scenario: Unknown record returns 404

- **WHEN** the request specifies an id that does not correspond to any record
- **THEN** the system returns HTTP 404 without enqueuing work

#### Scenario: Already-processing record returns 409

- **WHEN** the targeted record's status is `Processing`
- **THEN** the system returns HTTP 409 without enqueuing work

### Requirement: Block ingestion is end-to-end without LLM extraction
The block-ingestion worker SHALL, for each book: read the PDF's bookmarks and build a `TocCategoryMap` via `BookmarkTocMapper`; when the bookmark tree is empty or absent, OR when the bookmark-derived `TocCategoryMap` places zero blocks (no block's `PageNumber` falls within any bookmark section), instead build a full-coverage `TocCategoryMap` from the block extractor's `section_header` items via `FullCoverageHeadingTocMapper` (see the `full-coverage-block-toc` capability) and rebuild the chunks from it. It SHALL then call the block extractor for the file, attach the resulting `(section_title, category, section_start, section_end)` metadata to each block based on its `PageNumber`, embed the block text via the existing `IEmbeddingService`, and upsert all resulting points into the blocks collection in Qdrant. The worker SHALL NOT call any LLM entity extractor and SHALL NOT write JSON intermediate files to disk.

#### Scenario: A bookmarked book is fully ingested

- **WHEN** block ingestion runs against a registered book whose PDF has bookmarks and whose bookmark TOC places at least one block
- **THEN** the bookmark path is used unchanged; every block whose page falls within a section is embedded and upserted; the record is marked `JsonIngested` with the total point count; no `*.json` files are created under `books/extracted/{id}`; and no calls are made to `ILlmEntityExtractor`

#### Scenario: A book without bookmarks falls back to a full-coverage heading TOC

- **WHEN** block ingestion runs against a book whose bookmark tree is empty or absent but whose conversion yields section-header items
- **THEN** the worker builds a full-coverage TOC from those headings, every prose block resolves to a section (nothing dropped), and the record is marked `JsonIngested` with the total point count

#### Scenario: A book whose bookmark pages are misaligned falls back to a full-coverage heading TOC

- **WHEN** block ingestion runs against a book whose PDF has bookmarks but whose bookmark-derived TOC places zero blocks (every block's `PageNumber` falls outside every bookmark section), and whose conversion yields section-header items
- **THEN** the worker rebuilds the chunks from a full-coverage heading TOC, logs a warning that the bookmark TOC matched zero blocks, every prose block resolves to a heading section, and the record is marked `JsonIngested` with the total point count

#### Scenario: A book with neither bookmarks nor prose fails with a clear error

- **WHEN** block ingestion runs against a book that produces no prose blocks at all (after the heading-fallback still yields zero embeddable chunks)
- **THEN** the worker marks the record `Failed` with an error message indicating no ingestable content was found, and writes nothing to Qdrant

#### Scenario: Blocks on pages outside any bookmark section are skipped

- **WHEN** a block's `PageNumber` is outside every section's `(StartPage, EndPage)` range AND the resulting chunk set is non-empty
- **THEN** the block SHALL be skipped (no Qdrant point produced), without failing the run

### Requirement: Each block produces one Qdrant point with section-aware payload
The block-ingestion worker SHALL upsert one point per non-skipped block. Each point's payload SHALL include at least: `text` (the block's text), `source_book`, `version`, `category`, `section_title`, `section_start`, `section_end`, `page_number`, `block_order`. The point id SHALL be a deterministic GUID derived from the file hash and a stable block index so re-runs overwrite without producing duplicates.

#### Scenario: Re-running block ingestion overwrites prior points for the same book

- **WHEN** block ingestion is invoked twice for the same record without changing the file
- **THEN** the second run upserts points with identical ids and the collection's point count for that file hash does not double

#### Scenario: Re-running with a changed file hash replaces old points

- **WHEN** block ingestion is invoked, completes, and is then invoked again after the underlying file has changed (different hash)
- **THEN** the worker first deletes points associated with the old hash and then upserts the new points

