# Tasks

## 1. Picking sources

- [ ] 1.1 Add `ChatSource(Book, Page)` and `ChatSources.Pick(answer, toolCalls)` in `Features/Chat`: parse successful
  tool results (array or object JSON), keep items with `sourceBook` and `page`, prefer whole-word name matches in the
  answer, else the first 3, de-duplicate by (book, page). Verify with unit tests: a named entry, the fallback to 3,
  null page skipped, a non-JSON or error result skipped, duplicates collapsed, an app-made (`ByApp`) call included.
- [ ] 1.2 `ChatTurnResult` gains `IReadOnlyList<ChatSource>? Sources`. `RunTurnAsync` fills it from the final answer
  text and trace; the book-question reply gets none. Verify with a `DndChatService` unit test.

## 2. Saving sources

- [ ] 2.1 Add `ChatTurn.Sources` (nullable jsonb) and an EF migration. The assistant `PersistAsync` saves the sources,
  and history load restores them onto `ChatMessage.AdditionalProperties["sources"]`. Verify with a Testcontainers
  repository test: save with sources, load, equal; an old row loads as null.

## 3. Page image and PDF routes

- [ ] 3.1 Add `IBookFileLocator` (catalog key to the completed ingestion record's PDF path under `BooksPath`, or null).
  Verify with unit tests: known key, unknown key, record not completed.
- [ ] 3.2 Map `GET /books/{key}/pages/{page}/image` and `GET /books/{key}/pdf` with `RequireAuthorization()`. Printed to
  PDF page via `BookCatalog` offset; 404 for an unknown book, a missing PDF, a page below 1, or an extractor failure.
  Add both to `DndMcpAICsharpFun.http` and `dnd-mcp-api.insomnia.json`. Verify with endpoint tests: an image is
  returned, 404 cases, and an unauthenticated request is rejected.

## 4. Chat UI

- [ ] 4.1 `Chat.razor`: chips under assistant bubbles ("📖 PHB p. 228", label from `BookCatalog`). Verify with a
  bUnit/razor test if the project has one, else the browser check in 5.2.
- [ ] 4.2 `BookPagePanel.razor` plus CSS: the page image, previous/next (previous disabled at page 1), close, and "Open
  book ↗" (`/books/{key}/pdf#page=<pdf page>`, new tab). Two-column layout while open, only the panel scrolls, the
  panel covers the chat on narrow screens. Verify in the browser check in 5.2.

## 5. Verification

- [ ] 5.1 Full test suite green (`dotnet test`).
- [ ] 5.2 Rebuild the app container, then in the browser (Playwright): ask "How does Counterspell work?", see a PHB
  link, open the panel, step to the next page, open the book tab, reload and see the link again, and check the window
  never scrolls.

## Workflow follow-up

- Archive with `openspec archive chat-source-pages -y`, then run the skill-optimizer finish step.
