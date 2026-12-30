# The Stormlight adventures

## Why

Step 2 of "all 17 Cosmere books" (owner, 2026-12-27): Stonewalkers, Bridge Nine, The First Step, The First Step Solo, Speak the Words
and Stormlight Scenarios. An adventure tells its story to whoever reads it, so the owner decided: only an admin sees one for now, in the
Library and in the chat. The same holds for the short adventure in the second Chasmfiend magazine, which everyone can read today. A trial
with today's reader read all six; its open questions are mostly words printed on maps.

## What Changes

- **The admin says whether a Cosmere book is an adventure** when adding it.
- **Only admins see an adventure.** For everyone else it is not in the Library, its pages can't be opened by a direct address, and the chat
  neither finds nor names it. "View as" shows what the viewed user sees.
- **The adventure pages of a magazine are hidden in the same way**; the rest of the magazine stays readable.
- **An adventure repeats no values in the search.** Weapons, armour, opponents and other entries with values give way to the main books'
  entry of the same kind and name. Its rules texts and tables stay, since they only share headings.
- **The reader learns the adventures:** no entries from words on maps, complete opponents, and Stonewalkers in seconds, not minutes.
- **New questions for the evaluation**, two for each adventure.

## Capabilities

### Modified Capabilities

- `book-administration`: whether a Cosmere book is an adventure.
- `book-library`: who sees an adventure.
- `cosmere-search`: who finds an adventure, and what it repeats.
- `cosmere-book-records`: maps and opponents in adventures.

## Non-goals

- The DM of a Cosmere campaign seeing an adventure: there are no Cosmere campaigns yet.
- Mistborn Legacy (step 3), and handouts, ready-made characters, screens, maps, tokens and cards (step 4).
- Using an adventure in the app's campaigns (stories, encounters).
- Merging `cosmere` into `main`: when all books are done.

## Impact

- **Book extractor:** only `bookextractor/cosmere/`. The records of the ten books already read stay the same.
- **App:** one column on `IngestionRecords` with a migration, one field in "Register book" and in its route, and a check in the Library, the
  page pictures and the Cosmere search. No new page.
- **Books:** new files in `books/canonical/cosmere/`, encrypted.
