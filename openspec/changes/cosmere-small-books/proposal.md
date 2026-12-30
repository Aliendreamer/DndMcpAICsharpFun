# The six small Cosmere books

## Why

The four main books are read, searchable and answer in the chat. The owner wants all 17 Cosmere books in, one step at a time
(2026-12-27). This is step 1: Stormlight Starter Rules, Advanced Adversaries, Welcome to Roshar, Welcome to Scadrial and the two
Chasmfiend magazines. A trial with today's reader showed that the first four read well, that the Starter Rules repeat the Stormlight
Handbook almost whole (all but about 15 of 400 entries), and that the magazines are mostly interviews, art and advertising with a few game pages.

## What Changes

- **All six books are in the Library**, every page, with contents and search where the book has them.
- **The admin says which world a Cosmere book is about** when adding it: Stormlight, Mistborn or more than one. Until now the app took it from
  the title, which says nothing for these books.
- **The Starter Rules repeat nothing in the search.** Where the Stormlight Handbook has an entry of the same kind and name, only the
  Handbook's is found.
- **Of a magazine only the game pages become entries.** The rest is read for the Library only.
- **New questions for the evaluation**, two for each of the six books.

## Capabilities

### Modified Capabilities

- `book-administration`: the world of a Cosmere book.
- `cosmere-book-records`: magazines, and the reader's gaps in the small books.
- `cosmere-search`: a short book beside its full one.

## Non-goals

- Adventures, also the small one in the second magazine: its pages give no entries until the owner has decided who may see adventures
  (step 2). They can be read in the Library like every page.
- Handouts, ready-made characters, screens, maps, tokens and cards (step 4).
- Merging `cosmere` into `main`: when all books are done.

## Impact

- **Book extractor:** only `bookextractor/cosmere/`. The records of the four main books stay the same.
- **App:** one column on `IngestionRecords` with a migration, one field in "Register book" and in its route, the search's choice of
  entries. No new page.
- **Books:** new files in `books/canonical/cosmere/`, encrypted.
