## Why

Prose search (`dnd_blocks`) is filled only by MinerU, and the MinerU service left devinfra on 2026-12-19. The 19
registered books still re-ingest from their saved MinerU results, but a new book (roadmap 22/23) cannot get prose
chunks at all. The Python book extractor already reads every page (text layer or OCR), orders two columns, knows
headings by font size and finds sidebars and tables, so it can take MinerU's place. Roadmap 16, step 1: build the
extractor path and test it on one book. MinerU is removed in a later change, only after the owner accepts the test.

## What Changes

- The book extractor gets a **blocks** job: the book's pieces in reading order (heading with level, text, sidebar text, table rows as
  lines of text), each with its page, run through the existing `/jobs` pattern with page progress.
- A new `BookExtractorStructureConverter` implements `IPdfStructureConverter` from that output. Chunking, TOC mapping,
  embedding and search are unchanged.
- A setting `Ingestion:BlockSource` (`MinerU` | `BookExtractor`, default `MinerU`) picks the source. Rollback =
  switch back and re-ingest from the saved MinerU result.
- Test on Xanathar's Guide: re-ingest its text from the extractor, compare chunk count, page coverage and five
  sections side by side, and run the chat eval's reference set (baseline 68/71).

## Out of scope

- Removing MinerU, its options, the source setting and the 19 saved MinerU files (step 2, own change, after the owner's OK).
- Re-ingesting the other books. Their existing chunks stay.
- Any change to chunking, chat search or entity extraction.

## Capabilities

### New Capabilities

### Modified Capabilities

- `block-extraction`: the block source is chosen by a setting; the book extractor is a source.
- `programmatic-book-extraction`: the extractor service offers a blocks job.

## Impact

- `Tools/BookExtractor` (new job kind, blocks builder, tests).
- `Features/Ingestion/Pdf` (new converter, DI selection by setting), `Features/Ingestion/Programmatic/BookExtractorClient`.
- Config: `Ingestion:BlockSource` (no secrets). GPU: one embedding run for Xanathar's (~2,100 chunks) and one eval run.
