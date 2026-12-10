# Book Library and Reader Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Let a signed-in user browse the 19 books and read their original pages inside the app.

**Architecture:** The Python extractor renders pages as screen-size JPEGs; the app serves them by PDF position on a new
signed-in route. A `Features/Library` module supplies the book list, chapters, entries, page counts and reading
positions to two Blazor Server pages. Page arithmetic lives in one pure class, `BookSpread`.

**Tech Stack:** .NET 11, Blazor Server, EF Core on PostgreSQL, FusionCache, FastAPI and PyMuPDF, xunit v3,
AwesomeAssertions, NSubstitute.

**Spec:** `openspec/changes/book-library-reader/` (`design.md` and `specs/`)

## Global Constraints

- Work on `main`. Commit each task by file name, never `git add -A`. Never run `git stash` or `git stash pop`.
- Never stage `Config/*`, `.vscode/*`, `.claude/*` or `.playwright-mcp/*`.
- All code reads and edits go through Serena, after its `initial_instructions`. Do not edit code with sed, python or
  Bash. Stop and report if a Serena call hangs for more than 2 minutes.
- Warnings are errors. New `.cs` files end without a trailing newline.
- Tests pass `TestContext.Current.CancellationToken` to every async call; assertions are AwesomeAssertions.
- Never read the clock directly: inject `TimeProvider`. Cache with FusionCache only. No new packages.
- The user id comes from the signed-in session, never from a URL or parameter.
- The browser window never scrolls. Colours, spacing and radii come from the tokens in `wwwroot/app.css`.
- Image sizes: `page` is 1,400 px wide, `cover` is 320 px wide, both JPEG quality 80. Rate limit `bookPages`: 240 a
  minute per user.
- `dotnet test` needs `--project DndMcpAICsharpFun.Tests`. Docker must be running for Postgres tests.

## Review Focus

1. Extractor service down: the Library and reader still open, and say "Page not available" where a page would be (Task 6).
2. A `?page=` value that is zero, negative, huge or not a number: the reader opens at the saved page or the cover (Task 6).
3. A saved page past the end of a replaced PDF: the reader opens at the last page (Task 3).
4. A failed position save: logged, and reading goes on (Task 6).
5. A malformed or missing 5etools or canonical file: that list is empty and the book still opens (Task 3).

---

### Task 1: Extractor page images at screen size

**Files:**

- Modify: `Tools/BookExtractor/bookextractor/reader.py`, `Tools/BookExtractor/bookextractor/service.py`
- Test: `Tools/BookExtractor/tests/test_service.py`

**Interfaces:**

- Produces: `GET /page-image?pdfPath=&page=&size=` where `size` is absent (PNG as today), `page` or `cover` (JPEG).
- Produces: `GET /page-count?pdfPath=` returning `{"pages": int}`.
- Produces: `BookReader.render_jpeg(self, page: int, size: str) -> bytes`, `BookReader.page_count(self) -> int`, and
  `JPEG_WIDTHS = {"page": 1400, "cover": 320}`.

- [ ] **Step 1: Write failing tests** in `test_service.py`, using the existing `client` fixture and its sample PDF
  (add `render_jpeg` and `page_count` to `FakeReader`, delegating to `BookReaderReal` as `render_png` does):
  - `test_page_image_jpeg_sizes`: `size=page` gives `image/jpeg` whose decoded width is 1400; `size=cover` gives 320.
  - `test_page_image_unknown_size`: `size=huge` gives 400.
  - `test_page_image_jpeg_out_of_range`: `size=page&page=9999` gives 400, and no file is left for that page.
  - `test_page_image_jpeg_cached`: after the first call, the file `<cache>/…/jpg/001-page.jpg` exists and a second
    call returns the same bytes.
  - `test_page_count`: returns the sample PDF's page count; a path outside the books folder gives 400.
- [ ] **Step 2: Run them.** `cd Tools/BookExtractor && .venv/bin/python -m pytest tests/test_service.py -q`.
  Expected: the new tests fail, the old ones pass.
- [ ] **Step 3: Implement.** Scale with `pymupdf.Matrix(z, z)` where `z = width / page.rect.width`, then
  `tobytes("jpeg", jpg_quality=80)`. Cache in a `jpg` folder beside `png_dir` with the existing `_atomic_write`.
  Leave `render_png` and the default response unchanged.
- [ ] **Step 4: Run the same command.** Expected: all pass.
- [ ] **Step 5: Commit** as `feat(extractor): screen-size JPEG pages and page count`.

### Task 2: Page image route

**Files:**

- Modify: `Features/Ingestion/Programmatic/BookExtractorClient.cs`, `Features/BookPages/BookPagesEndpoints.cs`,
  `Extensions/RateLimitExtensions.cs`, `DndMcpAICsharpFun.http`, `dnd-mcp-api.insomnia.json`
- Test: `DndMcpAICsharpFun.Tests/BookPages/BookPagesEndpointsTests.cs`,
  `DndMcpAICsharpFun.Tests/Programmatic/BookExtractorClientTests.cs`

**Interfaces:**

- Consumes: Task 1's `size` parameter and `/page-count`.
- Produces: on `IBookExtractorClient`, `Task<byte[]> GetPageJpegAsync(string pdfPath, int page, string size,
  CancellationToken ct)` and `Task<int> GetPageCountAsync(string pdfPath, CancellationToken ct)`.
- Produces: `GET /books/{key}/pdf-pages/{page:int}/image?size=page|cover`, `size` defaulting to `page`.

- [ ] **Step 1: Write failing tests.** Endpoint tests follow the existing file's fakes, with `bookPages` added to its
  limiter setup:
  - `PdfPage_ok`: `/books/PHB/pdf-pages/1/image?size=cover` is 200 `image/jpeg`, private, max-age 86400, and calls
    `GetPageJpegAsync("phb.pdf", 1, "cover", …)` once, so page 1 is not shifted by the book's offset.
  - `PdfPage_defaults_to_page_size`: no `size` calls with `"page"`.
  - `PdfPage_unknown_size_404`, `PdfPage_unknown_book_404`, `PdfPage_zero_404`, `PdfPage_extractor_failure_404`.
  - `PdfPage_not_signed_in_rejected`.
  - `PdfPage_has_its_own_limit`: with `global` permitting 1 and `bookPages` 1000, three page requests all succeed.
  - Client tests: the two methods call the exact URLs and read the result; a 400 throws `HttpRequestException`.
- [ ] **Step 2: Run** `dotnet test --project DndMcpAICsharpFun.Tests --filter "FullyQualifiedName~BookPages|FullyQualifiedName~BookExtractorClient"`.
  Expected: compile failure for the missing members.
- [ ] **Step 3: Implement.** The route mirrors `PageImage` without `BookCatalog.PdfPage`; share the try/catch rather
  than copying it. Add policy `bookPages` (sliding window, `RateLimit:BookPagesPerMinute`, default 240) beside
  `global`, with the same `PartitionKey`. Update every other `IBookExtractorClient` implementation found by
  `find_implementations`.
- [ ] **Step 4: Run the same command.** Expected: all pass.
- [ ] **Step 5: Update** `.http` and Insomnia with the new route; `dnd-mcp-api.insomnia.json` still parses.
- [ ] **Step 6: Commit** as `feat(books): page images by PDF position with their own rate limit`.

### Task 3: Library data and page arithmetic

**Files:**

- Create: `Features/Library/BookSpread.cs`, `Features/Library/BookLibrary.cs`, `Features/Library/LibraryExtensions.cs`
- Modify: `Features/Retrieval/BookCatalog.cs` (new `BookInfo` property `bool IsWorld = false`, true for ERLW, VRGR,
  EGW, SCC, GGR and SCAG), `Features/Ingestion/Entities/EntityIngestionOrchestrator.cs` only if
  `EntityIngestionOptions` cannot be injected as is, `Program.cs`,
  `DndMcpAICsharpFun.Tests` `FullContainerScopeValidationTests`
- Test: `DndMcpAICsharpFun.Tests/Library/BookSpreadTests.cs`, `DndMcpAICsharpFun.Tests/Library/BookLibraryTests.cs`

**Interfaces:**

- Consumes: `IBookExtractorClient.GetPageCountAsync`, `IBookFileLocator.FindPdfAsync`, `IIngestionTracker`,
  `EntityIdSlug.BookSlug(IngestionRecord)`, `EntityIngestionOptions` (canonical and 5etools folders).
- Produces:

```csharp
public enum LibraryGroup { Rules2024, Rules2014, Worlds }
public sealed record LibraryBook(string Key, string Title, LibraryGroup Group);
public sealed record BookChapter(string Name, int PdfPage);
public sealed record BookEntry(string Name, EntityType Type, int PdfPage);

public interface IBookLibrary
{
    Task<IReadOnlyList<LibraryBook>> ListAsync(CancellationToken ct);
    Task<LibraryBook?> FindAsync(string key, CancellationToken ct);
    Task<int?> PageCountAsync(string key, CancellationToken ct);   // null when the extractor cannot say
    Task<IReadOnlyList<BookChapter>> ChaptersAsync(string key, CancellationToken ct);
    Task<IReadOnlyList<BookEntry>> EntriesAsync(string key, CancellationToken ct); // accepted only, by name
}

public static class BookSpread
{
    public static IReadOnlyList<int> Pages(int pdfPage, int pageCount, int offset); // 1 or 2 PDF pages, left first
    public static int Turn(int pdfPage, int pageCount, int offset, int direction, bool single);
    public static int Clamp(int pdfPage, int pageCount); // into 1..pageCount
}
```

- `LibraryExtensions.AddBookLibrary(this IServiceCollection)` registers `IBookLibrary` (scoped) and a FusionCache named
  `library`, one hour. Failures and nulls are not cached.

Spread rule: page 1 (the cover) is always alone. Otherwise the left page is the one whose printed number
(`pdfPage - offset`) is even, as in a printed book. A partner that is the cover or past the end is left out.

- [ ] **Step 1: Write failing `BookSpreadTests`** as theories:
  - `Pages`: (1, 352, 1) is `[1]`; (2, 352, 1) is `[2]`; (249, 352, 1) and (250, 352, 1) are both `[249, 250]`, which
    print as 248 and 249; (352, 352, 1) is `[351, 352]`; (2, 10, 0) and (3, 10, 0) are `[2, 3]`; (10, 10, 0) is
    `[10]`; (3, 10, -1) and (4, 10, -1) are `[3, 4]`.
  - `Turn`: forward from 1 goes to 2 (offset 1); forward from 249 or 250 goes to 251; back from 251 goes to 249; back
    from 2 goes to 1; forward on the last spread and back on the cover do not move; with `single` the step is one page.
  - `Clamp`: -5 and 0 give 1; 9999 of 352 gives 352.
- [ ] **Step 2: Write failing `BookLibraryTests`** with a temporary folder and substitutes:
  - `List_groups_books`: PHB is Rules2014, XPHB is Rules2024, ERLW is Worlds; a book with no PDF is absent; order is
    catalog order.
  - `List_titles_match_citations`: PHB's title is "Player's Handbook".
  - `Find_is_null_for_unknown_or_unstored_book`.
  - `Chapters_shift_to_pdf_pages`: a `book-mm.json` with "Bestiary" at page 12 gives PdfPage 13; an item without a page
    is skipped; Roman-numeral or text pages are skipped.
  - `Chapters_empty_for_missing_or_malformed_file`.
  - `Entries_accepted_only`: from a canonical file with one Accepted and one NeedsReview entry, only the first, with its
    stored page unchanged.
  - `Entries_for_book_without_source_key`: EEPC reads `elemental-evil-player-s-companion.json`.
  - `Entries_empty_for_missing_or_malformed_file`.
  - `PageCount_null_when_extractor_fails_then_recovers`: the failure is not cached.
- [ ] **Step 3: Run** `dotnet test --project DndMcpAICsharpFun.Tests --filter "FullyQualifiedName~Library"`. Expected:
  compile failure.
- [ ] **Step 4: Implement.** Read canonical files with `System.Text.Json` into a small private record holding only name,
  type, page and disposition. Do not use `CanonicalJsonLoader`, which keeps whole files in memory. Reading an unknown
  `type` value skips that entry. Register in `Program.cs` and in `FullContainerScopeValidationTests`.
- [ ] **Step 5: Run the filter above plus `FullyQualifiedName~FullContainerScopeValidation`.** Expected: all pass.
- [ ] **Step 6: Commit** as `feat(library): book list, chapters, entries and page spreads`.

### Task 4: Reading positions

**Files:**

- Create: `Domain/BookReadingPosition.cs`, `Features/Library/ReadingPositionRepository.cs`, one EF migration
  `BookReadingPositions`
- Modify: `Infrastructure/Persistence/AppDbContext.cs`, `Features/Library/LibraryExtensions.cs`
- Test: `DndMcpAICsharpFun.Tests/Library/ReadingPositionRepositoryTests.cs`

**Interfaces:**

- Produces: entity `BookReadingPosition { long Id; long UserId; string BookKey; int PdfPage; DateTime UpdatedAt }`,
  unique on (UserId, BookKey), `BookKey` at most 20 characters, foreign key to `User` with cascade delete.
- Produces: `interface IReadingPositionRepository { Task<int?> GetAsync(long userId, string bookKey, CancellationToken
  ct); Task SaveAsync(long userId, string bookKey, int pdfPage, CancellationToken ct); }`, implemented by
  `ReadingPositionRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time)`.

- [ ] **Step 1: Write failing Postgres tests** in the style of `ChatRepositoryTests`, creating users first:
  `Get_is_null_before_any_save`; `Save_then_get`; `Saving_again_replaces` (one row remains, `UpdatedAt` from a
  `FakeTimeProvider`); `Users_do_not_share_positions`; `Two_saves_at_once_leave_one_row` (both tasks complete).
- [ ] **Step 2: Run** `dotnet test --project DndMcpAICsharpFun.Tests --filter "FullyQualifiedName~ReadingPosition"`.
  Expected: compile failure.
- [ ] **Step 3: Implement.** Save with one `INSERT … ON CONFLICT ("UserId", "BookKey") DO UPDATE` through
  `ExecuteSqlInterpolatedAsync`, so two tabs cannot collide.
- [ ] **Step 4: Add the migration** with `dotnet ef migrations add BookReadingPositions`. `Up` must only create the new
  table and its indexes, and the snapshot diff must be a pure insertion; stop and report otherwise.
- [ ] **Step 5: Run the tests.** Expected: all pass.
- [ ] **Step 6: Commit** as `feat(library): remember each user's page in a book`.

### Task 5: Sidebar icons and Library page

**Files:**

- Create: `CompanionUI/Components/Icon.razor`, `CompanionUI/Pages/Library/Library.razor`
- Modify: `CompanionUI/Layout/MainLayout.razor`, `wwwroot/app.css`

**Interfaces:**

- Consumes: `IBookLibrary.ListAsync`; the `pdf-pages` route with `size=cover`.
- Produces: `<Icon Name="…" />`, an inline 24x24 line SVG with `stroke="currentColor"`, `aria-hidden="true"` and class
  `icon`. An unknown name throws. Names: `chat`, `library`, `campaigns`, `heroes`, `dice`, `key`, `review`, `logout`,
  `left`, `right`, `zoom-in`, `zoom-out`, `contents`, `close`, `open`. Shapes copied from Lucide, with its ISC notice in
  a comment in the file.
- Produces: page `/library`; book links are `/library/{Key}`.

- [ ] **Step 1: Implement `Icon.razor`** and replace every emoji in `MainLayout.razor`. Add a Library link after Chat.
  Keep each link's text, order and destination.
- [ ] **Step 2: Implement `Library.razor`**: `[Authorize]`, `InteractiveServer`, `h1` "Library", then headings "2024
  rules", "2014 rules" and "Worlds", skipping an empty group. Each book is one link holding the cover (`loading="lazy"`,
  empty `alt`) and the title. A cover that fails to load leaves a plain card with the title. While loading, show
  "Loading..."; with no books, show "No books yet."
- [ ] **Step 3: Style it** under a `library-` prefix: covers in an auto-fill grid with a 2:3 box and `object-fit: cover`,
  a visible hover and focus state. Only `.main-content` scrolls. Mobile top bar still fits at 390 px.
- [ ] **Step 4: Check.** `dotnet build` gives 0 warnings; every class used in the new markup has a rule in `app.css`.
- [ ] **Step 5: Commit** as `feat(ui): library page and one icon set`.

### Task 6: Reader

**Files:**

- Create: `CompanionUI/Pages/Library/Reader.razor`, `CompanionUI/Pages/Library/ReaderContents.razor`,
  `Features/Library/ReaderStart.cs`
- Modify: `CompanionUI/Components/BookPagePanel.razor`, `wwwroot/app.js`, `wwwroot/app.css`
- Test: `DndMcpAICsharpFun.Tests/Library/ReaderStartTests.cs`

**Interfaces:**

- Consumes: `IBookLibrary`, `BookSpread`, `IReadingPositionRepository`, `BookCatalog.PdfPage` / `PrintedPage`, `Icon`.
- Produces: page `/library/{Key}` with optional `?page=N`, N a printed page.
- Produces: `static class ReaderStart { static int Page(string? requested, int? saved, int? pageCount, Func<int, int?>
  toPdfPage); }`. A valid requested page wins, then the saved page, then 1; saved is clamped to the count when known.
- Produces: in `app.js`, `bookReader.start(dotnetRef)` and `bookReader.stop()`. The script calls
  `TurnAsync(int direction, bool single)` on the component, where `single` is
  `matchMedia("(max-width: 820px)").matches`.

- [ ] **Step 1: Write failing `ReaderStartTests`** (PHB-like `toPdfPage`: n + 1; count 320): `"249"` gives 250; `null`
  with saved 120 gives 120; `"0"`, `"-3"`, `"abc"` and `"9999"` with saved 120 each give 120; nothing at all gives 1;
  saved 400 gives 320; an unknown count leaves saved 400 alone.
- [ ] **Step 2: Run** `dotnet test --project DndMcpAICsharpFun.Tests --filter "FullyQualifiedName~ReaderStart"`.
  Expected: compile failure. Implement `ReaderStart`, run again, all pass.
- [ ] **Step 3: Implement `Reader.razor`**, `[Authorize]` and `InteractiveServer` with prerendering off:
  - A toolbar: Contents, title, previous, page box, "of N", next, zoom out, zoom in. An unknown key shows "Book not
    found" and a link to the Library.
  - The current spread from `BookSpread.Pages`. Both images are rendered; below 820 px CSS hides the one that is not
    current. Hidden images preload the next spread. A failed image shows "Page not available" in its place.
  - Page box: shows the printed page (blank on front pages); Enter jumps; a number outside the book changes nothing and
    shows "That page is not in this book".
  - Zoom steps 100, 125, 150 and 200 percent, where 100 fits the page's height; a zoomed page scrolls inside the reader.
  - Save the position one second after the last turn and on leaving; log a failed save as a warning and continue.
  - If the page count is unknown, turning still works and "of N" is left out.
- [ ] **Step 4: Implement `ReaderContents.razor`**: chapters, a search box (matches any part of a name, ignoring case,
  at most 50 results, each with name and type), and "Nothing found". Chapters are hidden while searching and when there
  are none. Choosing one shows its page. Starts closed below 820 px, and closes there after choosing.
- [ ] **Step 5: Implement the script.** One `keydown` listener for the left and right arrows. It ignores events from
  `input`, `textarea`, `select` and editable elements, and those with Ctrl, Alt, Shift or Meta. `stop()` removes it;
  call it on dispose and ignore `JSDisconnectedException`. The toolbar's buttons use the same turn function.
- [ ] **Step 6: Add "Read in book"** to `BookPagePanel.razor`, linking to `/library/{Book}?page={_page}`.
- [ ] **Step 7: Style it** under a `bookreader-` prefix (the chat panel already uses `reader-`). Every button has an
  accessible name.
- [ ] **Step 8: Check.** Build with 0 warnings, then the non-persistence suite
  (`--filter "FullyQualifiedName!~Persistence"`). Every class has a rule.
- [ ] **Step 9: Commit** as `feat(ui): read books in the app`.

### Task 7: Live checks

Done by the controller, not a subagent.

- [ ] **Step 1:** Build, full test suite, `dotnet format --verify-no-changes --include <touched files>`, extractor
  tests, `pnpm lint:md`.
- [ ] **Step 2:** Rebuild both containers with `docker compose -f docker-compose.yml up -d --build book-extractor app`.
- [ ] **Step 3:** Screenshots of Library, Reader and Chat at 1280 and 390 px; check no sideways or window scrolling.
- [ ] **Step 4:** For all 19 books, open one chapter and one entry and confirm by eye that the page is right.
- [ ] **Step 5:** Check keys, buttons, page box, zoom, resume, "Read in book", and the reader with `book-extractor`
  stopped.
- [ ] **Step 6:** Security review of the route, rate limit and positions. Tick `tasks.md`.
