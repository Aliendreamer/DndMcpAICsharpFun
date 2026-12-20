# Tasks

## 1. App-wide render-all job

- [x] 1.1 Add render-all state to `BookJobTracker` (`TryStartRenderAll`/`ReportRenderAll`/`EndRenderAll`/`RenderAll`,
  each raising `Changed`); verify with `BookJobTrackerTests` (second start refused, report updates, end clears).
- [x] 1.2 `BookAdminService.RenderAllAsync` holds the job and starts a 30 s watch loop on `TimeProvider`; refuse a
  second start; end on not-running, on start failure and after 3 failed polls; verify with service tests using a fake
  extractor and `FakeTimeProvider`.
- [x] 1.3 `AdoptRunningRenderAllAsync`: when nothing is held and the extractor reports running, hold and watch it;
  verify with tests (running → held once even when called twice; not running/unreachable → nothing held).
- [x] 1.4 `AdminBooks.razor`: drop the page poll; button disabled and progress line from `Jobs.RenderAll`; call adopt
  on first load; verify with the page's bUnit/model tests and `dotnet build` (warnings as errors).

## 2. Progress numbers for long jobs

- [x] 2.1 Add `BookJobProgress` and the optional `IProgress<BookJobProgress>` parameter to
  `IProgrammaticExtractionRunner.RunAsync`; report pages after each status read; `ProgrammaticExtractionQueue` passes an
  adapter to `jobs.Report`; verify with runner tests (reports done/total from fake status) and queue test.
- [x] 2.2 Same for `IBlockIngestionOrchestrator.IngestBlocksAsync`: "reading PDF" note, then chunks per batch;
  `IngestionQueueWorker` passes the adapter; verify with orchestrator/worker tests.

## 3. Integration

- [x] 3.1 Full test suite green with Docker running (`dotnet test`), and a browser check on Admin ▸ Books: start
  Render all, open the page in a second tab, see progress and the disabled button in both.

## Workflow follow-up

- Update roadmap 13a in `.serena/memories/roadmap_later.md`.
- Archive with `openspec archive live-book-job-progress -y`, then run the skill-optimizer skill.

Progress notes: tasks 1.1–2.2 done (104c087d, b6461204, c562020b, 9aac4fb9, b9a23877, cf9bf3c2); final-review fixes
d69c02bf (Render all and a single-book Render pages refuse each other — the extractor runs one render job at a time;
extractor restart ends the run as failed; Polly timeout counted as a failed read). Full suite 6437/6437 with Docker.
3.1 browser check done 2026-12-20: two tabs both showed "Rendering pages: book 0 of 19 (…)", button disabled, row "Render pages" hidden; server poll 30 s after start; run ended (19 books, 5093 skipped, 0 failed). Adopt status reads seen on each page open.
