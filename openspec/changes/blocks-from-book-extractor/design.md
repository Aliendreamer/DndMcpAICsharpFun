## Context

`BlockIngestionOrchestrator` gets blocks from `IPdfBlockExtractor` (`StructureBlockExtractor`), which turns an
`IPdfStructureConverter` result (`PdfStructureDocument`: items of type, text, page, level, optional table HTML) into
`PdfBlock`s and `section_header` headings. Today the converter is `MinerUPdfConverter` behind `PdfConversionDiskCache`.
The Python extractor service (`Tools/BookExtractor`, container `book-extractor`) runs one job at a time (`/jobs`,
409 while busy) and reports `pagesDone/pagesTotal`.

## Goals / Non-Goals

Goals: a second converter fed by the extractor, picked by a setting; an honest one-book comparison.
Non-goals: removing MinerU (step 2), new chunking, re-ingesting other books.

## Approaches (owner picked A)

- **A. Same shape, swap the source (picked).** The extractor emits MinerU-shaped items; one C# converter maps them.
  The comparison isolates the text source.
- B. The extractor emits finished chunks. Rejected: chunking would live in two places and the comparison would mix
  two changes.
- C. Drop prose chunks and rely on entity prose. Rejected: changes chat search everywhere.

## Decisions

1. **Job, not a sync call.** `POST /jobs` takes a `kind` (`entities` default, `blocks`). The blocks result is
   `{ "items": [ { "type": "section_header" | "text", "text", "page", "level"? } ] }` with 1-based pages.
   Reuses polling, progress and the one-job-at-a-time guard.
2. **Pieces.** Reading order from the existing page reader/layout; headings by the font-size levels the extractor
   already computes (`level` 1..n); a paragraph = consecutive lines of one block joined with hyphen repair; sidebars and
   margin notes become their own `text` items (prose search wants them, unlike entity extraction); table rows stay in reading
   order as lines of a `text` item (the extractor has no general table finder; found while planning). Running heads/page numbers are dropped (edge noise).
3. **No new cache.** The extractor keeps its own OCR page cache; the blocks pass itself is CPU-only and re-runs.
4. **Busy extractor.** If the extractor answers 409, block ingest fails with "The book extractor is busy; try again
   when its current job ends." (Claude's call; the job tracker already shows what runs.)
5. **Progress.** The converter reports `pagesDone/pagesTotal` through the existing block-ingest progress callback
   ("reading PDF (N/M pages)").
6. **Setting.** `Ingestion:BlockSource`, enum parsed once at startup; DI binds `IPdfStructureConverter` to the cached
   MinerU converter or the extractor converter. Default `MinerU`. Compose sets it explicitly for the test.

## Test plan (owner-facing)

1. Baseline: note Xanathar's current chunk count (2,138) and the latest reference eval (68/71).
2. Switch to `BookExtractor`, re-ingest Xanathar's text from Admin ▸ Books.
3. Compare: chunk count, pages with ≥1 chunk, five sections side by side (a rules section, a two-column section, a
   sidebar, a table, a spell list).
4. Warn the owner with timing, then run the reference eval; list every changed case.
5. Owner decides. If not accepted: switch back, re-ingest Xanathar's from the saved MinerU result.

## Risks

- Heading levels may differ from MinerU's, changing section/category mapping → caught by the side-by-side and the
  bookmark TOC (Xanathar's has bookmarks, so categories come from them).
- Tables as text may embed worse than MinerU's → visible in the table section comparison.
