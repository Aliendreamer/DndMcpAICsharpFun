# Design

## Context

- `Tools/BookExtractor` reads a book's cached OCR pages (`<cache>/<fileHash>/ocr/NNN.json`, in the
  `book_extractor_cache` docker volume) and runs one parser per entity type over the reading-ordered lines.
  `assemble.extract_book` walks `ALL_TYPES` in order and dispatches through `_PARSERS`, a dict from type string to
  `(body, ctx) -> list[Parsed]`. Later types see earlier types' claimed lines and names through `ctx.cache`.
- 20 parser modules (about 10,900 lines). Each mixes three jobs: finding where entries start, reading the printed
  header into fields, and assembling the `Parsed` record plus checks. The 2014 print layout is hard-coded in
  regexes and label lists (`spell.LABELS`, `_LEVEL`, `_CANTRIP` and so on). Type names are string literals
  (37 occurrences of `"Spell"`, `"Monster"`, `"Feat"` and the like in the package).
- `ParseContext` carries `slug`, `source` (5etools key), `pages`, `cache`. `assemble.SOURCE_BY_SLUG` maps slug to
  source and now includes `phb24 → XPHB`, `dmg24 → XDMG`, `xmm → XMM` (uncommitted, kept by this change).
- Existing regression tests (`test_extraction_regression.py`) score against 5etools and allow small drops; they do
  not prove identical output. `tests/fullbook_compare.py` diffs two extractor revisions over whole cached books.
- The converted 2024 pages show the layouts this change must read, for example:
  `FIREBALL` / `Level 3 Evocation (Sorcerer, Wizard)` / `Casting Time: Action`; `ALERT` / `Origin Feat`;
  `DWARF TRAITS` / `Creature Type: Humanoid` / `Size: …` / `Speed: 30 feet`; subclass features `LEVEL 3: …`.

## Goals / Non-Goals

**Goals:**

- One structure for every parser: layout strategy (per entity type and game system) plus a shared builder.
- Adding a game system means adding layout classes and registry entries, never editing existing layouts.
- No string literals for entity types, game systems or printed labels outside the one place each is defined.
- 2014 output provably identical after the refactor.
- PHB 2024 spells, feats, species, classes and subclasses at 90% or more of the 5etools `XPHB` roster.

**Non-Goals:**

- Monster Manual 2025 and DMG 2024 layouts (later changes that plug into this structure).
- The LLM extraction route, the C# app, the canonical file format and the review UI.
- Improving 2014 extraction quality: any 2014 output difference is a defect of this change.

## Decisions

1. **Enums.** `EntityType(str, Enum)` with every member of today's `ALL_TYPES` (value = the current string, so
   the canonical JSON is unchanged); `GameSystem(str, Enum)` with `DND5E_2014`, `DND5E_2024`. `ALL_TYPES` becomes
   the ordered tuple of `EntityType` members. Because members are `str` subclasses, the output serialises exactly
   as before. *Alternative:* plain constants module — rejected, enums give exhaustiveness and one namespace.
2. **System resolution.** One table `SYSTEM_BY_SOURCE: dict[str, GameSystem]` (`XPHB`, `XDMG`, `XMM` →
   `DND5E_2024`); unknown and 2014 keys → `DND5E_2014`. `ParseContext` gains `system: GameSystem`, set once in
   `extract_book` next to `source`.
3. **Strategy.** A `Layout` protocol per family: `find(body, ctx) -> list[Block]` (where each entry starts and
   ends) and `read(block, ctx) -> EntityBuilder` (its fields and text). A parser becomes
   `parse(body, ctx) = [layout.read(b, ctx).build() for b in layout.find(body, ctx)]` plus its existing checks.
   Shared helpers that already serve several parsers (`charcommon`, `sections`, `monster._ENTRY` …) stay as
   functions used by layouts. Each module keeps its checks function (`spell_checks` …) unchanged.
4. **Registry.** `LAYOUTS: dict[tuple[EntityType, GameSystem], Layout]` with `layout_for(type, system)` that
   returns the exact entry or the `DND5E_2014` one. `_PARSERS` in `assemble.py` is replaced by a loop over
   `EntityType` calling the registry; the order and the `ctx.cache` hand-offs between types stay as they are.
5. **Builder.** `EntityBuilder(type)` with fluent setters (`named`, `field`, `fields`, `text`, `lines`, `check`,
   `variant_of`, `table_row`, `category_raw`) and `build() -> Parsed`. `REQUIRED_FIELDS: dict[EntityType,
   frozenset[str]]` holds the fields each type must have (for example Spell: level, school, time, range,
   components, duration); `build()` raises `IncompleteEntity(type, name, missing)` when one is absent. Required
   sets are taken from what the 2014 parsers already always emit, so the refactor cannot start raising on 2014
   books; the fingerprint run confirms it.
6. **Labels as constants.** Each layout class owns its printed labels as class constants (for example
   `Spell2014Layout.LABELS = ("Casting Time", "Range", "Components", "Duration")`,
   `Feat2024Layout.CATEGORIES = ("Origin Feat", "General Feat", "Fighting Style Feat", "Epic Boon Feat")`).
7. **Fingerprint guard.**
   - `tests/fingerprint.py capture|check --cache <dir> [slugs]` runs the extractor on each 2014 book in
     `SOURCE_BY_SLUG` whose OCR is cached and writes `tests/data/fingerprints.json.gz`:
     `{slug: {entity_id: sha256(canonical JSON of type, name, fields, text, checks)}}`.
   - `tests/test_fingerprints.py` reads `BOOKEXTRACTOR_OCR_CACHE`; it compares per book and fails listing added,
     removed and changed ids. Without the env var it is skipped and says so; the gate is that every refactor
     commit runs it with the cache set.
   - Captured once on the pre-refactor commit, before any parser moves. 2024 books are not fingerprinted.
8. **Refactor order.** Enums and registry and builder first (no parser moved, fingerprints green), then one
   parser per commit, smallest and most independent first, the world/sections family last. Each commit: unit
   tests plus fingerprint check green.
9. **2024 layouts.** `Spell2024Layout`, `Feat2024Layout`, `Race2024Layout` (species), `Class2024Layout`,
   `Subclass2024Layout`, each test-first from page fixtures cut from the PHB 2024 OCR cache (a few pages per type,
   stored like the existing `tests/fixtures/ocr`). Score with `bookextractor score xphb` against 5etools; the
   2024 spell classes list (`Sorcerer, Wizard`) is kept as a field.

## Risks / Trade-offs

- **Big refactor of tuned code** → per-parser commits, each gated by the exact fingerprint test; any diff is a
  defect, never "close enough".
- **Fingerprint run is slow** (all 2014 books) → it runs in parallel processes like `fullbook_compare`, and only
  as the per-commit gate, not in the fast unit suite.
- **Hidden coupling through `ctx.cache` and type order** → the registry loop keeps the exact order and cache
  writes; the fingerprint test catches any slip.
- **OCR of the 2024 book differs from the MinerU text used in this design** → layouts are written against
  fixtures cut from the extractor's own OCR cache, not from MinerU output.
- **90% may be out of reach for a type** (for example subclasses split over pages) → report the per-type score
  and the missing names to the owner rather than lowering the bar silently.
