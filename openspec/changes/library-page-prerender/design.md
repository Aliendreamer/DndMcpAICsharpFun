# Design: Library pages rendered once

## Intent

Make every Library page open instantly by drawing it once, ahead of time, and keeping the image forever.

## Goals

- One admin action renders every page of every registered book that is not cached yet; re-running it only does what is
  missing (idempotent, crash-resumable because each page is written atomically).
- A newly registered book is rendered automatically, once.
- Nothing runs on app or extractor start.
- Uncached pages requested by the reader render in parallel, not one after another.

## Non-goals

- Other image sizes or formats, or moving images out of the extractor cache.
- Any GPU use.

## Approaches

1. **Extractor-side job with a process pool (chosen).** The extractor already owns the PDF, the cache layout and
   pymupdf; a background job there renders straight into the cache. The app only starts it and reads its status.
2. App-side loop calling `/page-image` for every page: 5,000 HTTP round trips, still bound by the extractor's renderer,
   and the app would have to track progress itself. Rejected.
3. Render on every start (warm-up): owner said no work on each start. Rejected.

## Decisions

- Sizes: the reader's `page` JPEG (1400 px wide) for every page, and the `cover` JPEG for page 1. PNGs are not
  pre-rendered (only the OCR pipeline uses them).
- Concurrency: a process pool with workers = `RENDER_PROCESSES` env (default: CPU count − 2, at least 1), "spawn"
  context like the OCR pool; one render job at a time in the extractor; a second start while one runs returns the
  running job.
- Job status: books done/total, pages rendered/skipped/failed, current book, finished flag, last error per book.
- App: `POST /admin/books/render-pages` (all registered books), `POST /admin/books/{id}/render-pages` (one book),
  `GET /admin/books/render-pages/status`; all behind the admin key. Registering a book triggers the one-book job
  (fire-and-forget; a failure is logged, never fails registration).
- On-demand `/page-image`: rendering runs off the event loop so concurrent requests for different pages proceed in
  parallel (the route is already sync, so FastAPI's thread pool runs them; verify and keep the PDF hash cached).

## Left to the builder

- Exact JSON shape of the status, file layout of the new module, test structure.
