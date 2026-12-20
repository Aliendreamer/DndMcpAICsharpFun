## ADDED Requirements

### Requirement: Blocks come from the book extractor

The system SHALL bind `IPdfStructureConverter` to the converter that runs the book extractor's blocks job. There is no
MinerU converter, no conversion cache and no source setting.

#### Scenario: Ingest text uses the extractor

- **WHEN** an admin ingests a book's text
- **THEN** the blocks come from the extractor's blocks job, and chunking, section mapping and embedding are unchanged

#### Scenario: Extractor busy

- **WHEN** the extractor is running another job
- **THEN** block ingestion fails with "The book extractor is busy; try again when its current job ends." and the
  book's existing chunks are unchanged

#### Scenario: Page progress

- **WHEN** the blocks job is running
- **THEN** Admin ▸ Books shows "reading PDF" with pages done of total

#### Scenario: Existing chunks stay

- **WHEN** MinerU is removed
- **THEN** books ingested earlier keep their prose chunks until they are re-ingested

## REMOVED Requirements

### Requirement: Block extraction is performed by docling-serve

**Reason**: Stale. docling-serve was replaced by MinerU long ago; the source is now chosen by `Ingestion:BlockSource`.
**Migration**: See "The block source is chosen by a setting".
