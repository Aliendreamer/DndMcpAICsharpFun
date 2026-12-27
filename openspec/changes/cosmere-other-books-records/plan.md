# The other three Cosmere books: implementation plan

> **For agentic workers:** REQUIRED SUB-SKILL: superpowers:subagent-driven-development. One agent builds tasks 1 to 4 in order (they
> share files); the coordinator does task 5. Steps use checkboxes.

**Goal:** The records of the Stormlight World Guide, the Mistborn Handbook and the Mistborn World Guide are right or ask.

**Architecture:** The rules in `bookextractor/cosmere/records/` grow; the shape of the results stays. Every group of rules is run over
the kept pages of all four books and compared with the results before it.

**Tech stack:** Python 3.12, PyMuPDF, pytest (`Tools/BookExtractor`). No C# change is planned.

**Spec:** `proposal.md`, `design.md`, `specs/` in this folder. Branch: `cosmere`.

## Global constraints

- No sentence, table or picture of a Cosmere book in code, tests, commit messages, reports or logs. Tests use made-up names and text.
  Headings and labels that a rule must know ("Immunities", "ERA 2") are allowed.
- "A line the reader does not know SHALL be a question"; nothing is guessed or filled in from elsewhere.
- No language model, network, clock or random value. Same reading, same bytes.
- `bookextractor/cosmere` imports nothing of the D&D reader, and nothing outside `cosmere/` changes.
- Rules go by layout and printed labels, never by a list of this book's metals, places or monsters.
- Labels, kinds and reasons are enums or constants (`model.py`, or the module's own `Heading` and `Column`).
- The Stormlight Handbook's 2,007 records stay the same, except for differences named in the report with their rule.

## Review focus

1. A stat block over two pages or with a sidebar in its column: no line of another block gets in (task 1).
2. A star in a block without a sentence about stars: it asks (task 1).
3. An era mark inside a sentence or a heading that is about the era itself ("Era 1 Cultural Expertises"): the words stay (task 2).
4. A requirement with "or" and "and" together: alternatives stay inside their own part (task 2).
5. A name with an apostrophe, a made-up word or one letter is not called broken when the text uses it (task 4).

## Task 1: Stat blocks

**Files:** `records/stat_blocks.py`, `records/model.py`; tests in `tests/test_cosmere_records.py`.

**Produces:** fields `immunities: list[str]`, `surgeSkills: list[str]`, `metallicArtSkills: list[str]`,
`opportunities: list[{"name", "text"}]`, `reducedWithoutArmor: list[str]` (attribute names in lower case).

- [ ] Tests, seen failing first:
  - "Immunities: A, B" gives `["A", "B"]`. "Surge Skills: X +11 (4 ranks)" gives `["X +11 (4 ranks)"]`. A comma inside brackets does
    not part a list: "Metallic Art Skills: X +11 (5 ranks; M, N)" is one entry.
  - An attribute `4*` in a block whose text has "marked with an asterisk" gives 4 and its name in `reducedWithoutArmor`; without that
    sentence it gives 4 and a `complete` question.
  - "Some Feature (4 Charges). Text" opens a feature with that whole name.
  - "Opportunities and Complications" opens `opportunities`; its entries are "Opportunity" and "Complication", the sentence before them
    stays in the text only.
  - A block printed without a box, as loose blocks (name, kind line, attribute table, lines), gives the same record as a boxed one, and
    no `table` or `rule` record beside it. It ends at the next heading that is not one of a stat block's own headings.
- [ ] Find why printed page 213 of the Stormlight World Guide (PDF 217) is not read as one box, and fix it there if the cause is in
  the reading; otherwise use the loose form above. `p246.4` of that book must get its record.
- [ ] Run all four books. In the two world guides no question "is in no field" and none "opens no entry" is left. Commit.

## Task 2: The Mistborn Handbook's fields

**Files:** `records/build.py`, `records/talents.py`, `records/trees.py`, `records/items.py`, `records/model.py`; the same test file.

**Produces:** `era: int` on any record; prerequisites keep their shape, with `{"anyOf": [{"skill", "rank"}, …]}` as an entry of `skills`.

- [ ] Tests, seen failing first:
  - A name "Some Thing Era 2" (also "E ra 2", also "ERA 1" as the first line of the text) gives the clean name and `era: 2` or `1`; the
    id has no era. "Era 1 Cultural Expertises", "End of Era 1" and a sentence with "Era 2" stay as they are. A table's row and a price
    cell with the mark give the row's record its `era`.
  - A talent without a prerequisite that no tree shows raises no question. With one, it still asks.
  - A tree's box without an activation symbol is matched to its talent.
  - "Athletics 2+ or Thievery 2+" gives one `anyOf`; "A 1+; B 2+ or C 2+" gives one skill and one `anyOf`. The tree and the talent
    compare equal when both say it.
  - "you have no other X or Y" and "your X talent's powers …" go into `other`, without a question.
  - "Deduction +1" and "Leadership 1+: Name" ask.
  - A table row with only its first cell filled is a group: the rows after it get `group`, and it makes no record.
- [ ] The tier and level questions of the level table: read it as the Stormlight Handbook's is read.
- [ ] Run all four books, explain each question that is left in the Mistborn Handbook, commit.

## Task 3: Charts, titles and the index

**Files:** `cosmere/reading.py` or `headings.py` (titles), new `records/charts.py`, `records/glossary.py`, `records/sections.py`,
`records/model.py` (`Kind.CHART_ENTRY = "chart-entry"`, `LeftOut.CHART = "chart"`); both test files.

- [ ] Tests, seen failing first:
  - Two halves of one title that meet at the edge between facing pages, at the same height and size, give one heading for both pages.
  - A tile (name, a slanted line, sentences) in a grid under a group heading gives a `chart-entry` with the fields `group`, `title`
    (the slanted line) and the sentences as text; its place is the chart's title and its group. A lone letter from the symbol font is
    dropped with a named reason.
  - A page of names and drawings without a sentence is left out as `chart`.
  - Under a stat block index or an index of terms, "some name: 47, 107" is a `term` with `pages: [47, 107]`; the letters are no
    records. A term that stands on none of its pages is a `glossary` question.
  - Pronunciation tables without a title of their own are named by their appendix and the first column's group, and don't ask.
- [ ] Look at every chart with sentences (Mistborn World Guide, printed 12 to 19) as a picture and compare each tile. Commit.

**Kind on the pages of the app:** find where `CompanionUI` and `Features` list the kinds. If a list must know the new kind, add it with
its label and run that area's tests; otherwise change nothing.

## Task 4: Broken names

**Files:** new `records/names.py`, called at the end of `build_records`; the records test file.

**Interface:** `check(book: Book) -> None` asks with `Check.NAME`.

- [ ] Tests, seen failing first: a name whose first or last word is only the end or the beginning of a longer word of the book, and
  stands nowhere alone in running text, asks; so does a rule's name that starts in lower case. "Alm" used in a sentence, "Ki", a word
  with an apostrophe, and glossary terms in lower case do not ask.
- [ ] Run all four books and look at every name it finds. Real cuts are fixed at their cause. No more than ten false alarms in all
  four books together; if there are more, stop and report the number and the kinds. Commit.

## Task 5: The real books (coordinator)

- [ ] D&D fingerprints: 0 changed. All four books twice: the same bytes. Stormlight Handbook: every difference explained, and its
  corrections and approvals still hold through `RecordOverlay`.
- [ ] A fresh reviewer compares at least 40 records of each book with the pages. Fix what it finds.
- [ ] The app reads the books in the second copy; approvals and corrections are entered on the Review page.
- [ ] `questions.json`: 40 questions, each checked against its page by a second reader. Encrypted.
- [ ] Results into `books/canonical/cosmere/`, checked as ciphertext in git; the `book-ingestion` skill, `design.md`, the roadmap.
