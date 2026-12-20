# Blocks from the Book Extractor Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Prose chunks (`dnd_blocks`) can come from the Python book extractor instead of MinerU, chosen by a setting, so one book can be compared.

**Architecture:** The extractor gets a `blocks` job kind that returns MinerU-shaped items (heading with level, text, page). A new C# `BookExtractorStructureConverter : IPdfStructureConverter` runs that job; `Ingestion:BlockSource` picks it or the cached MinerU converter. Everything after `IPdfStructureConverter` (StructureBlockExtractor, chunking, TOC mapping, embedding) is unchanged.

**Tech Stack:** Python 3 / FastAPI / pytest (`Tools/BookExtractor`, run with `.venv/bin/pytest`), .NET 11, xunit v3, AwesomeAssertions, NSubstitute.

**Spec:** `openspec/changes/blocks-from-book-extractor/` (proposal.md, design.md, specs/block-extraction, specs/programmatic-book-extraction).

## Global Constraints

- Job request: `POST /jobs` body gains optional `kind`: `"entities"` (default, unchanged behaviour) or `"blocks"`.
- Blocks result: `{ "items": [ { "type": "section_header" | "text", "text": str, "page": int (1-based), "level": int | null } ] }`; `level` only on `section_header`.
- Blocks job reports `pagesDone/pagesTotal` and shares the one-job-at-a-time guard (409 `"a job is already running"`).
- Sidebars and margin notes stay as text; table rows stay as lines of a `text` item; running heads and page numbers are left out (`reading_order` already drops edge noise).
- Busy message, exact: `The book extractor is busy; try again when its current job ends.`
- Setting: `Ingestion:BlockSource`, enum `BlockSource { MinerU, BookExtractor }`, default `MinerU`; an unknown value fails startup.
- Progress note during the blocks job: `reading PDF` with `BookJobProgress(pagesDone, pagesTotal, "reading PDF")`.
- No HTTP route of the app changes (so `DndMcpAICsharpFun.http` / insomnia untouched). No GPU work in tasks 1–4.
- C# edits via Serena tools; NSubstitute setups on a method that gains an optional parameter need `Arg.Any` for it.

## Review Focus

1. A heading wrapped over two lines ("Cantrips for Sorcerers," / "Warlocks, and Wizards") must give ONE `section_header` with the joined title, not a header plus a text line — Task 1 test.
2. A page with no text lines (art page, blank) must give no items and no crash — Task 1 test.
3. Text under a heading that continues onto the next page must start a new `text` item on the new page (page numbers stay right for chunks) — Task 1 test.
4. Extractor answers 409 on submit → the busy message, and the book's existing chunks untouched (the orchestrator deletes old chunks only after extraction succeeds) — Task 3 test.
5. Extractor job `failed` → the job error surfaces as the block-ingest failure, not an empty document — Task 3 test.

---

### Task 1: Blocks builder (Python)

**Files:**
- Create: `Tools/BookExtractor/bookextractor/blocks.py`
- Test: `Tools/BookExtractor/tests/test_blocks.py`

**Interfaces:**
- Consumes: `reading_order(page)` and `join_hyphens(lines)` (`bookextractor/layout.py`), `read_sections(body, ctx)` and `Section` (`parsers/sections.py`), `book_context(slug, by_number)` and `classify_page` (`assemble.py`; use pages whose kind is `"rules"` or `"art"`, like `extract_book`).
- Produces: `build_blocks(pages: list[Page], book_slug: str) -> list[dict]` returning the items list of the Global Constraints shape, in page then reading order.

- [ ] **Step 1: Write the failing tests** in `tests/test_blocks.py` (build `Page`/`Line` fixtures the way `tests/test_sections.py` does):
  - `test_heading_then_text`: a page with a large title-case heading over body prose → `[{"type":"section_header","text":"<heading>","page":1,"level":1}, {"type":"text","text":"<prose joined with spaces>","page":1,"level":None}]`.
  - `test_wrapped_heading_is_one_header`: two-line heading → exactly one `section_header` whose text is both lines joined with a space.
  - `test_sub_heading_level`: a smaller heading under a larger one → levels 1 and 2.
  - `test_two_columns_in_order`: left-column text items come before right-column text items.
  - `test_text_breaks_at_page`: prose running from page 1 to page 2 → two `text` items, pages 1 and 2.
  - `test_empty_page_gives_nothing`: a page with no lines → `[]` and no exception.
  - `test_running_head_dropped`: a running head/page number at the page edge does not appear in any item text.
  - `test_hyphen_joined`: "trans-" / "mutation" across lines → "transmutation".

- [ ] **Step 2: Run** `cd Tools/BookExtractor && .venv/bin/pytest tests/test_blocks.py -q` — expected: FAIL (module missing).

- [ ] **Step 3: Implement `build_blocks`.** Per page in reading order (`join_hyphens(reading_order(page))`); headings and their levels from `read_sections(body, ctx)` over the whole book body (a chapter title, from `chapter_titles`, is level 1 and pushes section levels down by one if `read_sections` does not already count it — pin with the test); a heading's lines are the leading lines of its `Section.lines` that make up `Section.title`. Every other line is text: consecutive text lines on one page between headings form one `text` item, joined with single spaces. Do not filter sidebars or margin notes out.

- [ ] **Step 4: Run** `.venv/bin/pytest tests/test_blocks.py -q` then the whole suite `.venv/bin/pytest -q` — expected: all PASS.

- [ ] **Step 5: Commit** `git add Tools/BookExtractor/bookextractor/blocks.py Tools/BookExtractor/tests/test_blocks.py && git commit -m "feat(extractor): blocks builder for prose chunks"`

### Task 2: Blocks job kind (Python service)

**Files:**
- Modify: `Tools/BookExtractor/bookextractor/service.py` (`JobRequest`, `submit`, `run`)
- Test: `Tools/BookExtractor/tests/test_service.py`

**Interfaces:**
- Consumes: `build_blocks` (Task 1).
- Produces: `POST /jobs {"pdfPath", "bookSlug", "kind": "blocks"}` → `{"jobId"}`; `GET /jobs/{id}/result` → `{"items": [...]}`. `kind` unknown → 400 `unknown kind: <value>`.

- [ ] **Step 1: Write failing tests** in `test_service.py`, following its existing fakes for `BookReader`:
  - `test_blocks_job_returns_items`: submit with `kind: "blocks"`, wait for done, result has key `items` (list) and no `entities` key.
  - `test_default_kind_is_entities`: submit without `kind` → result has `entities` and `report` as today.
  - `test_unknown_kind_400`: `kind: "chunks"` → 400.
  - `test_blocks_job_respects_busy_guard`: a running entities job → blocks submit gets 409.
  - `test_blocks_job_reports_pages`: status shows `pagesDone`/`pagesTotal` from the reader's progress.

- [ ] **Step 2: Run** `.venv/bin/pytest tests/test_service.py -q` — expected: new tests FAIL.

- [ ] **Step 3: Implement.** `JobRequest.kind: str = "entities"`; validate in `submit`; in `run`, after `BookReader(...).read(progress)`, call `build_blocks(pages, slug)` for `blocks` and store `{"items": ...}`.

- [ ] **Step 4: Run** `.venv/bin/pytest -q` — expected: all PASS.

- [ ] **Step 5: Commit** `git add Tools/BookExtractor/bookextractor/service.py Tools/BookExtractor/tests/test_service.py && git commit -m "feat(extractor): blocks job kind"`

### Task 3: Extractor structure converter (C#)

**Files:**
- Modify: `Features/Ingestion/Programmatic/BookExtractorClient.cs` (and its interface `IBookExtractorClient`)
- Create: `Features/Ingestion/Pdf/BookExtractorStructureConverter.cs`
- Modify: `Features/Ingestion/Pdf/IPdfStructureConverter.cs`, `IPdfBlockExtractor.cs`, `StructureBlockExtractor.cs`, `PdfConversionDiskCache.cs`, `MinerUPdfConverter.cs`, `BlockIngestionOrchestrator.cs` (progress parameter pass-through only)
- Test: `DndMcpAICsharpFun.Tests/Ingestion/Pdf/BookExtractorStructureConverterTests.cs`

**Interfaces:**
- Consumes: Task 2's HTTP contract; `BookExtractorOptions` (`PollInterval`, `Timeout`); `IngestionOptions.BooksPath`; `BookJobProgress`.
- Produces:
  - `IBookExtractorClient.SubmitBlocksAsync(string pdfPath, CancellationToken ct) -> Task<string>` (sends `kind = "blocks"`, `bookSlug` = file name without extension; a 409 throws `BookExtractorBusyException`).
  - `IBookExtractorClient.GetBlocksResultAsync(string jobId, CancellationToken ct) -> Task<ExtractorBlocksResult>`; `record ExtractorBlocksResult(IReadOnlyList<ExtractorBlockItem> Items)`; `record ExtractorBlockItem(string Type, string Text, int Page, int? Level)`.
  - `IPdfStructureConverter.ConvertAsync(string filePath, CancellationToken ct = default, IProgress<BookJobProgress>? progress = null)`, and the same optional `progress` on `IPdfBlockExtractor.ExtractBlocksAsync`; the orchestrator passes its progress in (and stops reporting its own bare "reading PDF").
  - `BookExtractorStructureConverter(IBookExtractorClient, IOptions<BookExtractorOptions>, IOptions<IngestionOptions>, ILogger<...>)` → `PdfStructureDocument(Markdown: "", Items: items mapped 1:1 to PdfStructureItem(Type, Text, Page, Level))`.

- [ ] **Step 1: Write failing tests** (NSubstitute `IBookExtractorClient`, `FakeTimeProvider` or a zero `PollInterval`):
  - `Maps_items_in_order`: result items → `PdfStructureItem`s with same type/text/page/level, same order.
  - `Sends_path_relative_to_books`: `/books/x/xge.pdf` with `BooksPath=/books` → `SubmitBlocksAsync("x/xge.pdf", …)`.
  - `Reports_reading_pdf_progress`: status 12/300 → progress got `BookJobProgress(12, 300, "reading PDF")`.
  - `Busy_extractor_gives_busy_message`: submit throws `BookExtractorBusyException` → `InvalidOperationException` with message exactly `The book extractor is busy; try again when its current job ends.`
  - `Failed_job_surfaces_error`: status `failed` with error "boom" → exception message contains "boom".
  - `BookExtractorClient` test: 409 response → `BookExtractorBusyException` (use the existing client test's fake handler pattern).
  - Orchestrator test: when the block extractor throws, `DeleteBlocksByHashAsync` is not called (existing chunks untouched).

- [ ] **Step 2: Run** `dotnet test --project DndMcpAICsharpFun.Tests --filter "FullyQualifiedName~BookExtractorStructureConverter|FullyQualifiedName~BookExtractorClient|FullyQualifiedName~BlockIngestionOrchestrator"` — expected: FAIL (types missing).

- [ ] **Step 3: Implement** the client methods, the exception, the converter (poll like `ProgrammaticExtractionRunner.WaitForJobAsync`: same `PollInterval`/`Timeout`), and the optional `progress` parameter through the chain. Update existing NSubstitute setups for the new optional parameter.

- [ ] **Step 4: Run** the filter above, then the whole suite `dotnet test --project DndMcpAICsharpFun.Tests` (Docker running) — expected: all PASS, build with no warnings.

- [ ] **Step 5: Commit** the files above with `feat(ingestion): book extractor structure converter for blocks`.

### Task 4: Block source setting

**Files:**
- Modify: `Infrastructure/Ingestion/IngestionOptions.cs` (add `BlockSource BlockSource { get; set; } = BlockSource.MinerU;` and `enum BlockSource { MinerU, BookExtractor }` in the same namespace)
- Modify: `Extensions/ServiceCollectionExtensions.cs:218-229` (bind `IPdfStructureConverter` by the setting; MinerU branch stays wrapped in `PdfConversionDiskCache`; the extractor branch is not cached)
- Modify: `docker-compose.yml` (app environment list entry `- Ingestion__BlockSource=${DND_BLOCK_SOURCE:-MinerU}`, next to `Ingestion__BooksPath`)
- Test: `DndMcpAICsharpFun.Tests/Ingestion/BlockSourceRegistrationTests.cs`

**Interfaces:**
- Consumes: Task 3's converter.
- Produces: `Ingestion:BlockSource` selection.

- [ ] **Step 1: Write failing tests:** a `ServiceCollection` with in-memory config resolves `IPdfStructureConverter` as `PdfConversionDiskCache` when unset or `MinerU`, as `BookExtractorStructureConverter` when `BookExtractor`, and an unknown value (`"Docling"`) fails options validation / resolution.
- [ ] **Step 2: Run** `dotnet test --project DndMcpAICsharpFun.Tests --filter FullyQualifiedName~BlockSourceRegistration` — expected: FAIL.
- [ ] **Step 3: Implement** the enum, the factory registration and the compose line. Never read or edit `Config/appsettings*.json`.
- [ ] **Step 4: Run** the filter, then the whole suite — expected: all PASS.
- [ ] **Step 5: Commit** with `feat(ingestion): Ingestion:BlockSource picks MinerU or the book extractor`.

### Task 5: One-book comparison (controller, not a subagent)

- [ ] Record Xanathar's baseline: chunk count (2,138), pages with ≥1 chunk (Qdrant scroll on `dnd_blocks` by its file hash), and keep a JSON dump of its chunks in the scratchpad.
- [ ] Rebuild the book-extractor and app containers with `DND_BLOCK_SOURCE=BookExtractor`; re-ingest Xanathar's text from Admin ▸ Books (short GPU embedding — tell the owner first).
- [ ] Compare chunk count, page coverage, and five sections side by side (rules, two-column, sidebar, table, spell list); report to the owner.
- [ ] With the owner's OK on timing, run the reference eval (`model-eval` skill) and list every changed case against the 68/71 baseline.
- [ ] If not accepted: switch back to `MinerU`, re-ingest Xanathar's from the saved MinerU result.
