# Live Book Job Progress Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Every Books page follows one server-held "Render all pages" run (no double start), and extract entities /
ingest text rows show progress numbers.

**Architecture:** `BookJobTracker` (singleton, raises `Changed`, which every Books page already listens to) gains one
app-wide render-all slot beside its per-book dictionary. `BookAdminService` holds that slot and runs a 30 s watch loop
on `TimeProvider` that outlives the page. The extraction runner and block orchestrator take an optional
`IProgress<BookJobProgress>`; their queue workers pass an adapter that calls `BookJobTracker.Report`.

**Tech Stack:** .NET 11, Blazor Server, xunit + AwesomeAssertions + NSubstitute, `FakeTimeProvider`.

**Spec:** `openspec/changes/live-book-job-progress/` — `proposal.md`, `design.md` (decisions 1–7),
`specs/book-administration/spec.md`.

## Global Constraints

- Render-all watch interval: **30 s** (`TimeSpan.FromSeconds(30)`). Single-book "Render pages" keeps its 2 s poll.
- Render-all ends after **3 consecutive** failed status reads (`HttpRequestException` or `TaskCanceledException`).
- Second start refused with the message `Rendering is already running.`
- Ingest text note before reading the PDF: `reading PDF` (exact text).
- No HTTP route contract changes (so `.http` / insomnia files stay untouched).
- Warnings are errors; logging via `[LoggerMessage]` partial methods, as the files already do.
- Never log job progress per tick at Information or above (Debug at most).
- Work on `main`, commit each task (end message with `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`).
- Docker must be running for the full suite (Postgres/Keycloak Testcontainers); `dotnet` needs
  `dangerouslyDisableSandbox` (git-crypt config).

## Review Focus

1. Two Books pages opening at once while an outside render runs → only one watch loop (`TryStartRenderAll` gates
   adopt) — test in Task 2.
2. Extractor goes away mid-run → slot ends after 3 failed reads, button re-enabled — test in Task 2.
3. Start call to the extractor throws → slot released, no stuck "running" — test in Task 2.
4. Render-all and a single-book "Render pages" at the same time → independent (different slots); the per-book
   dictionary is untouched by render-all — test in Task 1.
5. `IProgress` reports from a book with no held job (HTTP-started) → silently ignored (`Report` no-op) — test in Task 4.

---

### Task 1: Render-all slot in `BookJobTracker`

**Files:**
- Modify: `Features/Admin/Books/BookJobTracker.cs`
- Create test: `DndMcpAICsharpFun.Tests/Admin/BookJobTrackerRenderAllTests.cs` (no DB: build the tracker with an
  empty `ServiceCollection().BuildServiceProvider()` scope factory, `FakeTimeProvider`, `NullLogger`)

**Interfaces — Produces:**
- `public sealed record RenderAllState(DateTimeOffset StartedAt, int BooksDone, int BooksTotal, string? CurrentBook);`
- `public sealed record RenderAllOutcome(bool Ok, string Message, DateTimeOffset EndedAt);`
- `BookJobTracker`:
  - `RenderAllState? RenderAll { get; }`
  - `RenderAllOutcome? LastRenderAll { get; }`
  - `bool TryStartRenderAll()` — false when a slot is held; sets `StartedAt` from `time`, zeros otherwise
  - `void ReportRenderAll(int booksDone, int booksTotal, string? currentBook)` — no-op when not held
  - `void EndRenderAll(bool ok, string message)` — clears the slot, sets `LastRenderAll`; no-op when not held
  - each of the three raises `Changed` (via the existing `RaiseChanged`) only when it changed something; all under `_gate`

- [ ] **Step 1: Write failing tests**
  - `TryStartRenderAll_holds_once` — first `true`, second `false`; `RenderAll!.StartedAt` equals clock time.
  - `ReportRenderAll_updates_the_slot` — after start, `ReportRenderAll(2, 5, "phb.pdf")` → `RenderAll` is
    `(start, 2, 5, "phb.pdf")`.
  - `Report_and_End_without_a_slot_do_nothing` — `ReportRenderAll`/`EndRenderAll` on an empty tracker: `RenderAll`
    and `LastRenderAll` stay null, `Changed` not raised.
  - `EndRenderAll_clears_and_records_outcome` — `EndRenderAll(false, "lost")` → `RenderAll` null,
    `LastRenderAll` = `(false, "lost", clock time)`; then `TryStartRenderAll()` is `true` again.
  - `Each_change_raises_Changed` — count `Changed` across start, report, end = 3.
  - `RenderAll_slot_is_independent_of_book_jobs` — `TryStart(1, BookAction.RenderPages)` and `TryStartRenderAll()`
    both `true`; `Snapshot()` has only book 1.
- [ ] **Step 2: Run** `dotnet test --filter FullyQualifiedName~BookJobTrackerRenderAllTests` → FAIL (members missing)
- [ ] **Step 3: Implement** the members above in `BookJobTracker.cs` (records at file top next to `BookJobState`).
- [ ] **Step 4: Run** same filter → PASS
- [ ] **Step 5: Commit** `feat(books): app-wide render-all slot in BookJobTracker`

### Task 2: `BookAdminService` holds and watches render-all; adopt-on-open

**Files:**
- Modify: `Features/Admin/Books/BookAdminService.cs` (`RenderAllAsync`, new `AdoptRunningRenderAllAsync`, private
  watch loop, `RenderAllPollInterval = TimeSpan.FromSeconds(30)`, `MaxRenderAllPollFailures = 3`; remove
  `RenderStatusAsync` once Task 3 no longer calls it — do the removal in Task 3)
- Test: `DndMcpAICsharpFun.Tests/Admin/BookAdminServiceTests.cs` (reuse its `Book()`, `Render(...)`, `_clock`, `_jobs`)

**Interfaces:**
- Consumes: Task 1 members.
- Produces:
  - `Task<BookActionResult> RenderAllAsync(long actingUserId, CancellationToken ct = default)` (signature unchanged):
    inactive actor → refused as today; `!jobs.TryStartRenderAll()` → `(false, "Rendering is already running.")`;
    no PDFs → `EndRenderAll(false, msg)` + same message as today; start throws `HttpRequestException` →
    `EndRenderAll(false, msg)` + today's message; success → `ReportRenderAll` from the returned status, start the
    watch loop (`_ = WatchRenderAllAsync()`), return today's success message.
  - `Task AdoptRunningRenderAllAsync(CancellationToken ct = default)`: if `jobs.RenderAll` is not null → return;
    read status (unreachable → return silently); if `Running` and `jobs.TryStartRenderAll()` → report and start
    the watch loop.
  - private `Task WatchRenderAllAsync()`: loop with `Task.Delay(RenderAllPollInterval, time, CancellationToken.None)`;
    read status; on success reset failure count, `Running` → `ReportRenderAll`, else
    `EndRenderAll(status.Failed == 0, $"Rendered {status.Rendered}, skipped {status.Skipped}, failed {status.Failed}.")`
    and stop; on failure count++ and log Warning; at 3 → `EndRenderAll(false, "Lost contact with the book extractor; rendering may still be running.")`.
    Any unexpected exception → log Error and `EndRenderAll(false, "Watching the render failed.")` — the slot must
    never stay held.

- [ ] **Step 1: Write failing tests** (drive the loop like `RenderPages_polls_until_the_extractor_finishes_and_completes`:
  advance `_clock` by 30 s and `await Task.Delay(10, Ct)` until the condition holds, bounded to ~50 iterations)
  - `RenderAll_holds_the_slot_and_ends_when_the_extractor_finishes` — status sequence running(booksDone 1 of 2) then
    not running(rendered 7) → while running `_jobs.RenderAll!.BooksDone == 1`; finally `RenderAll` null,
    `LastRenderAll!.Ok` true, message contains `7`.
  - `RenderAll_polls_every_30_seconds` — after start, advancing 29 s triggers no `GetRenderPagesStatusAsync`;
    advancing 1 s more triggers exactly one.
  - `A_second_RenderAll_is_refused` — first start while extractor keeps running → second result
    `(false, "Rendering is already running.")`, `StartRenderPagesAsync` received once.
  - `RenderAll_start_failure_releases_the_slot` — start throws `HttpRequestException` → `Ok` false, `RenderAll` null.
  - `RenderAll_ends_after_three_failed_status_reads` — status throws `HttpRequestException` → after 3 polls
    `RenderAll` null, `LastRenderAll!.Ok` false; after 2 polls still held.
  - `Adopt_holds_and_watches_a_running_render` — nothing held, status running → `RenderAll` not null; calling
    adopt twice starts one loop (status reads per 30 s tick = 1).
  - `Adopt_does_nothing_when_idle_or_unreachable` — status not running → `RenderAll` null; status throws → null, no throw.
  - Keep `RenderAll_starts_one_job_for_every_book_with_a_pdf` passing.
- [ ] **Step 2: Run** `dotnet test --filter FullyQualifiedName~BookAdminServiceTests` → new tests FAIL
- [ ] **Step 3: Implement** as in Interfaces.
- [ ] **Step 4: Run** same filter → PASS
- [ ] **Step 5: Commit** `feat(books): server holds and watches Render all (30 s), refuses a second start`

### Task 3: Books page reads render-all from the tracker

**Files:**
- Modify: `CompanionUI/Pages/Admin/AdminBooks.razor`, `CompanionUI/Pages/Admin/BooksTabModel.cs`,
  `Features/Admin/Books/BookAdminService.cs` (delete `RenderStatusAsync` if unused)
- Test: `DndMcpAICsharpFun.Tests/Admin/BooksTabModelTests.cs`

**Interfaces:**
- Consumes: `Jobs.RenderAll`, `Jobs.LastRenderAll`, `Books.AdoptRunningRenderAllAsync()`.
- Produces: `public static string RenderAllText(RenderAllState s)` in `BooksTabModel` →
  `"Rendering pages: book {BooksDone} of {BooksTotal}"` + `" ({CurrentBook})"` when not blank; when
  `BooksTotal == 0` → `"Rendering pages..."`.

- [ ] **Step 1: Write failing tests** `RenderAllText_shows_book_progress` (`(t,2,5,"phb.pdf")` →
  `Rendering pages: book 2 of 5 (phb.pdf)`), `RenderAllText_without_current_book` (`(t,2,5,null)` →
  `Rendering pages: book 2 of 5`), `RenderAllText_before_first_report` (`(t,0,0,null)` → `Rendering pages...`).
- [ ] **Step 2: Run** `dotnet test --filter FullyQualifiedName~BooksTabModelTests` → FAIL
- [ ] **Step 3: Implement** `RenderAllText`; in the page: remove `_renderAllRunning`, `_renderStatus` and the
  while-loop; button `disabled="@(Jobs.RenderAll is not null || _loadError is not null)"`; progress line shown when
  `Jobs.RenderAll is { } ra` using `RenderAllText(ra)`; `RenderAllAsync` only calls the service and toasts the
  result. In `OnJobsChanged`, remember the previous `RenderAll`; when it goes from non-null to null and
  `LastRenderAll` is set, toast its message (Success/Error by `Ok`). After the first successful load, if
  `Jobs.RenderAll is null`, call `Books.AdoptRunningRenderAllAsync()` (wrap in try/catch → log Warning, no toast).
- [ ] **Step 4: Run** `dotnet build` (0 warnings) and the filter above → PASS
- [ ] **Step 5: Commit** `feat(books): every Books page follows Render all; page poll removed`

### Task 4: Progress numbers for extract entities

**Files:**
- Create: `Features/Ingestion/BookJobProgress.cs` — `public sealed record BookJobProgress(int Done, int Total, string? Note);`
- Create: `Features/Admin/Books/BookJobProgressReporter.cs` —
  `public sealed class BookJobProgressReporter(BookJobTracker jobs, int bookId) : IProgress<BookJobProgress>`
  whose `Report(p)` calls `jobs.Report(bookId, p.Done, p.Total, p.Note)` synchronously (do NOT use `Progress<T>`).
- Modify: `Features/Ingestion/Programmatic/ProgrammaticExtractionRunner.cs` (interface + `RunAsync` +
  `WaitForJobAsync`), `Features/Ingestion/Programmatic/ProgrammaticExtractionQueue.cs`
- Test: `DndMcpAICsharpFun.Tests/Programmatic/ProgrammaticExtractionRunnerTests.cs`, new
  `DndMcpAICsharpFun.Tests/Admin/BookJobProgressReporterTests.cs`

**Interfaces — Produces:**
- `Task<ProgrammaticRunResult> RunAsync(int bookId, CancellationToken ct, IProgress<BookJobProgress>? progress = null)`
  on `IProgrammaticExtractionRunner` and the class; `WaitForJobAsync` calls
  `progress?.Report(new(status.PagesDone, status.PagesTotal, null))` after every status read, including the final "done".
- Queue: `runner.RunAsync(bookId, stoppingToken, new BookJobProgressReporter(jobs, bookId))`.

- [ ] **Step 1: Write failing tests**
  - Runner: `Each_status_read_reports_pages` — status returns `running 1/2` then `done 2/2` (shorten the
    `PollInterval` as the existing timeout test does); a recording `IProgress` gets `(1,2,null)` then `(2,2,null)`.
  - Reporter: `Report_updates_a_held_job` — `TryStart(1, ExtractEntities)`, report `(3, 9, null)` →
    `Snapshot()[1]` has `Done 3, Total 9`. `Report_without_a_held_job_is_ignored` — no throw, `Snapshot()` empty.
- [ ] **Step 2: Run** `dotnet test --filter "FullyQualifiedName~ProgrammaticExtractionRunnerTests|FullyQualifiedName~BookJobProgressReporterTests"` → FAIL
- [ ] **Step 3: Implement** as above.
- [ ] **Step 4: Run** same filter → PASS; `dotnet build` 0 warnings
- [ ] **Step 5: Commit** `feat(books): extract entities reports pages done/total`

### Task 5: Progress numbers for ingest text (blocks)

**Files:**
- Modify: `Features/Ingestion/IBlockIngestionOrchestrator.cs`, `Features/Ingestion/BlockIngestionOrchestrator.cs`,
  `Features/Ingestion/IngestionQueueWorker.cs`
- Test: `DndMcpAICsharpFun.Tests/Ingestion/BlockIngestionOrchestratorTests.cs`

**Interfaces:**
- Consumes: `BookJobProgress`, `BookJobProgressReporter` (Task 4).
- Produces: `Task IngestBlocksAsync(int recordId, CancellationToken cancellationToken = default, IProgress<BookJobProgress>? progress = null)`.
  Report `(0, 0, "reading PDF")` immediately before `blockExtractor.ExtractBlocksAsync`, and
  `(i + batch.Count, chunks.Count, null)` right after each `UpsertBlocksAsync` (next to the existing `LogBatch`).
  Worker passes `new BookJobProgressReporter(jobs, item.BookId)` for `IngestBlocks` only.

- [ ] **Step 1: Write failing test** `IngestBlocksAsync_reports_reading_then_chunks` — reuse the
  `IngestBlocksAsync_NoBookmarks_UsesHeadingFallbackAndIngests` setup with a recording `IProgress`; first report is
  `(0, 0, "reading PDF")`, last report has `Done == Total` and `Total` equal to the chunk count upserted.
- [ ] **Step 2: Run** `dotnet test --filter FullyQualifiedName~BlockIngestionOrchestratorTests` → FAIL
- [ ] **Step 3: Implement** as above.
- [ ] **Step 4: Run** same filter → PASS; `dotnet build` 0 warnings
- [ ] **Step 5: Commit** `feat(books): ingest text reports reading PDF, then chunks embedded`

### Task 6: Integration check

- [ ] **Step 1:** Full suite with Docker running: `dotnet test` → all pass (report the count).
- [ ] **Step 2:** Rebuild/restart the app container and check in a browser on Admin ▸ Books: click "Render all
  pages", open the page in a second tab → both show `Rendering pages: book N of M (...)` and a disabled button;
  a second start through the service is refused. (The extractor must be up; if render-all would re-render 5,000
  cached pages, it skips them quickly — confirm with the owner before running.)
- [ ] **Step 3:** Tick `tasks.md` boxes, update roadmap 13a in `.serena/memories/roadmap_later.md`, commit
  `docs(roadmap): 13a live book job progress done`.
