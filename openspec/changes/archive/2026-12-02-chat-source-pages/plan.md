# Chat source pages: implementation plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or
> superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Under each chat answer, show links to the book pages it came from. Open the printed page in a panel beside
the chat, or the whole PDF in a new tab.

**Architecture:**
- After the answer, the app picks sources from the turn's tool trace (JSON results carry `sourceBook` and printed
  `page`).
- Sources are saved on the assistant `ChatTurn` (jsonb) and carried in memory on
  `ChatMessage.AdditionalProperties["sources"]`.
- Two cookie-auth routes serve a page image (via the book-extractor, as `/review` does) and the PDF.
- `Chat.razor` renders the chips and a `BookPagePanel` component.

**Tech Stack:** .NET 10, ASP.NET Core minimal APIs, Blazor Server, EF Core with Npgsql, xunit with FluentAssertions,
Testcontainers Postgres.

**Spec:** `openspec/changes/chat-source-pages/specs/chat-source-pages/spec.md` (with `design.md`, `proposal.md`)

## Global Constraints

- Link label: `📖 {short} p. {printed page}`. `{short}` is the catalog key (`PHB`, `MM`, `XGE`, …).
- Name match: whole words, case-insensitive, using `NamedEntityLookup.Normal` on both sides. If nothing is named, use
  the first 3 eligible results in trace order. De-duplicate by (book key, printed page).
- An eligible result has a `sourceBook` that `BookCatalog.ResolveKey` resolves and a non-null `page`. Prose results
  carry the display name ("PlayerHandbook 2014"), not the key, so always resolve to the key.
- Printed page to PDF page: `pdfPage = printed + offset`, where offset is the book's `BookCatalog` `PageOffset`. No
  offset means no link and a 404.
- Routes:
  - `GET /books/{key}/pages/{page}/image` takes the printed page.
  - `GET /books/{key}/pdf` returns the file with range processing on.
  - Both need a signed-in cookie user (`RequireAuthorization()`), are not under `/admin`, and never take a path.
  - An unknown key, a missing PDF, page < 1, a book with no offset, or an extractor failure each return 404.
  - Image responses carry `Cache-Control: private, max-age=86400`.
- The window never scrolls; only the panel body scrolls.
- Every touched route goes in `DndMcpAICsharpFun.http` and `dnd-mcp-api.insomnia.json` in the same commit.
- Warnings are errors. Commits go to main and end with `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.
- `git add` specific paths only; never Config/appsettings*, `.claude/loop.md` or `.claude/output-styles`. Never
  `git stash`.
- Code reads and edits go through Serena tools (call `initial_instructions` first). dotnet commands need the sandbox
  disabled (git-crypt).

## Review Focus

- An answer text in a different case or with punctuation ("counterspell," or "COUNTERSPELL") still matches the name.
  Pin this in Task 1.
- A tool result that is an MCP error, plain text ("No results found.") or a JSON object rather than an array (the
  `get_entity` shape) must not throw. Pin this in Task 1.
- A prose result whose `sourceBook` is a display name ("PlayerHandbook 2014") must link as `PHB`. Pin this in Task 1.
- Previous at printed page 1 must not request page 0 (button disabled). Next past the last page shows a "page not
  found" message in the panel, not a broken image. Pin this in Task 5 (`onerror` fallback).
- The book-question reply (ask which book) and the rate-limited reply have no sources and must not crash rendering.
  Pin this in Task 2.

---

### Task 1: Pick sources from the trace

**Files:**
- Create: `Features/Chat/ChatSources.cs`
- Test: `DndMcpAICsharpFun.Tests/Chat/ChatSourcesTests.cs`

**Interfaces:**
- Produces:
  - `public sealed record ChatSource(string Book, int Page);` holding the catalog key and printed page.
  - `public static class ChatSources`:
    - `IReadOnlyList<ChatSource> Pick(string answer, IReadOnlyList<ToolCallTrace> toolCalls)`
    - `string Label(ChatSource s)` returns `"📖 PHB p. 228"`.
    - `int? PdfPage(ChatSource s)` returns printed + offset, or null.
  - `BookCatalog` gains `public static int? PdfPage(string key, int printedPage)`, the inverse of `PrintedPage`.

- [x] **Step 1: Write the failing tests.** Build traces with
  `new ToolCallTrace("search_entities", "{}", json, null)`. Each item's JSON looks like
  `{"name":"Counterspell","sourceBook":"PHB","page":228}`.
  - `Named_entry_only`: results Counterspell (PHB 228) and Dispel Magic (PHB 234); the answer "Counterspell, when cast…"
    gives `[("PHB",228)]`.
  - `Case_and_punctuation`: the answer "COUNTERSPELL!" still matches.
  - `Fallback_first_three`: 5 results, none named, gives the first 3 in order.
  - `Null_page_skipped`: `"page":null` is excluded, and an unknown `sourceBook` "NOPE" is excluded.
  - `Display_name_resolves`: a `search_lore` item `{"title":"Cover","sourceBook":"PlayerHandbook 2014","page":196}` with
    the answer naming "cover" gives `("PHB",196)`.
  - `Object_result`: a `get_entity` object (not an array) is used.
  - `Junk_results_ignored`: a `Result` of "No results found.", a null `Result`, and a trace with `Error` set all give
    empty output and no throw.
  - `Duplicates_collapse`: the same (book, page) from two calls appears once.
  - `ByApp_included`: a trace with `ByApp: true` counts.
  - `Label_and_pdf_page`: `Label(("PHB",228))` is `"📖 PHB p. 228"`; `PdfPage(("PHB",228))` is 229; `PdfPage` for a
    key with no offset is null.
- [x] **Step 2: Run the tests.**
  `dotnet test DndMcpAICsharpFun.Tests --filter FullyQualifiedName~ChatSourcesTests` should fail to compile.
- [x] **Step 3: Implement** with `System.Text.Json` `JsonDocument`.
  - Read each item's `name ?? title` as the name.
  - Wrap each result's parsing in try/catch on `JsonException`.
  - Name match: `$" {Normal(answer)} ".Contains($" {Normal(name)} ")`, the same idiom as `DndMcpTools`.
- [x] **Step 4: Run the tests.** They should pass.
- [x] **Step 5: Commit** `feat(chat): pick source pages from the turn's tool results`.

### Task 2: The turn result carries sources

**Files:**
- Modify: `Features/Chat/ChatTurnTrace.cs` (`ChatTurnResult`), `Features/Chat/DndChatService.cs` (`RunTurnAsync`,
  `SendAsync`)
- Test: `DndMcpAICsharpFun.Tests/Chat/DndChatServiceTests.cs`

**Interfaces:**
- Consumes: `ChatSources.Pick` (Task 1).
- Produces:
  - `ChatTurnResult` gains a trailing `IReadOnlyList<ChatSource>? Sources = null`.
  - `public const string SourcesKey = "sources";` on `ChatSources`.
  - The assistant `ChatMessage` added to `History` holds `AdditionalProperties[ChatSources.SourcesKey]` =
    `IReadOnlyList<ChatSource>`, set only when the list is non-empty.
  - Helper `public static IReadOnlyList<ChatSource> Of(ChatMessage m)` on `ChatSources` returns an empty list when the
    key is absent.

- [x] **Step 1: Write the failing tests** using the existing `DndChatServiceTests` fakes.
  - `Answer_with_tool_results_has_sources`: a fake tool result for Counterspell PHB 228 and an answer naming it give
    `turn.Sources` = `[("PHB",228)]`, and the last `History` message's `ChatSources.Of` is equal.
  - `Book_question_has_no_sources`: the ask-which-book path gives `Sources` null or empty, and `Of` is empty.
- [x] **Step 2: Run them.** They should fail.
- [x] **Step 3: Implement.** Compute `Pick(text, toolCalls)` where `RunTurnAsync` builds its final `ChatTurnResult`.
  In `SendAsync`, attach it to the assistant message before `History.Add`, and pass it to `PersistAsync` (Task 3 adds
  that parameter; here pass nothing).
- [x] **Step 4: Run** `--filter FullyQualifiedName~DndChatServiceTests`. It should pass.
- [x] **Step 5: Commit** `feat(chat): answers carry their source pages`.

### Task 3: Save and reload sources

**Files:**
- Modify: `Domain/ChatTurn.cs`, `Infrastructure/Persistence/AppDbContext.cs` (if the JSON column needs config),
  `Features/Chat/DndChatService.cs` (`PersistAsync`, `LoadHistoryAsync`)
- Create: a migration `Migrations/<timestamp>_AddChatTurnSources.cs` via
  `dotnet ef migrations add AddChatTurnSources`
- Test: `DndMcpAICsharpFun.Tests/Chat/ChatRepositoryTests.cs`

**Interfaces:**
- Consumes: `ChatSource`, `ChatSources.SourcesKey` (Tasks 1–2).
- Produces:
  - `ChatTurn.Sources`: `List<ChatSource>?`, mapped as `jsonb`, nullable, in the same style as
    `HeroSnapshot.CharacterSheet`.
  - `PersistAsync(string role, string content, IReadOnlyList<ChatSource>? sources = null)`.

- [x] **Step 1: Write the failing tests** (Postgres Testcontainers, existing fixture).
  - `Sources_round_trip`: add an assistant turn with `[("PHB",228),("XGE",85)]`; `GetHistoryAsync` returns the same
    list in order.
  - `Old_turn_has_null_sources`: a turn added without sources loads with `Sources == null`.
- [x] **Step 2: Run them.** They should fail.
- [x] **Step 3: Implement.**
  - Add the property and the migration.
  - `PersistAsync` stores the sources, null when empty.
  - `LoadHistoryAsync` puts non-empty `t.Sources` onto the assistant `ChatMessage.AdditionalProperties`.
  - `SendAsync` passes the sources from Task 2.
- [x] **Step 4: Run** `--filter "FullyQualifiedName~ChatRepositoryTests|FullyQualifiedName~DndChatServiceTests"`. It
  should pass. Add a `DndChatServiceTests` case `LoadHistory_restores_sources` if the fakes allow it.
- [x] **Step 5: Commit** `feat(chat): save source pages with the answer`.

### Task 4: Page image and PDF routes

**Files:**
- Create: `Features/BookPages/BookFileLocator.cs`, `Features/BookPages/BookPagesEndpoints.cs`
- Modify: `Program.cs` (map before `MapDndEndpoints`), DI registration in the existing `ServiceCollectionExtensions`,
  `DndMcpAICsharpFun.http`, `dnd-mcp-api.insomnia.json`
- Test: `DndMcpAICsharpFun.Tests/BookPages/BookFileLocatorTests.cs`,
  `DndMcpAICsharpFun.Tests/BookPages/BookPagesEndpointsTests.cs`

**Interfaces:**
- Consumes: `BookCatalog.PdfPage` (Task 1), `IIngestionTracker.GetAllAsync`, `IOptions<IngestionOptions>.BooksPath`,
  `IBookExtractorClient.GetPageImageAsync(string pdfPath, int page, CancellationToken)`.
- Produces:
  - `public interface IBookFileLocator { Task<string?> FindPdfAsync(string key, CancellationToken ct); }` returns the
    absolute path of an existing file, or null. `BookFileLocator` implements it as a singleton.
  - `internal static WebApplication MapBookPagesEndpoints(this WebApplication app)`.

- [x] **Step 1: Write the failing locator tests** with a fake tracker and a temp dir.
  - `Known_key_by_fivetools_key`: a record with `FivetoolsSourceKey="PHB"`, a status not `Failed`/`Duplicate`, and an
    existing file returns that path.
  - `Known_key_by_display_name`: a record with `DisplayName="PlayerHandbook 2014"` and no key returns the path.
  - `Unknown_key_null`: "NOPE" returns null.
  - `Failed_record_null`: the only record is `Failed`, so null.
  - `Missing_file_null`: the record exists but the file does not, so null.
- [x] **Step 2: Write the failing endpoint tests** in the `BooksAdminEndpointsTests` style: `WebApplication` with
  `UseTestServer`, plus a test auth scheme that signs in when the header `X-Test-User` is present.
  - `Image_ok`: signed in, PHB page 228; the fake extractor gets pdf page 229 and returns PNG bytes. The response is
    200, `image/png`, with the Cache-Control header.
  - `Image_unknown_book_404` and `Image_page_zero_404`.
  - `Image_extractor_failure_404`: the fake throws `HttpRequestException`.
  - `Pdf_ok`: 200, `application/pdf`, the body equals the file.
  - `Pdf_unknown_404`.
  - `Not_signed_in_rejected`: no header gives 401 or a redirect, never 200.
- [x] **Step 3: Run them.** They should fail.
- [x] **Step 4: Implement.**
  - Locator: match by `string.Equals(record.FivetoolsSourceKey, key, OrdinalIgnoreCase)` or
    `BookCatalog.ResolveKey(record.DisplayName) == key`. Prefer the newest `CreatedAt`.
  - Endpoints: `Results.File(bytes, mime)` with the mime sniffed like `EntityReviewService` (JPEG magic, else PNG), and
    `Results.File(path, "application/pdf", enableRangeProcessing: true)`.
  - Apply `.RequireAuthorization().RequireRateLimiting("global")` to both routes.
  - Add `.http` and insomnia examples (cookie auth; note that a browser session is needed).
- [x] **Step 5: Run** `--filter FullyQualifiedName~BookPages`. It should pass.
- [x] **Step 6: Commit** `feat(books): signed-in page image and PDF routes`.

### Task 5: Chips and reader panel

**Files:**
- Create: `CompanionUI/Components/BookPagePanel.razor` (put it beside the other shared components, under the
  folder's existing naming)
- Modify: `CompanionUI/Pages/Chat.razor`, `wwwroot/app.css`

**Interfaces:**
- Consumes: `ChatSources.Of(msg)`, `ChatSources.Label`, `ChatSources.PdfPage`, `BookCatalog.Title`.
- Produces: `BookPagePanel` with parameters `string Book`, `int Page` and `EventCallback OnClose`.
  - It holds its own current page; previous is disabled when the page is 1.
  - The header reads `{BookCatalog.Title(Book)} · p. {page}`.
  - Image: `<img src="/books/{Book}/pages/{page}/image">`. An `@onerror` handler sets a "Page not found" message.
  - "Open book ↗": `<a href="/books/{Book}/pdf#page={PdfPage}" target="_blank" rel="noopener">`.

- [x] **Step 1: Implement the chips.** Under each assistant bubble with non-empty `ChatSources.Of(msg)`, add
  `<div class="source-chips">` with one `<button class="source-chip">` per source. Clicking one sets
  `_openSource = s`.
- [x] **Step 2: Implement `BookPagePanel` and the layout.** While `_openSource` is set, `.chat-container` gets the class
  `with-reader`: a two-column grid, chat on the left, panel on the right.
  - The panel is `display:flex; flex-direction:column; min-height:0`, and only `.reader-body` has `overflow:auto`.
  - Below 900px width the panel is absolutely positioned over the chat.
  - The page never gains a window scrollbar.
  - Clicking another chip while open switches the panel to that source.
- [x] **Step 3: Build.** `dotnet build` passes with 0 warnings. Run `dotnet test --filter FullyQualifiedName~Chat`; it
  should pass.
- [x] **Step 4: Commit** `feat(ui): source page chips and book reader panel in chat`.

### Task 6: Verify (controller)

- [x] **Step 1:** Run the full `dotnet test`; it should be green. Known flaky suites (ExtractProgrammatic, Fivetools,
  IngestEntities, BooksAdmin) are re-run alone before being blamed.
- [x] **Step 2:** `docker compose -f docker-compose.yml up -d --build app` with the sandbox disabled. Wait for health.
- [x] **Step 3:** In Playwright, sign in as `test` and ask "How does Counterspell work?".
  - A `📖 PHB p. …` chip shows, and clicking it opens the panel with the image.
  - "Next" moves to the next page, and "Open book" opens a new tab at `/books/PHB/pdf#page=…`.
  - After a reload the chip is still there.
  - `document.documentElement.scrollHeight <= innerHeight` holds.
- [x] **Step 4:** Tick `tasks.md`, then commit `chore: chat-source-pages verified; tasks done`.
