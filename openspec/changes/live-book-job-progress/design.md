# Design

## Context

`BookJobTracker` (singleton) holds one running job per book and raises `Changed` on start, progress and end; every open
Books page subscribes and reloads its table, so per-book state is already live (in-process events on the Blazor
circuit — no hub needed, same as Admin ▸ Eval's `Eval.Changed`). Gaps (see proposal.md): render-all is a page-local
2 s poll, and the queue workers for extract entities and block ingest never call `Report`.

## Goals / Non-Goals

**Goals:** one server-side watcher per render-all run; render-all state readable by every page; numbers for the two
long queued jobs without the ingestion code knowing about the admin tracker.

**Non-Goals:** cross-instance state (one app copy, as everywhere else); progress for entity ingest; showing HTTP-started
per-book jobs as running.

## Decisions

1. **Render-all state lives in `BookJobTracker`, beside the per-book dictionary** — a single nullable
   `RenderAllState(StartedAt, BooksDone, BooksTotal, CurrentBook)` under the same lock, with `TryStartRenderAll`,
   `ReportRenderAll`, `EndRenderAll` and a `RenderAll` read. All three raise `Changed`. Alternative: a separate
   singleton — rejected, the page already listens to this tracker and one lock keeps "is anything running" coherent.
2. **The watch loop is a fire-and-forget task started by `BookAdminService`**, like single-book `RenderPagesAsync`'s
   poll that outlives the page. It polls `GetRenderPagesStatusAsync` every **30 s** (owner's call) using the injected
   `TimeProvider`, reports, and ends the state when the extractor says not running. Each poll failure is logged and
   counted; after 3 consecutive failures the state is ended with an error toast-able message so the button is never
   stuck disabled. It runs with `CancellationToken.None` (host shutdown simply drops the in-memory state).
3. **Second start** is refused by `TryStartRenderAll` returning false → `BookActionResult(false, "Rendering is already
   running.")`. The flag is set before the extractor call; if the start call fails the state is ended.
4. **Adopt-on-open**: `BookAdminService.AdoptRunningRenderAllAsync()` is called once from the page's first load when no
   state is held. It asks the extractor once; when it reports running, it takes the state with `TryStartRenderAll` (so
   two pages opening together adopt once) and starts the same watch loop. Extractor unreachable → nothing held, no
   error shown.
5. **Progress callback**: `IProgrammaticExtractionRunner.RunAsync` and `IBlockIngestionOrchestrator.IngestBlocksAsync`
   take an optional `IProgress<BookJobProgress>? progress = null` (`BookJobProgress(int Done, int Total, string?
   Note)` in the ingestion namespace). The queue workers pass a small adapter that calls `jobs.Report(bookId, ...)`.
   `Report` is a no-op when no job is held, so HTTP-started runs stay invisible as before. Alternative: inject
   `BookJobTracker` into the runner/orchestrator — rejected (ingestion would depend on admin). Use a synchronous
   `IProgress` implementation (not `Progress<T>`, which posts to a captured context) so reports land in order.
6. **Extract**: `WaitForJobAsync` reports `(PagesDone, PagesTotal, null)` after each status read, at the existing
   `PollInterval`. **Ingest text**: report `(0, 0, "reading PDF")` before `ExtractBlocksAsync`, then
   `(i + batch.Count, chunks.Count, null)` after each embed batch (the line already logged).
7. **Page**: the 2 s loop and `_renderAllRunning`/`_renderStatus` page fields go; the button's disabled state and the
   progress line come from `Jobs.RenderAll` on every render. `RenderAllAsync` on the page only starts and toasts.

## Risks / Trade-offs

- [A 30 s poll means the end shows up to 30 s late] → accepted by the owner; single-book render keeps its 2 s check.
- [Extractor restarts mid-run, status says not running] → the loop ends the state; the admin can start again.
- [App restarts mid-run] → state lost; adopt-on-open picks the run up again on the next Books page open.
- [Callback runs on the worker thread and triggers page reloads per batch] → reloads already coalesce
  (`_reloadAgain`); batches of 32 chunks and extractor polls are seconds apart.
