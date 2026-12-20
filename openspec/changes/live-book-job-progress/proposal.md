# Proposal

## Why

Roadmap 13a. On Admin ▸ Books, per-book jobs already update live, but the long ones (extract entities, ingest text (block ingest))
show "Running" with no numbers for minutes to hours, and "Render all pages" is watched only by the page that started
it: open the page again and the progress is gone and the button is enabled, so a second click restarts the whole run.

## What Changes

- "Render all pages" becomes one app-wide job the server holds and watches (extractor checked every 30 s). Every open
  Books page shows its progress and disables the button; a second start is refused while it runs. The page's own 2 s
  poll is removed.
- When a Books page opens and no render-all job is held, the server asks the extractor once; a render already running
  (started before a restart or through the HTTP route) is then held and watched the same way.
- Extract entities reports pages done / pages total on each status check it already makes.
- Ingest text (block ingest) reports "reading PDF" while the PDF is read, then chunks embedded / total after each batch.
- Not changed: entity ingest stays without numbers; jobs started through the `/admin/books` HTTP routes are still not
  shown as running; the single-book "Render pages" 2 s check stays; no HTTP route contract changes.

## Capabilities

### New Capabilities

(none)

### Modified Capabilities

- `book-administration`: "Render all pages" is an app-wide job every Books page follows and that cannot start twice;
  long book jobs (extract entities, ingest text (block ingest)) report progress numbers.

## Impact

- `Features/Admin/Books/BookJobTracker.cs` (app-wide render-all state), `BookAdminService.cs` (render-all start,
  30 s watch loop, adopt-on-open), `CompanionUI/Pages/Admin/AdminBooks.razor` (no page poll; state from the tracker).
- `Features/Ingestion/Programmatic/ProgrammaticExtractionRunner.cs` + `ProgrammaticExtractionQueue.cs`,
  `Features/Ingestion/BlockIngestionOrchestrator.cs` + `IngestionQueueWorker.cs` (progress callback).
- Tests in `DndMcpAICsharpFun.Tests/Admin` and the ingestion tests. One copy of the app only (state in memory), as today.
