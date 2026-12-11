# Proposal: chat formatting and entry cards

## Why

Chat answers arrive as Markdown but are shown as plain text, so players see `**` and `-` marks instead of bold words
and lists. Exact numbers also sit inside prose written by the AI. The owner wants the chat to look good and stat
blocks to come from the stored books (owner, 2026-12-11). This is part 2 of 3 of the UI redesign.

## What Changes

- Chat answers show headings, bold, lists and tables properly, in the app's own theme.
- A small **card** appears under an answer for each monster, spell or item it is about, three at most.
- The app picks and fills the cards from the stored book data. The AI does not choose them or write their numbers.
- Clicking a card opens the full entry in place. Its page link opens the book page beside the chat.
- Cards are saved with the answer and come back when the chat is reopened. Older answers get formatting, not cards.

## Capabilities

### New Capabilities

- `chat-answer-cards`: entry cards under a chat answer, chosen and filled by the app.

### Modified Capabilities

- `blazor-chat-ui`: assistant answers are shown as formatted text.

## Impact

- **UI:** `CompanionUI/Pages/Chat.razor`, a new card component, `wwwroot/app.css`.
- **Chat:** a card picker beside `ChatSources`; `DndChatService` and `ChatTurn` carry the picked entry ids.
- **Database:** one new nullable column on `ChatTurns` (additive migration).
- **Dependencies:** adds `Markdig`, a Markdown library.
- **Not affected:** the AI model, its instructions and tools, search, HTTP routes, MCP and the stored book data.
