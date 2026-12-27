# The Stormlight adventures: implementation plan

> **For agentic workers:** REQUIRED SUB-SKILL: superpowers:subagent-driven-development. Two agents side by side: A builds Part A (Python),
> B builds Part B (C#). They share no file. The coordinator does Part C.

**Goal:** An admin reads the six adventures in the Library and asks about them in the Cosmere tab; nobody else sees anything of them.

**Spec:** `proposal.md`, `design.md`, `specs/` in this folder. Branch: `cosmere`.

## Global constraints

- No sentence, table, picture or entry's name of a Cosmere book in code, tests, commit messages, reports or logs. Tests use made-up names.
  Headings and labels that a rule must know are allowed.
- Nothing is guessed or filled in from elsewhere: what the reader can't place is a question or stands in the report.
- `bookextractor/cosmere` imports nothing of the D&D reader. Fonts and sizes stand only in `styles.py`, symbol shapes only in `symbols.py`.
- The records of the ten books read before stay byte for byte the same, except for differences named in the report with their rule.
- Without a known admin an adventure is hidden: a missing session, a missing book or a new caller never shows one.

## Review focus

1. A player whose best matches by meaning are all in an adventure: still gets the other books' entries.
2. A picture that an admin's browser has shown, asked for again in "View as".
3. The Library's list, first asked for by an admin and then by a player, and the other way round.
4. An adventure's rules text whose heading the Handbook has too: must be found.
5. A map's words beside or inside running text, and a real heading near a map: the heading must stay a record.

## Part A: the reader (`Tools/BookExtractor/bookextractor/cosmere`)

- [ ] **A1. Speed.** `lines._shows` compares every pixel in Python and draws the page anew for each place. Keep its answer and make it
  fast (distinct colours, one drawing for a page). Done when Stonewalkers takes under 60 seconds and every book's result is the same.
- [ ] **A2. Maps.** Words printed on a map (names of places, the scale, arrows' labels) give no record and are counted in the report under
  a reason of their own. A heading that names a map in the running text is no record without words either. A rule by font, place or
  drawing, never a list of words.
- [ ] **A3. The rest.** Go through every line of the reports (`looks`, `unclaimed`, `questions`) of the six adventures and compare at least ten
  pages of each (all pages of the shorter ones) with their records. Fix rules, not single entries.
- [ ] **A4. Contents of the magazines.** Three contents lines of the second magazine lead to page 1. They must lead to the page where the
  article starts, or stand in the report.
- [ ] **A5. Nothing else moved.** Read the ten books before the first change and after the last, and compare.

## Part B: the app

- [ ] **B1. The answer.** `IngestionRecord.IsAdventure` (bool), migration with default false. `BookRegistrationService` takes the form field
  `adventure` (`true`/`false`, any case): Cosmere without it or with another value is a 400 that says what to give; D&D with it is a 400.
  `BookAdminService.RegisterAsync` and "Register book" (a select "Adventure" with "Pick one", "No", "Yes, only admins see it"; the button waits for it
  as it does for the world). The Books tab adds "adventure" to the game's column. `CosmereBook` carries it.
- [ ] **B2. Who sees one.** `Features/Cosmere/CosmereAdventures.cs`: `VisibleTo(DbSessionState?)` (true only for `Mode: User, IsAdmin: true`) and
  `HidesPage(string slug, int pdfPage)` with the pages of `chasmfiend-magazine-2` (18 to 21).
- [ ] **B3. The Library.** `BookLibrary`: `LibraryBook` says whether it is an adventure, and the choice is made after the cache in `ListAsync`,
  `FindAsync`, `PageCountAsync`, `ChaptersAsync` and `EntriesAsync` (chapters and entries of a magazine without the hidden pages).
  `BookPagesEndpoints`: `PageImage` and `PdfPage` answer 404 as for an unknown book, and send `no-store` for adventure pictures. Tests: the list
  after an admin and after a player from one cache, both picture routes, the magazine.
- [ ] **B4. The search.** `ICosmereCatalog.AllAsync` gives what the current session may see, `AllForTheFillAsync` everything; only `CosmereIndex`
  calls the second. `ICosmereVectors.SearchAsync` takes the slugs to search in (those of the visible entries) and filters by them. Tests: the
  three tools as a player and as an admin, by name, by id and by meaning, and that hidden books are never asked of the vectors.
- [ ] **B5. The main books first.** In `CosmereCatalog.Searchable`: an adventure's entry of any kind but `rule` and `table` is left out when a main
  book of its world has the same kind and name. `CosmereEntry` carries whether its book is an adventure. The Starter Rules' rule stays.
- [ ] **B6. The evaluation.** `DndChatEvalTurnRunner` runs a Cosmere turn as an admin reads; a D&D turn stays as it is.
- [ ] **B7.** `.http`, Insomnia, the help text for "Register book" and for the Library in the same commit.

## Part C: the coordinator

- [ ] The six results into `books/canonical/cosmere/`, the owner's answers, twelve questions, texts, one fresh review with the pages,
  `dotnet format`, the tests of what changed. Then ask the owner for the graphics card.
