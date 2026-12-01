# Proposal

## Why

The chat runs on a local 8B model, and a player has no quick way to check an answer against the book. The lookup results
already carry the book and the printed page of every entry the model read, so the app can show those pages under the
answer and open the printed page itself.

## What Changes

- Under each chat answer, the app shows source links ("📖 PHB p. 228"). The app picks them itself from that turn's lookup
  results, with no model call. It shows the entries whose name appears in the answer; when none is named, it shows the
  first three results.
- Sources are saved with the answer, so a reloaded conversation keeps its links. Older answers have no links.
- Clicking a link opens a reader panel beside the chat with the printed page as an image. The panel has previous and next
  page buttons, a close button and "Open book ↗". Only the panel scrolls, never the window.
- "Open book ↗" opens the book's PDF in a new browser tab at that page.
- Two new routes, for signed-in users only: one returns a page image, the other the book PDF. An unknown book or page
  returns 404.
- Non-goals: citations written by the model, an in-app whole-book reader, any change to answer text or the eval score.

## Capabilities

### New Capabilities

- `chat-source-pages`: source page links under chat answers, the page reader panel, and the signed-in page image and
  book PDF routes behind them.

### Modified Capabilities

None.

## Impact

- `Features/Chat`: picking sources from the tool trace, `ChatTurnResult`, saving sources with the assistant turn.
- `Domain/ChatTurn` plus an EF migration: a new nullable JSON column for sources.
- New signed-in endpoints (cookie auth, not the admin key). They use the book-extractor page image call that `/review`
  already uses, and the stored PDFs under `Ingestion:BooksPath`. `DndMcpAICsharpFun.http` and
  `dnd-mcp-api.insomnia.json` gain examples.
- `CompanionUI/Pages/Chat.razor`, a new reader panel component and CSS.
- The MCP tool output and the eval are unchanged.
