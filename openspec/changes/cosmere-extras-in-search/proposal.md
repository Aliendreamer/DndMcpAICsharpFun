# The extras in the search

## Why

Step 4 of "all 17 Cosmere books". Of the files that come beside the books, the owner chose on 2026-12-28 what goes into the search too: the
GM Rules Overview, the 12 ready-made heroes and the chapter summaries of the two GM tools. The other chosen files are in the Library already.

A trial with today's reader: the overview is read almost right. A hero falls apart into about five entries without a name, and a summary page
mixes its coloured labels and progress boxes into the sentences.

## What Changes

- **GM Rules Overview**, for everyone: three pages for people who know other d20 games. What the Handbook has under the same name is given
  from the Handbook.
- **Twelve ready-made heroes**, for everyone: one entry for each, with all values of the sheet, the talents, the equipment, the backstory and
  the advice for playing. Six from Bridge Nine, six from Speak the Words.
- **Chapter summaries**, for admins only: one entry for each chapter, nine of Mistborn Legacy and seven of Stonewalkers. The other pages of the
  two files repeat the adventures; they open in the Library and give no entries.
- **Five new questions for the evaluation**, which then has 73.

## Capabilities

### Modified Capabilities

- `cosmere-book-records`: hero sheets, summary pages, and the pages of a file that count.
- `cosmere-search`: the two new kinds, and a second short version beside the Handbook.

## Non-goals

- Making a hero of the app out of a ready-made one: the app has no Cosmere characters yet.
- Tokens, maps and cards: they come last, with a plan of their own.
- Merging `cosmere` into `main`.

## Impact

- **Book extractor:** only `bookextractor/cosmere/`. The records of the 17 books already read stay the same.
- **App:** the search and its tools; no migration and no new page.
- **Books:** new encrypted files in `books/canonical/cosmere/`; five files are added to the normal app after a backup of the database.
