# A reader for Cosmere books

## Why

The app will handle more games than D&D, and the Cosmere RPG comes first (roadmap 68, part B1). Our book reader knows only
D&D: it takes any book it doesn't know for a 2014 D&D book, and it forgets fonts and drawings, which are exactly what a
Cosmere book is read by.

## What Changes

- **A book belongs to a game.** `GameSystem` (`Dnd`, `Cosmere`) is an enum, stored with every book and chosen when a book is
  added. Every book we have becomes `Dnd`.
- **The game picks the reader.** The D&D reader stays as it is. Cosmere gets a reader of its own, one for Stormlight and
  Mistborn.
- **The Cosmere reader gives clean text:** the right order, headings, sidebars, tables, and the action symbols as words.
- **The book checks itself.** There is no 5etools or other list for Cosmere, only the books. So the reader compares what a book
  says in one place with what it says in another.
- **It says what it could not read,** page by page, and never leaves something out silently.

## Capabilities

### New Capabilities

- `cosmere-book-reader`: how a page of a Cosmere book becomes clean, ordered text with its headings, tables and symbols.

### Modified Capabilities

- `book-administration`: a book has a game; what an admin can do with a Cosmere book.

## Non-goals

- Talents, powers, items and adversaries as entries of their own: that is one spec per book (B2 to B5).
- Cosmere books in the chat, the search or the Library, and the game of a campaign: that is A1.
- Adventures, handouts, maps, cards and art (B6).

## Impact

- **Database:** one migration: the column `GameSystem` on `IngestionRecords`, `Dnd` for every row there is.
- **Book extractor:** a new package for Cosmere; the service's job takes the game. Nothing in the D&D reader's result changes.
- **Books:** results go to `books/canonical/cosmere/` (encrypted in git like the others).
- **API:** the register route takes the game; `DndMcpAICsharpFun.http` and the Insomnia file follow.
