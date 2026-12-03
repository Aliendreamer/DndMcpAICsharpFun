# 2024 DMG Extraction Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or
> superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Extract the 2024 Dungeon Master's Guide programmatically, with bastion facilities as a new typed entity and
2024 heading levels for lore and rules.

**Architecture:** A new `BastionFacility` entity type in the app (enum, hand-authored canonical schema, renderer, MCP
type list) and in the Python extractor (entity type plus a `(BASTION_FACILITY, DND5E_2024)` layout on the layout
registry). A 2024 heading-level path for world sections, designed from a measured diagnosis (Task 3) before it is built
(Task 4). The live run and review are done by the controller (Task 5).

**Tech Stack:** .NET 10 / xUnit / FluentAssertions; Python 3 / pytest in `Tools/BookExtractor` (`.venv`).

**Spec:** `openspec/changes/extractor-dmg-2025/` (proposal.md, design.md, specs/*/spec.md).

## Global Constraints

- Entity type name `BastionFacility`; Python `EntityType.BASTION_FACILITY = "BastionFacility"`; entity ids are
  `<slug>.bastionfacility.<name-slug>` (the type lower-cased, as `dmg14.magicitem.alchemy-jug`).
- Fields: `level` (int), `prerequisite` (str, `"None"` when printed None), `space` (str), `hirelings` (str), `orders`
  (list of str), `entries` (list of str or object). Schema `additionalProperties: false`, required `level`, `orders`,
  `entries`.
- Labels, regexes and factors are named module constants aliased on the layout class (ruling R9). No duplicate
  constants.
- Fingerprint check (`tests/fingerprint.py check --cache ~/.cache/bookextractor-ocr`): 0 changed for the 16 2014 books;
  `phb24`/`mm24` change only through a deliberate re-capture named in the commit.
- Coverage gate (`tests/fullbook_compare.py`): no book's unheld count rises.
- Never tune on one book's individual failures; a rule must state the print convention it reads.
- Code edits via Serena tools. Work on `main`. `git add` named paths only. Commits end with
  `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.
- Never touch `Config/appsettings*`, `.env*`, or `books/canonical/*` (the controller owns canonical data).

## Review Focus

- A facility block whose text continues into the other column or onto the next page: it keeps its continuation and
  no neighbour's lines (Task 2 test `test_facility_continues_into_next_column`).
- An Order line with two orders ("Craft, Trade" or "Craft or Trade"): `orders` holds both (Task 2
  `test_orders_split`).
- The Special Facilities summary table (p341: "Level Special Facility Prerequisite Order" rows) is not read as facility
  blocks (Task 2 `test_summary_table_is_not_a_facility`).
- A `BastionFacility` entity with an empty prerequisite or missing `hirelings`: the renderer still renders without
  "Prerequisite: ." debris (Task 1 renderer test).
- 2014 books: no facility found anywhere (Task 2 relies on the fingerprint gate; Task 2 step 6).

---

### Task 1: BastionFacility in the app

**Files:**
- Modify: `Domain/Entities/EntityType.cs` (append `BastionFacility`)
- Create: `Schemas/canonical/BastionFacilityFields.schema.json`
- Modify: `Features/Entities/CanonicalText/SimpleEntityRenderers.cs` (add `BastionFacilityCanonicalTextRenderer`)
- Modify: `Features/Entities/CanonicalText/EntityCanonicalTextDispatcher.cs` (register it)
- Modify: `Features/Mcp/DndMcpTools.cs` (`search_entities` type description: add `BastionFacility` after
  `VehicleMount`)
- Modify: `Features/Ingestion/EntityExtraction/ExtractionPromptBuilder.cs` (valid types: add `BastionFacility`)
- Test: `DndMcpAICsharpFun.Tests/Entities/EntityTypeTests.cs`,
  `DndMcpAICsharpFun.Tests/Entities/CanonicalText/SimpleEntityRendererTests.cs`,
  `DndMcpAICsharpFun.Tests/Entities/Schemas/SchemaGenerationTests.cs` (or a new schema test beside it)

**Interfaces:**
- Produces: `EntityType.BastionFacility`; `Schemas/canonical/BastionFacilityFields.schema.json` (Task 2's Python
  schema test validates against it).

- [ ] **Step 1: Failing tests**
  - `EntityTypeTests`: rename to `Has_All_Twenty_Four_Types`, count 24, contains `EntityType.BastionFacility`.
  - Renderer: fields `{"level":5,"prerequisite":"None","space":"Roomy","hirelings":"1","orders":["Recruit"],
    "entries":["A Bastion can have more than one Barrack."]}` named `Barrack` render exactly
    `Barrack. Level 5 bastion facility. Prerequisite: None. Orders: Recruit. A Bastion can have more than one Barrack.`
  - Renderer with `prerequisite` absent and two orders `["Craft","Trade"]`: renders
    `Workshop. Level 5 bastion facility. Orders: Craft, Trade. <first entry>` (no "Prerequisite").
  - Schema: the Barrack fields JSON above validates; the same with an extra key `"gear": 1` fails; without `orders`
    fails.
  - Dispatcher: an envelope of type `BastionFacility` renders through the new renderer (not the fallback).
- [ ] **Step 2: Run, verify the new tests fail** — `dotnet test --filter "FullyQualifiedName~EntityType|FullyQualifiedName~SimpleEntityRenderer|FullyQualifiedName~Schema"` (needs `dangerouslyDisableSandbox`)
- [ ] **Step 3: Implement** — schema file in the style of `LoreFields.schema.json` (draft-04, the `SCHEMA-OVERRIDE`
  `$comment`, `title` `BastionFacilityFields`); renderer reads the JSON with `RendererHelpers` like
  `TrapCanonicalTextRenderer`.
- [ ] **Step 4: Full `dotnet test` green** (Docker running for persistence tests).
- [ ] **Step 5: Commit** `feat(entities): BastionFacility entity type`

### Task 2: BastionFacility in the extractor

**Files:**
- Modify: `Tools/BookExtractor/bookextractor/entity_types.py`, `assemble.py` (`ALL_TYPES`), `builder.py`
  (`REQUIRED_FIELDS[(BASTION_FACILITY, DND5E_2024)] = {level, orders}`), `layouts/__init__.py`
  (`_register_families` imports `bastion2024`)
- Create: `Tools/BookExtractor/bookextractor/layouts/bastion2024.py`
- Create fixtures: `tests/fixtures/ocr/dmg24/341.json`, `343.json`, and the page(s) of the first facility whose text
  continues into the next column or page (find it in `~/.cache/bookextractor-ocr/f2f3ede1…/ocr`); add rows to
  `tests/fixtures/PAGES.md`
- Create: `Tools/BookExtractor/tests/test_bastion2024.py`
- Modify: `Tools/BookExtractor/tools/roster_compare.py` (roster `BastionFacility` from `5etools/bastions.json`,
  `facilityType == "special"` only)

**Interfaces:**
- Consumes: `Schemas/canonical/BastionFacilityFields.schema.json` from Task 1.
- Produces: `BastionFacility2024Layout` registered for `(EntityType.BASTION_FACILITY, GameSystem.DND5E_2024)`;
  module constants `FACILITY_LINE = re.compile(r"^Level\s+(\d+)\s+Bastion\s+Facility$", re.I)` and label constants
  `PREREQUISITE_LABEL`, `SPACE_LABEL`, `HIRELINGS_LABEL`, `ORDER_LABEL`.

- [ ] **Step 1: Failing tests** in `test_bastion2024.py`, using `reading_order(load_ocr_page(...))` and
  `parse_with(layout_for(EntityType.BASTION_FACILITY, GameSystem.DND5E_2024), lines, ctx)` as `test_monster2024.py`
  does:
  - `test_layout_is_registered_for_2024`
  - `test_barrack` (p343): name `Barrack`, fields `level == 5`, `prerequisite == "None"`, `space == "Roomy"`,
    `hirelings == "1"`, `orders == ["Recruit"]`; text contains `Recruit: Bastion Defenders`; text does not contain
    `mannequins` (the Armory's).
  - `test_armory` (p343): `orders == ["Trade"]`, text contains `Stock Armory`, not `Bastion Defenders are recruited`.
  - `test_facility_continues_into_next_column`: the chosen continuation fixture's facility holds its last printed
    sentence and none of the next facility's first sentence.
  - `test_orders_split`: unit test on the order reader: `"Craft, Trade"` and `"Craft or Trade"` both give
    `["Craft", "Trade"]`.
  - `test_summary_table_is_not_a_facility` (p341): 0 entities.
  - `test_fields_validate_against_schema`: every entity from the fixtures validates with `jsonschema` against Task 1's
    schema file.
  - `test_no_2014_layout`: `layout_for(EntityType.BASTION_FACILITY, GameSystem.DND5E_2014)` raises `KeyError`, and
    `extract_book` on a 2014 fixture page yields no BastionFacility (guard the fallback so a missing 2014 layout is
    skipped, not a crash).
- [ ] **Step 2: Run, verify failure** — `.venv/bin/python -m pytest tests/test_bastion2024.py -q`
- [ ] **Step 3: Implement the layout** — anchor on `FACILITY_LINE`; the name is the heading line directly above it in
  the same column; read the four labelled lines; the text runs to the next facility's name line or the next section
  heading in reading order, skipping other-column lines by the column rule the 2024 class and species layouts use. If
  `assemble.py` iterates `ALL_TYPES` through `layout_for`, make a type with no layout in the book's system and no 2014
  layout be skipped.
- [ ] **Step 4: Tests pass; full suite green** — `.venv/bin/python -m pytest -q`
- [ ] **Step 5: Gates** — fingerprint check 0 changed for 2014 books (report `phb24`/`mm24` status; a change there is
  a stop-and-report, not a re-capture, in this task); `roster_compare.py 5etools XDMG <dmg24 run>` shows
  BastionFacility 29/29 and MagicItem ≥278 (write the local run with `extract_book` as `fullbook_compare.py`'s
  `worker` does).
- [ ] **Step 6: Commit** `feat(extractor): 2024 bastion facilities`

### Task 3: Diagnose 2024 heading levels (report, no code change)

**Files:**
- Create: `.superpowers/sdd/plan-extractor-dmg-2025/task-3-diagnosis.md` (the report)

- [ ] **Step 1:** Run `extract_book` on `dmg24`, `phb24` and `mm24`. For every Lore/Rule entity, group the failing
  `entry-level` and `text-complete` checks by the rule that produced them (the doubt sentence's opening clause in
  `parsers/world.py` `placement_doubts` / `_doubt`), with counts per book and three examples each.
- [ ] **Step 2:** For `dmg24`, list the measured heading sizes (`Section.size`) by heading level as the reader assigned
  them, and the size clusters the book actually prints (a histogram of heading sizes, rounded to 0.01). Compare with
  the 2014 books `dmg14` and `phb14`.
- [ ] **Step 3:** Recommend the 2024 path: which rule(s) mis-fire on 2024 print and why, what replacing them with
  per-book tiers would change, and the expected flag count on `dmg24` and churn on `phb24`/`mm24`. The controller rules
  on it before Task 4.
- [ ] **Step 4:** No commit (the report is in the git-ignored workspace).

### Task 4: 2024 heading-level path

The controller writes this task's brief from Task 3's report and its ruling. It must:

- keep the 2014 path byte-identical (fingerprints 0 changed for 2014 books);
- add a dungeon-rooms test (`dmg24` p70–71 fixtures): "Guard Posts", "Living Quarters", "Shrines", "Vaults" are
  siblings under "Designing Dungeon Rooms" and none is flagged `entry-level`;
- flag fewer than 656 entities on `dmg24` (revised from ≤150 after Task 3's measurement; ruling R32), and report
  the remaining flags per rule;
- pass the coverage gate on all 18 books; a `phb24`/`mm24` change is re-captured on purpose and named in the commit.

### Task 5: Live data (controller)

- [ ] Rebuild the app image and `book-extractor`; check `book-extractor` `/health`.
- [ ] `extract-programmatic` for `dmg24` (book 20), and `phb24`/`mm24` if re-captured; wait on the log for
  `Completed programmatic extraction for book N` or `extraction failed for book N`.
- [ ] AI page-image review loop (batches of 4, ≤6 reviewers, loss guards, no cuts unless held) until only a handful
  need a person; coverage gate against the pre-change baseline.
- [ ] Commit the canonical files; tick `tasks.md`.
