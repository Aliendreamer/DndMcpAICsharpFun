# The six small Cosmere books: implementation plan

> **For agentic workers:** REQUIRED SUB-SKILL: superpowers:subagent-driven-development. Two agents side by side: A builds Part A (Python),
> B builds Part B (C#). They share no file. The coordinator does Part C.

**Goal:** The six small books are in the Library, and what they add to the main books is found in the Cosmere tab.

**Spec:** `proposal.md`, `design.md`, `specs/` in this folder. Branch: `cosmere`.

## Global constraints

- No sentence, table, picture or entry's name of a Cosmere book in code, tests, commit messages, reports or logs. Tests use made-up names.
  Headings and labels that a rule must know are allowed.
- Nothing is guessed or filled in from elsewhere: what the reader can't place is a question or stands in the report.
- `bookextractor/cosmere` imports nothing of the D&D reader. Fonts and sizes stand only in `styles.py`, symbol shapes only in `symbols.py`.
- The records of the four main books stay byte for byte the same, except for differences named in the report with their rule.

## Review focus

1. A magazine's game page whose text runs on from a page that is no game page, or into one.
2. A stat block or weapon set in another font than in the handbooks: a value lost without a question.
3. The Starter Rules' own entries: none of the 19 is dropped by the rule for repeated ones.
4. A Cosmere book from before the migration whose title is not one of the four.
5. The Handbook is added, corrected or deleted after the Starter Rules were put into the search.

## Part A: the reader (`Tools/BookExtractor/bookextractor/cosmere`)

- [ ] **A1. Magazines.** `records/magazines.py`: `GAME_PAGES: dict[str, tuple[range, ...]]` by slug, printed pages:
  `chasmfiend-magazine-1` 19 and 28 to 29, `chasmfiend-magazine-2` 14 to 15; `outside(block, reading) -> bool`. `build_records` leaves blocks
  outside out under a new reason `LeftOut.ARTICLE`, before anything else claims them. A book without a line there is not touched. Test:
  a made-up reading with a page inside and one outside.
- [ ] **A2. The magazines' game pages.** Read both, look at the pages, and make their weapons, stat block and rules complete records.
- [ ] **A3. The other four.** Go through every line of the reports (`looks`, `unclaimed`, `questions`) and compare at least ten pages of each
  book with its records. Fix rules, not single entries.
- [ ] **A4. Nothing else moved.** Read the four main books before the first change and after the last, and compare the records.

## Part B: the app

- [ ] **B1. The world.** `Domain/CosmereWorld.cs` (`Stormlight`, `Mistborn`, `Several`); `IngestionRecord.World` (`CosmereWorld?`, stored as text);
  migration that fills Cosmere rows by the start of `DisplayName` ("Stormlight", "Mistborn", any other: `Several`). Registration takes it from the
  form, the service and the route (form field `world`): required for Cosmere, refused for D&D, unknown refused with the names of the worlds.
  `CosmereBook` carries it, and `CosmereCatalog` takes `CosmereEntry.World` from it (`Several` gives null), never from the slug.
- [ ] **B2. The short book.** One pair in the catalog's code: `stormlight-starter-rules` stands behind `stormlight-handbook`. One function
  chooses the searchable entries (today's `IsSearchable` and this rule: same kind, same name without regard to case, the full book has
  records). `CosmereIndex`, `CosmereSearch` and `CosmereTools` all use it.
- [ ] **B3.** `.http`, Insomnia and the help text for "Register book" in the same commit.

## Part C: the coordinator

- [ ] The six results into `books/canonical/cosmere/`, the owner's answers, twelve questions, texts, one fresh review with the pages,
  `dotnet format`, the tests of what changed. Then ask the owner for the graphics card.
