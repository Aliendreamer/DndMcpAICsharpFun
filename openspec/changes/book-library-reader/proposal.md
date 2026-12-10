# Proposal: book library and reader

## Why

The app holds 19 books, but a player can only reach a page through a source link under a chat answer. The owner wants
to open any book and read its original pages, in the app's own theme (owner, 2026-12-10). This is part 1 of 3 of the
UI redesign; part 2 is chat formatting and entry cards, part 3 is the remaining pages.

## What Changes

- New **Library** page: every registered book with its real cover, grouped as 2024 rules, 2014 rules and worlds.
- New **reader** inside the app: original scanned pages, two side by side on a wide screen and one on a narrow one,
  with zoom, next/previous buttons, arrow keys and a page-number box.
- The reader reopens a book at the page the player last read, on any device.
- **Contents panel** in the reader: chapters, plus a search over that book's entries (monsters, spells, items and the
  rest); clicking one jumps to its page.
- Page images are sent at screen size (about 0.6 MB instead of 2 to 9 MB), and the next pages load early.
- The chat's page panel gains a **Read in book** button that opens the reader at that page.
- The sidebar keeps its place and colours, gains a Library link, and swaps its emoji for one matching icon set.

## Capabilities

### New Capabilities

- `book-library`: browsing the registered books and reading their original pages in the app.

### Modified Capabilities

- `chat-source-pages`: the page panel beside the chat also offers "Read in book".
- `visual-design-system`: navigation icons come from one matching set that takes the theme's colours.

## Impact

- **UI:** new `CompanionUI/Pages/Library` pages; `MainLayout.razor`, `BookPagePanel.razor`, `wwwroot/app.css`,
  `wwwroot/app.js`.
- **HTTP:** one new signed-in route for a book's page image by position in the PDF, with its own rate limit;
  `DndMcpAICsharpFun.http` and `dnd-mcp-api.insomnia.json` updated with it.
- **Python `book-extractor`:** `/page-image` gains optional size and format parameters, plus a page-count route. Both
  containers need a rebuild.
- **Database:** one new table for reading positions (additive migration).
- **Dependencies:** none added.
- **Not affected:** extraction, search, chat answers and the stored book data.
