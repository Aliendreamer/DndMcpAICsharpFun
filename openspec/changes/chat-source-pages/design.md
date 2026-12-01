# Design

## Context

- **Tool results already carry the page.** Every lookup the chat makes (`search_entities`, `get_entity`, `search_lore`,
  `search_dnd`, plus the app's own backstop and `ByApp` calls) returns JSON items with `sourceBook` (catalog key),
  `book` (title), `page` (printed page via `BookCatalog.PrintedPage`) and `name` or `title`. The per-turn
  `ChatTurnResult.ToolCalls` (`ToolCallTrace.Result`, unwrapped text) holds them all.
- **PDF page versus printed page.** The stored page is the PDF page; `BookCatalog` holds a `PageOffset` per book (16 of
  19 catalog books; the unacquired 2024 core books have none). PDF page = printed page + offset.
- **Page images already exist.** `/review` renders page images with `IBookExtractorClient.GetPageImageAsync(pdfPath,
  page)`, where `pdfPath` comes from the book's `IngestionRecord.FilePath` relative to `Ingestion:BooksPath`.
- **Chat state.** Chat history is `List<ChatMessage>` in `DndChatService`. Turns persist as `ChatTurn` rows
  (`Role`, `Content`) via `PersistAsync`. `Chat.razor` is `[Authorize]` (cookie auth). The only UI-side HTTP route
  today is `/logout` in `Extensions/AppExtensions.cs`.

## Goals / Non-Goals

**Goals:**

- Source links built from data the turn already has, at no cost to answer latency.
- Page images and the PDF served by book key only, to signed-in users.

**Non-Goals:**

- Adding sources to MCP tool output, the eval response or the eval score.
- Highlighting the entry on the page (provenance boxes); that stays a `/review` feature.

## Decisions

1. **The app picks the sources from the trace (owner-chosen).**
   - A static `ChatSources.Pick(answerText, toolCalls)` parses each successful tool result as a JSON array or object.
   - It keeps items with `sourceBook` and a non-null `page`, using `name ?? title` as the label name.
   - Name match: whole words, case-insensitive, normalised like `NamedEntityLookup.Normal`.
   - Fallback: the first three eligible items in trace order.
   - Results are de-duplicated by (book, page).
   - Alternatives rejected: citations written by the model (the 8B model invented pages before F6), and parsing page
     numbers out of the answer text (misses most answers).
2. **Stored shape.** `record ChatSource(string Book, int Page)`, holding the catalog key and the printed page.
   - The short label ("PHB"), the title and the PDF page are derived at render time from `BookCatalog`, so a corrected
     offset fixes old links too.
   - Persisted as `ChatTurn.Sources`, a nullable `jsonb` column, through a new EF migration. Only assistant turns set it.
   - In memory it travels on the assistant `ChatMessage.AdditionalProperties["sources"]`, so history loading and the
     live turn use the same path.
3. **Routes**, in a small `BookPagesEndpoints` mapped with `RequireAuthorization()` (cookie scheme), not under
   `/admin`:
   - `GET /books/{key}/pages/{page}/image` takes the printed page and returns the image bytes with the extractor's
     content type (PNG or JPEG) and `Cache-Control: private, max-age=86400`.
   - `GET /books/{key}/pdf` returns the file with `enableRangeProcessing: true`.
   - The client opens `/books/{key}/pdf#page=<pdf page>`; the `#page` fragment is handled by the browser's own viewer.
   - `IBookFileLocator` maps key to PDF path: the catalog entry, then the completed `IngestionRecord` whose
     `FivetoolsSourceKey` or `DisplayName` matches, then a path under `BooksPath`. A miss returns 404.
   - The page route converts printed to PDF page with the offset. A page below 1 is a 404. An extractor failure for a
     page past the end becomes a 404, not a 500.
   - The routes are safe from path tricks because they never accept a path. Alternative rejected: data URIs pushed over the
     Blazor circuit, as `/review` does. A new tab cannot open those, and they skip browser caching.
4. **UI.**
   - `Chat.razor` renders chips under assistant bubbles.
   - A `BookPagePanel.razor` component holds the current (book, printed page). It shows
     `<img src="/books/{key}/pages/{page}/image">`, previous and next buttons (previous disabled at page 1), close, and
     an `<a target="_blank" rel="noopener">` "Open book ↗".
   - `.chat-container` becomes a two-column grid while the panel is open, and only the panel body overflows.
   - On narrow screens the panel covers the chat until it is closed.

## Risks / Trade-offs

- [The answer names a common word that is also an entry ("Light")] → Accepted. One extra link is cheap; whole-word
  matching keeps it rare.
- [A book has no `PageOffset`] → Its results have `page = null` and get no link. That is the right behaviour until the
  offset is measured.
- [Page render takes about 1 s per image] → Browser caching through `Cache-Control`. There is no server cache in this
  change.
- [Serving whole copyrighted PDFs] → Signed-in users only, in a private single-user deployment, keyed by catalog key
  with no path input.

## Migration Plan

- An EF migration adds the nullable `Sources` column, applied at startup as usual. Existing rows stay null and show no
  links.
- Rollback: revert the commit. The extra column is harmless if left.
