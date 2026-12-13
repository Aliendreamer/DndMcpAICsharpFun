# Proposal: Library pages rendered once

## Why

The Library reader draws each page image from the PDF the first time anyone opens it (0.5–1 s a page, one after
another in the book extractor). Only 105 of about 5,000 pages are cached, so reading a book is slow. The owner wants the
work done ONE time and reused forever, with no work on each app start.

## What Changes

- The book extractor gets a background job that renders every missing page image (reader size, plus the cover) of a PDF
  into its existing cache, using a process pool, and reports progress.
- Admin endpoints start the job for one book or all registered books and show its status.
- Registering a new book starts the job for that book automatically.
- On-demand rendering of an uncached page no longer serialises behind other renders.

## Impact

- Tools/BookExtractor (service + reader), Features/BookPages / admin book endpoints, IBookExtractorClient,
  DndMcpAICsharpFun.http, dnd-mcp-api.insomnia.json.
- CPU only (no GPU). About 2.5 GB of JPEGs in the `book_extractor_cache` volume.
