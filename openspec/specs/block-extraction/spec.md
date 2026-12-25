# block-extraction Specification

## Purpose
How a book's pages become ordered text blocks that can be searched.

## Requirements

### Requirement: IPdfBlockExtractor produces ordered text blocks per page
The system SHALL provide an `IPdfBlockExtractor` whose `ExtractBlocksAsync(filePath)` returns the prose blocks and the headings of a PDF, read by the book extractor. Each `PdfBlock` SHALL carry `Text`, `PageNumber` (1-based) and `Order` (reading order within the page, 0-based).

#### Scenario: Empty blocks are left out

- **WHEN** a block's text is empty after trimming
- **THEN** it is not in the result

#### Scenario: Each block carries its source page number

- **WHEN** blocks are returned for a 100-page PDF
- **THEN** the `PageNumber` of each block is the 1-based page it was read from, and `Order` rises within a page starting at 0

### Requirement: PdfBlock is a value record
The `PdfBlock` type SHALL be a `sealed record` with the fields `string Text`, `int PageNumber`, `int Order`.

#### Scenario: Two blocks with identical fields are equal

- **WHEN** two `PdfBlock` instances are constructed with the same `Text`, `PageNumber` and `Order`
- **THEN** they compare equal under `record` value equality

### Requirement: Blocks come from the book extractor

The system SHALL bind `IPdfStructureConverter` to the converter that runs the book extractor's blocks job. It is the only
converter: there is no conversion cache and no source setting.

#### Scenario: Ingest text uses the extractor

- **WHEN** an admin ingests a book's text
- **THEN** the blocks come from the extractor's blocks job, and chunking, section mapping and embedding are unchanged

#### Scenario: Extractor busy

- **WHEN** the extractor is running another job
- **THEN** block ingestion waits its turn, and Admin ▸ Books shows "waiting for the book reader"

#### Scenario: Extractor stays busy

- **WHEN** the extractor is still busy after `BookExtractor:Timeout`
- **THEN** block ingestion fails with "The book extractor is busy; try again when its current job ends." and the
  book's existing chunks are unchanged

#### Scenario: Page progress

- **WHEN** the blocks job is running
- **THEN** Admin ▸ Books shows "reading PDF" with pages done of total
