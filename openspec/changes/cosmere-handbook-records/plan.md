# Cosmere handbook records: implementation plan

> **For agentic workers:** REQUIRED SUB-SKILL: superpowers:subagent-driven-development. Part A (Python) and part B (C#) are built side
> by side by one agent each and meet at "The contract". Steps use checkboxes.

**Goal:** Reading the Stormlight Handbook gives checked records of the whole rulebook, and its pages can be read and reviewed in the app.

**Architecture:** A pure Python step turns the Cosmere reader's blocks into records and is part of the "reading" job. The app writes the
records to a file of their own and lays corrections and approvals over them when it loads them, so a new run never touches what a
person decided. The Library and the Review page read through that one loader.

**Tech stack:** Python 3.12 and PyMuPDF (`Tools/BookExtractor`), .NET 11, Blazor Server, xunit v3, bUnit.

**Spec:** `proposal.md`, `design.md`, `specs/` in this folder. Branch: `cosmere`.

## Global constraints

- No sentence, table or picture of a Cosmere book in code, tests, commit messages, reports or logs. Tests use made-up text. Names of
  headings that a rule must know ("Prerequisite", "Activation") are allowed.
- "It SHALL NOT be guessed": a field that can't be read is left out of `fields` and the record gets a question.
- No language model, no network, no clock and no random value in the records step. Same reading, same bytes.
- Nothing of a Cosmere book enters `dnd_blocks`, `dnd_entities`, `BookCatalog`, the search or the chat.
- `bookextractor/cosmere` imports nothing of the D&D reader. The D&D fingerprints stay at 0 changed.
- Kinds, checks and reasons are constants or enums in one place, never strings spread through the logic.
- Tests: a rule once, at the lowest place that has it. Only affected tests are run.

## Review focus

Each line has its test in the task named.

1. A correction made while a run is under way: neither is lost (B1).
2. An approved record whose text changes in a new run: it asks again (B1).
3. A book added but never read, or read before this change (no records file): pages open, contents and names are empty (B2, B3).
4. A record over two pages or two columns: both places are marked (A2, B3).
5. A D&D key and a Cosmere slug in the same routes: the chat's printed-page and PDF routes still know only D&D books (B2).

## The contract

`GET /jobs/{id}/result` of a reading gets one more property, `records`. The app writes it, without its `report`, to
`books/canonical/cosmere/<slug>.records.json` and adds its `report` to `<slug>.report.json` as `records`.

```json
{
  "game": "cosmere",
  "book": "some-book",
  "pageOffset": 4,
  "pageSize": [612, 792],
  "contents": [{ "title": "Chapter 1: Name", "level": 1, "page": 19 }],
  "records": [
    {
      "id": "some-book.talent.agent.spy.some-name",
      "kind": "talent",
      "name": "Some Name",
      "place": ["Agent", "Spy"],
      "page": 83,
      "marks": [{ "page": 83, "box": [57, 118, 291, 343] }],
      "blocks": ["some-book.p83.4"],
      "fields": { "activation": "always active", "prerequisites": { "skills": [{ "skill": "Insight", "rank": 2 }], "talents": [["A", "B"]], "other": [] } },
      "text": "the rules text, paragraphs parted by a line break",
      "questions": [{ "check": "second-print", "page": 81, "detail": "the tree prints [special]" }]
    }
  ],
  "report": {
    "kinds": { "talent": 0 },
    "leftOut": { "contents": 0, "credits": 0 },
    "unclaimed": [{ "page": 12, "block": "some-book.p12.3" }],
    "questions": { "second-print": 0 }
  }
}
```

- `page`, `marks` and `contents` use PDF pages, from 1. `pageOffset` is PDF page minus printed page, the commonest over all pages that
  print a number; `null` when no page does.
- `marks`: one box per page and column that the record's blocks cover.
- `fields` holds strings, whole numbers, lists and objects of these. `prerequisites.talents` is a list of choices: each inner list is
  "one of these".
- `kind`: `talent`, `path`, `specialty`, `order`, `surge`, `ancestry`, `singer-form`, `culture`, `attribute`, `skill`, `expertise`,
  `level-table`, `weapon`, `armor`, `equipment`, `vehicle`, `lodging`, `fabrial`, `trait`, `starting-kit`, `reward`, `stat-block`,
  `condition`, `action`, `damage-type`, `injury`, `term`, `table`, `rule`.
- `check`: `second-print`, `name`, `glossary`, `stat-block`, `complete`. The app adds `changed` for a correction or approval whose
  place now reads differently.
- An id is made of slugs: lower case, letters and digits, `-` between words, an apostrophe left out. Two records that would get one id
  both get a number by their order in the book (`-1`, `-2`), and a question `name`.
- `report` and the logs never quote the book; a question's `detail` may, since the file is encrypted in git.

`<slug>.overrides.json` is written only by the app:

```json
{
  "corrections": [{ "recordId": "", "field": "fields.price", "read": "20 mk", "value": "25 mk", "reason": "", "at": "2026-12-27T10:00:00Z" }],
  "approvals": [{ "recordId": "", "seen": "sha256 of the record as read", "reason": "", "at": "2026-12-27T10:00:00Z" }]
}
```

---

## Part A: the records (Python, `Tools/BookExtractor`)

Tests: `.venv/bin/pytest -q tests/test_cosmere_reading.py tests/test_cosmere_records.py`. Real books: `CosmereRpg/` (never the copies in
`CosmereRpg/mistborn/` for Stormlight), results into the session's scratchpad, not into `books/`.

### Task A1: the reader's heading mistakes

**Files:** modify `bookextractor/cosmere/{headings,reading,styles,report}.py`; test `tests/test_cosmere_reading.py`.

**Produces:** the reading gains `pageOffset: int | None`, `pageSize: [width, height]` (the commonest, in points) and
`contents: [{title, level, page}]` (from the PDF's own contents).

- [ ] Failing tests on made-up pages: a line "Chapter 2" opens the next chapter and is no entry of the one before; a title drawn twice
  at one place is read once; a chapter-styled label inside a diagram or box does not replace the chapter; a group's title set above a
  tree still stands over the talents after it; `pageOffset` is 4 when most pages print their number minus 4.
- [ ] See them fail, fix, see them pass.
- [ ] Read all four books before and after. Compare the words per page (none lost) and list the headings that changed. Every changed
  heading must belong to one of the four mistakes in `design.md`.
- [ ] Commit: `fix(cosmere): chapter numbers, doubled titles and sample labels are no headings`.

### Task A2: the step, ids and "every block has one record"

**Files:** create `bookextractor/cosmere/records/{__init__,model,sections,build,report}.py`; modify `reading.py`, `service.py`,
`pyproject.toml` (the package list); test `tests/test_cosmere_records.py`.

**Produces:** `build_records(reading: dict) -> dict` (the `records` object of the contract, pure, takes nothing but the reading);
`Section` (heading path, its blocks, its child sections); `Kind`, `Check` and `LeftOut` as `StrEnum` in `model.py`; a list of claimers,
each `claim(section, book) -> list[Record]`, asked in order; `rule` is the last and takes what is left.

- [ ] Failing tests: a section nobody claims is one `rule` with all its paragraphs, tables and sidebars; a block belongs to exactly one
  record; credits and contents are left out by reason; a block that fits nothing is in `unclaimed`; two equal ids get numbers and a
  question; a section over two pages has two marks; two runs give equal JSON text.
- [ ] Implement, pass, commit: `feat(cosmere): a reading becomes records, and no block is left without one`.

### Task A3: paths, orders, surges and talents

**Files:** create `records/{talents,trees,paths}.py`.

**Produces:** `parse_prerequisites(text) -> tuple[dict, str | None]` (the fields and what it could not read); talents from "Activation:".

- [ ] Failing tests, one table of made-up prerequisites: "Insight 2+", "A talent", "A or B talent", "A key talent", "Speed 3+; A talent",
  "none", and free words (into `other`). A talent of a surge printed in two trees is one record. A tree's box that differs in symbol,
  name or skill gives a `second-print` question with the box's page and changes no field. A box without a talent, and a talent of a
  tree without a box, are questions. A `name` question for a prerequisite talent that has no record.
- [ ] Implement, pass. On the real book: 334 talents, 463 or more boxes matched, and no question beyond those the design explains; look
  at each one that is new.
- [ ] Commit: `feat(cosmere): talents, paths, orders and surges, checked against their trees`.

### Task A4: origins and statistics

**Files:** create `records/{origins,statistics}.py`. Kinds: ancestry, singer-form, culture, attribute, skill, expertise, level-table.

- [ ] Failing tests: a benefit with its level; a skill's attribute from its title "Name (Attribute)"; the level table as one row per
  level, with a `complete` question when a level is missing. Implement, pass.
- [ ] On the real book: 18 skills, the cultures and forms counted against the page. Commit:
  `feat(cosmere): ancestries, cultures, skills and the level table`.

### Task A5: items, rewards and stat blocks

**Files:** create `records/{items,rewards,stat_blocks}.py`.

- [ ] Failing tests: a table row becomes a weapon with the table's columns as fields; an expert trait stays apart from a trait; a trait
  with a number in brackets keeps it; an empty cell ("—") is an empty list, while an unreadable one is a question; a trait without a
  description is a `name` question; a stat block's defence that is not 10 + its two attributes is a `stat-block` question.
- [ ] Implement, pass. On the real book compare **every** row of the item and reward tables with its page. Commit:
  `feat(cosmere): items, rewards and stat blocks`.

### Task A6: conditions, actions, damage, injuries, glossary

**Files:** create `records/{rules,glossary}.py`.

- [ ] Failing tests: an action's cost from its title and its name without it; a glossary entry with pages, one that only says "See X",
  and one with both; a term that stands on none of its pages (printed page + `pageOffset`, ranges included, plural or singular) is a
  `glossary` question. Implement, pass.
- [ ] On the real book: 14 conditions, about 387 of 401 terms on their page. Commit: `feat(cosmere): conditions, actions and glossary`.

### Task A7: the real book

- [ ] Draw the marks on the page pictures and look at 3 records of every kind, and 10 talents. Fix rules, not single records; a third
  patch for one record means it goes on the list for a correction by hand.
- [ ] Run the step on the other three books: it must end without an error. Their questions are not this change's work.
- [ ] D&D fingerprints: 0 changed. Report: counts per kind, unclaimed blocks, questions by check, and what a person must decide.

---

## Part B: the app (C#), in the worktree `.wt/cosmere-pages`

### Task B1: files, corrections and approvals

**Files:** modify `Features/Ingestion/Programmatic/CosmereReading.cs`, `ProgrammaticExtractionRunner.cs`,
`Features/Ingestion/BookDeletionService.cs`; create `Features/Cosmere/{CosmereRecord,RecordOverlay,CosmereRecordStore}.cs`.

**Produces:**

```csharp
public sealed record CosmereMark(int Page, IReadOnlyList<int> Box);
public sealed record CosmereQuestion(string Check, int Page, string Detail);
public sealed record CosmereRecord(string Id, string Kind, string Name, IReadOnlyList<string> Place, int Page,
    IReadOnlyList<CosmereMark> Marks, JsonElement Fields, string Text, IReadOnlyList<CosmereQuestion> Questions);
public sealed record ReviewedRecord(CosmereRecord Record, IReadOnlyList<RecordCorrection> Corrections, RecordApproval? Approval);
public static class RecordOverlay // pure
{ public static OverlayResult Apply(CosmereRecordsFile read, RecordOverrides overrides); } // OverlayResult: Records, Gone
public interface ICosmereRecordStore
{
    Task<OverlayResult?> LoadAsync(string slug, CancellationToken ct); // null: no records file
    Task CorrectAsync(string slug, string recordId, string field, JsonElement value, string reason, CancellationToken ct);
    Task RemoveCorrectionAsync(string slug, string recordId, string field, CancellationToken ct);
    Task ApproveAsync(string slug, string recordId, string reason, CancellationToken ct);
}
```

- [ ] Failing tests for `RecordOverlay`, one table: read value unchanged gives the corrected value and no question; read value equal to
  the correction gives no question; any other read value gives the corrected value and a `changed` question; an approval with the same
  `seen` clears the questions, another `seen` keeps them and adds `changed`; an override whose record is gone is in `Gone`.
- [ ] Failing tests for the files: the three files are written whole or not at all; a result without `records` is refused and replaces
  nothing; `overrides.json` is never written by a run; a save and a run take the same lock (`CosmereReading.LockKey`); an empty reason,
  an unknown field and a value of another JSON shape are refused; deleting a book deletes the records file and does with the overrides
  what D&D does with its own.
- [ ] Implement, pass, commit: `feat(cosmere): records are saved beside the reading, and corrections survive a new run`.

### Task B2: Cosmere books in the Library

**Files:** modify `Features/Library/BookLibrary.cs`, `Features/BookPages/{BookFileLocator,BookPagesEndpoints}.cs`,
`CompanionUI/Pages/Library/{Library,Reader,ReaderContents}.razor`; `DndMcpAICsharpFun.http` and the Insomnia file for the key.

**Produces:** `LibraryGroup.Cosmere`; `LibraryBook` gains `int? PageOffset`, and the reader asks it instead of `BookCatalog.PdfPage`;
`BookEntry` carries a label text instead of the D&D `EntityType`. The key of a Cosmere book is its slug (`stormlight-handbook`).

- [ ] Failing tests: a readable Cosmere book with its PDF is listed in its group and opens; one without records opens with empty
  contents and names; `/books/{slug}/pdf-pages/1/image` answers a signed-in user and refuses anyone else; `/books/{slug}/pages/…` and
  `/books/{slug}/pdf` stay 404 for a Cosmere book; chapters come from `contents`, names from the overlay (a corrected name shows
  corrected); reading again or deleting the book refreshes the cached list, chapters and names.
- [ ] Check that `ReadingPosition` takes the longer key, and that `BookFileLocator.IsRecordOf` still answers false for the chat.
- [ ] Implement, pass, commit: `feat(library): Cosmere books open in the reader`.

### Task B3: the Review page

**Files:** create `CompanionUI/Pages/Review/CosmereReview.razor` and `CosmereReviewModel.cs` (no Blazor types); modify `Review.razor` (the
choice of game) and `wwwroot/app.css` where the present classes don't do.

- [ ] Failing tests on the model: records with questions come first, then by page; filters for book, kind and "with a question"; a
  record over two pages offers both; approve and correct need a reason; after a save the record is shown as the store now gives it.
  One page test: only an admin gets in.
- [ ] Implement. The picture comes from `IBookExtractorClient.GetPageImageAsync`, the marks are drawn over it by share of the page's
  size (`box` divided by `pageSize`, both in PDF points). Saves use `UiAction`. Phone layout as the D&D review.
- [ ] Pass, commit: `feat(review): Cosmere records beside their page`.

### Task B4: words

- [ ] Help page (Library, adding and reviewing a book), CLAUDE.md (the rule "nothing in the Library" becomes "page pictures and names
  yes, search and chat no"), the `book-ingestion` skill. `pnpm lint:md` 0 errors. Commit: `docs(cosmere): records, Library and review`.

---

## After both parts (coordinator)

- [ ] Merge `.wt/cosmere-pages`, remove the worktree, format once, build, run the affected tests and the guard tests.
- [ ] One review of the whole change by a fresh reviewer.
- [ ] Try it in a second copy of the app: closed network, its own database and search index, **no map bucket**. Read the book, open the
  Library, answer a question, read the book again and see the answer still there. Desktop and phone.
- [ ] The four new results go to `books/canonical/cosmere/`, encrypted (check with `git-crypt status`). Tick `tasks.md`.
