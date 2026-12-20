## ADDED Requirements

### Requirement: The block source is chosen by a setting

The system SHALL bind `IPdfStructureConverter` from the setting `Ingestion:BlockSource`: `MinerU` (the cached MinerU
converter, the default) or `BookExtractor` (a converter that runs the book extractor's blocks job). An unknown value
MUST fail startup.

#### Scenario: Default stays on MinerU

- **WHEN** `Ingestion:BlockSource` is not set
- **THEN** block ingestion reads the saved MinerU result as before

#### Scenario: Book extractor selected

- **WHEN** `Ingestion:BlockSource` is `BookExtractor` and an admin ingests a book's text
- **THEN** the blocks come from the extractor's blocks job, and chunking, section mapping and embedding are unchanged

#### Scenario: Extractor busy

- **WHEN** the extractor is running another job
- **THEN** block ingestion fails with "The book extractor is busy; try again when its current job ends." and the
  book's existing chunks are unchanged

#### Scenario: Page progress

- **WHEN** the blocks job is running
- **THEN** Admin ▸ Books shows "reading PDF" with pages done of total

## REMOVED Requirements

### Requirement: Block extraction is performed by docling-serve

**Reason**: Stale. docling-serve was replaced by MinerU long ago; the source is now chosen by `Ingestion:BlockSource`.
**Migration**: See "The block source is chosen by a setting".
