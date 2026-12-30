# The Stormlight Handbook as records

## Why

The reader (`cosmere-book-reader`, roadmap 68, part B1) gives clean text, but the app can't use text: a hero needs "the talent
Mighty, always active, of the Spy", not a paragraph. This is part B2: the whole rulebook as records. And as with the D&D books, a
person must be able to open the printed page beside what was read.

## What Changes

- **Records from the whole book.** Talents, paths, orders, surges, ancestries, cultures, skills, items, conditions, actions and so
  on get fields of their own. Every other section becomes a rule with its words, so no part of the book is missing.
- **By plain rules, as often as we like.** No language model. The same book gives the same records every time, and what a person
  corrected or approved stays through every new run.
- **The book checks itself.** What it prints twice is compared, and each difference becomes a question for a person.
- **The pages stay readable.** Cosmere books open in the Library's reader like the D&D books, with contents and a search by name.
- **Review beside the page.** An admin sees a record next to its printed page, corrects it or approves it.
- **Four mistakes of the reader are fixed** that would put records in the wrong place.

## Capabilities

### New Capabilities

- `cosmere-book-records`: which records a Cosmere rulebook gives, how they are checked, corrected and read again.

### Modified Capabilities

- `book-library`: Cosmere books are in the Library.
- `entity-verification-review`: an admin reviews Cosmere records beside the page.

## Non-goals

- Using the records: heroes (A2), dice and rests (A3), fights (A4), the game of a campaign (A1).
- Cosmere text in the search or the chat.
- What a talent does as numbers the app can calculate. The words are kept; A2 decides what it needs worked out.
- The other three books (B3 to B5). The Mistborn Handbook has the same build, so most of this should serve it too.
- Adversaries, beyond the one sample and the animal companions this book has.

## Impact

- **Book extractor:** a new step after the Cosmere reader. The D&D reader and its results do not change.
- **Books:** `<slug>.records.json` and `<slug>.overrides.json` in `books/canonical/cosmere/`, encrypted in git like the others.
- **App:** the Library, its reader and the Review page. No migration and no new table.
