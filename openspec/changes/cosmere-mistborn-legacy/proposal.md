# Mistborn Legacy

## Why

Step 3 of "all 17 Cosmere books" (owner, 2026-12-27): the last large adventure, 270 pages. It is an adventure, so only an admin sees it, as
the owner decided for the others. A trial with today's reader read it in 28 seconds: 1,153 entries, every line placed, 97 open questions.
About 60 of them are words printed on maps, and about 20 come from the appendix with the players' handouts.

## What Changes

- **The reader learns this book's maps.** Their place names give no entries, also where they stand in a coloured sign or on a map that is
  drawn as a picture of the whole page. A place name no longer takes the text that follows the map.
- **A handout keeps its title.** Its letter, note or table belongs to the title above it, not to the small line "chapter 1" under it.
- **A box that comes back in a chapter** ("Time Skip Connection") belongs to the section it stands in, so each can be told apart.
- **Mistborn Legacy is in the Library and in the search, for admins only.**
- **Four new questions for the evaluation.**

## Capabilities

### Modified Capabilities

- `cosmere-book-records`: maps, handouts and boxes that come back.

## Non-goals

- The files that come beside the book: GM tools, handouts, maps and tokens (step 4).
- Any change to who sees an adventure, or to the search: both work for this book as they are.
- Merging `cosmere` into `main`.

## Impact

- **Book extractor:** only `bookextractor/cosmere/`. The records of the 16 books already read stay the same.
- **App:** no code, no migration.
- **Books:** new files in `books/canonical/cosmere/`, encrypted; the book is added to the normal app after a backup of the database.
