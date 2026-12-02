# Extractor Layout Strategies Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Every `Tools/BookExtractor` parser becomes a layout strategy per (entity type, game system) that hands its
pieces to one entity builder, with 2014 output proven identical, then PHB 2024 layouts for spells, feats, species,
classes and subclasses.

**Architecture:** `GameSystem` is resolved once from the book's 5etools source and carried in `ParseContext`. A
registry maps `(EntityType, GameSystem)` to a `Layout` (`find` entries, `read` one entry into an `EntityBuilder`),
falling back to the 2014 layout. A fingerprint test over all 16 cached 2014 books gates every refactor commit.

**Tech Stack:** Python 3.12, pytest, rapidfuzz (already present). No new dependencies.

**Spec:** `openspec/changes/extractor-layout-strategies/specs/extraction-layout-strategies/spec.md`, design in
`openspec/changes/extractor-layout-strategies/design.md`.

## Global Constraints

- Work in `Tools/BookExtractor`; run Python as `.venv/bin/python` from that directory. Full suite:
  `.venv/bin/python -m pytest -q` (about 7 min, 1023 tests passing at start).
- OCR cache on the host: `BOOKEXTRACTOR_OCR_CACHE=/home/aliendreamer/.cache/bookextractor-ocr`
  (`<cache>/<fileHash>/ocr/NNN.json`). PHB 2024 fileHash: `f2ea73369a6c4afbf6a7047249f06e5c51af503d9e42f87fe7a9c2c50aefafea`.
- 2014 output must stay identical: from Task 2 on, every commit runs
  `.venv/bin/python tests/fingerprint.py check --cache $BOOKEXTRACTOR_OCR_CACHE` and it must print `0 changed`.
  Never re-capture fingerprints to make a check pass.
- No loose strings: entity type names only through `EntityType`; game systems only through `GameSystem`; printed
  labels only as class constants of the layout that reads them.
- `EntityType` is an `enum.StrEnum` whose values are exactly today's type strings, so canonical JSON is unchanged.
- `SYSTEM_BY_SOURCE`: `XPHB`, `XDMG`, `XMM` → `GameSystem.DND5E_2024`; any other source (including unknown or none)
  → `GameSystem.DND5E_2014`. `SOURCE_BY_SLUG` keeps `"phb24": "XPHB", "dmg24": "XDMG", "xmm": "XMM"`.
- Code edits through Serena tools; commits on `main`, `git add` specific paths only, message ends with
  `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.
- 2024 target: ≥90% of the 5etools `XPHB` roster found by name for Spell, Feat, Race, Class, Subclass; Background
  16/16.

## Review Focus

1. A type with no 2024 layout on a 2024 book silently returns nothing → falls back to 2014 (backgrounds 16/16) — Task 3 test `test_fallback_to_2014`.
2. A homebrew or unknown source key → `DND5E_2014`, no exception — Task 2 test `test_unknown_source_is_2014`.
3. OCR noise in 2024 headers (`WizARd`, `Id10`, `ld10`, `Evocatlon`) → still parsed — Task 13 test `test_noisy_level_line`.
4. Two-column interleave on 2024 spell pages (Fire Bolt's "Cantrip Upgrade" beside Fireball's header) → not in Fireball's text — Task 13 test `test_fireball_text_excludes_neighbour`.
5. Index tables that list names with a category (PHB 2024 p.199 "Feat / Category" table) → produce no feats — Task 14 test `test_feat_index_table_is_not_feats`.

---

### Task 1: Fingerprint guard

**Files:**
- Create: `tests/fingerprint.py`, `tests/test_fingerprints.py`, `tests/data/fingerprints.json.gz`

**Interfaces:**
- Produces: CLI `tests/fingerprint.py capture|check --cache DIR [slug ...]`; module functions
  `book_fingerprint(cache: str, file_hash: str, slug: str) -> dict[str, str]` and
  `diff(old: dict[str, str], new: dict[str, str]) -> tuple[list[str], list[str], list[str]]` (added, removed, changed ids).

- [ ] **Step 1: Write `tests/test_fingerprints.py`**

```python
def test_diff_names_changed_ids():
    added, removed, changed = diff({"a": "1", "b": "2"}, {"a": "1", "b": "3", "c": "4"})
    assert (added, removed, changed) == (["c"], [], ["b"])

@pytest.mark.skipif(not os.environ.get("BOOKEXTRACTOR_OCR_CACHE"), reason="set BOOKEXTRACTOR_OCR_CACHE to run the 2014 fingerprint gate")
def test_2014_books_unchanged():  # runs check over every book in the data file; assert all three lists empty, message lists ids
```

- [ ] **Step 2: Implement `tests/fingerprint.py`** — reuse `fullbook_compare.file_hash_of` for slug → fileHash and
  its page loading (`load_ocr_page`, sorted `ocr/*.json`). Per book run `extract_book(pages, slug, set(ALL_TYPES))`;
  fingerprint = `{entity["id"]: sha256(json.dumps(entity, sort_keys=True, ensure_ascii=False))}` for every entity
  dict (whole dict: superset of id/type/name/fields/text/checks) plus key `"__left_out__"` hashing
  `json.dumps(result.left_out)`. Books default to every 2014 slug in `SOURCE_BY_SLUG` whose OCR is cached. Run books in
  a `ProcessPoolExecutor` (one process per book, `max_workers=4`). `check` prints per book
  `<slug>: N entities, A added, R removed, C changed` (first 20 ids of each list) and a final `0 changed` line only
  when every list is empty; exit 1 otherwise. Data file: gzip JSON `{slug: {id: hash}}`.
- [ ] **Step 3: Capture on the unchanged extractor and time it**

Run: `.venv/bin/python tests/fingerprint.py capture --cache $BOOKEXTRACTOR_OCR_CACHE` then
`... check ...`. Expected: 16 books captured; check prints `0 changed`. Record the check's wall time in the report.

- [ ] **Step 4: Run `pytest tests/test_fingerprints.py -q` with the env var set** — Expected: PASS.
- [ ] **Step 5: Commit** `test(extractor): fingerprint gate for 2014 book output`

### Task 2: EntityType, GameSystem, system per book

**Files:**
- Create: `bookextractor/systems.py` (`GameSystem`, `SYSTEM_BY_SOURCE`, `system_for(source: str | None) -> GameSystem`),
  `bookextractor/entity_types.py` (`EntityType(StrEnum)`, members named in UPPER_SNAKE, values = today's strings)
- Modify: `bookextractor/parsers/__init__.py` (`ParseContext.system: GameSystem = GameSystem.DND5E_2014`,
  `Parsed.type: EntityType`), `bookextractor/assemble.py` (`ALL_TYPES` = tuple of `EntityType` in today's order;
  set `ctx.system` where `ctx.source` is set), every module holding a type literal
- Test: `tests/test_systems.py`, `tests/test_entity_types.py`

**Interfaces:**
- Produces: `from bookextractor.entity_types import EntityType`; `from bookextractor.systems import GameSystem, system_for`.

- [ ] **Step 1: Tests**

```python
def test_2024_sources(): assert {system_for(s) for s in ("XPHB", "XDMG", "XMM")} == {GameSystem.DND5E_2024}
def test_2014_source(): assert system_for("PHB") is GameSystem.DND5E_2014
def test_unknown_source_is_2014(): assert system_for(None) is system_for("HOMEBREW") is GameSystem.DND5E_2014
def test_all_types_order_unchanged(): assert [str(t) for t in ALL_TYPES] == [<today's ALL_TYPES strings, copied verbatim>]
def test_no_type_literals():  # ast-scan bookextractor/**/*.py except entity_types.py: no str Constant equal to an EntityType value
```

`test_no_type_literals` may list allowed exceptions only where the string is printed book text, not a type
(for example the word "Spell" in a label regex); each exception carries a comment saying why.

- [ ] **Step 2: Implement, replacing every type literal** (comparisons, dict keys, `Parsed(type=...)`).
- [ ] **Step 3: Unit suite green + fingerprint `0 changed`.**
- [ ] **Step 4: Commit** `refactor(extractor): EntityType and GameSystem enums`

### Task 3: Layout protocol, registry, builder

**Files:**
- Create: `bookextractor/layouts/__init__.py` (`Block`, `Layout`, `LAYOUTS`, `register`, `layout_for`, `parse_with`),
  `bookextractor/builder.py` (`EntityBuilder`, `REQUIRED_FIELDS`, `IncompleteEntity`)
- Modify: `bookextractor/assemble.py` (replace `_PARSERS` dispatch with `parse_with(layout_for(t, ctx.system), body, ctx)`)
- Test: `tests/test_layouts.py`, `tests/test_builder.py`

**Interfaces:**
- Produces:

```python
@dataclass
class Block:            # one entry's span in the body, plus whatever `find` already worked out
    start: int
    end: int
    lines: list[Line]
    meta: dict = field(default_factory=dict)

class Layout(Protocol):
    entity_type: EntityType
    system: GameSystem
    def find(self, body: list[Line], ctx: ParseContext) -> list[Block]: ...
    def read(self, block: Block, ctx: ParseContext) -> list[EntityBuilder]: ...  # a block may yield variants

def register(layout: Layout) -> Layout
def layout_for(t: EntityType, system: GameSystem) -> Layout   # exact, else (t, DND5E_2014), else KeyError
def parse_with(layout: Layout, body: list[Line], ctx: ParseContext) -> list[Parsed]
    # = [b.build() for blk in layout.find(body, ctx) for b in layout.read(blk, ctx)]

class EntityBuilder:
    def __init__(self, t: EntityType) -> None
    named(name) / field(key, value) / fields(dict) / text(str) / lines(list[Line]) / check(Check) / checks(list)
        / variant_of(str | None) / table_row(bool) / category_raw(str)   -> EntityBuilder (fluent)
    def build(self) -> Parsed   # raises IncompleteEntity(t, name, missing: frozenset[str])
REQUIRED_FIELDS: dict[EntityType, frozenset[str]]
```

- Transitional: `FunctionLayout(entity_type, system, fn)` wraps today's parse function — `find` returns one
  whole-body `Block`, `read` returns `[EntityBuilder.of(p) for p in fn(block.lines, ctx)]` (`of` copies a `Parsed`).
  Every type is registered through it in this task; Tasks 4–11 replace them; Task 12 deletes `FunctionLayout`.

- [ ] **Step 1: Tests**

```python
def test_exact_layout_wins(): register(stub(SPELL, DND5E_2024)); assert layout_for(SPELL, DND5E_2024) is that stub
def test_fallback_to_2014(): assert layout_for(EntityType.BACKGROUND, GameSystem.DND5E_2024).system is GameSystem.DND5E_2014
def test_build_missing_required_field(): with pytest.raises(IncompleteEntity) as e: EntityBuilder(SPELL).named("X").fields({"school": "V"}).build()
    assert "level" in e.value.missing and "X" in str(e.value)
def test_build_round_trips_parsed(): assert EntityBuilder.of(p).build() == p   # every Parsed attribute
```

(Registry tests use a fresh registry fixture so stubs never leak into the real one.)

- [ ] **Step 2: Derive `REQUIRED_FIELDS`** — add `fingerprint.py field-stats` printing, per type over the 16 books,
  the field keys present in every entity of that type; copy that set into `REQUIRED_FIELDS` verbatim (types with
  none map to `frozenset()`). This guarantees `build()` never raises on 2014 output.
- [ ] **Step 3: Implement; switch `assemble.py` to the registry** keeping the `ALL_TYPES` loop order and every
  `ctx.cache` write exactly where it is.
- [ ] **Step 4: Unit suite green + fingerprint `0 changed`.**
- [ ] **Step 5: Commit** `refactor(extractor): layout registry and entity builder`

### Tasks 4–11: Move each parser family to a 2014 layout (one task, one commit each)

For each family: create `bookextractor/layouts/<family>.py` holding `<Type>2014Layout` classes (registered),
move the module's printed labels and header regexes into class constants, split today's code into `find`
(entry spans; carry computed state in `Block.meta`) and `read` (one entry → builder(s)), and keep the module's
`*_checks` functions and public `parse_*` names working (they delegate to `parse_with`) so existing tests keep
passing unchanged. Delete the `FunctionLayout` registration for those types. Each task: existing tests for the
family green, full suite green, fingerprint `0 changed`, commit `refactor(extractor): <family> layouts`.

| Task | Family | Modules | Types |
| --- | --- | --- | --- |
| 4 | Simple | `item.py`, `trap.py`, `god.py`, `vehicle_object.py`, `hazard_rules.py` | MagicItem, Trap, God, VehicleMount, Object, DiseasePoison, Condition |
| 5 | Equipment | `equipment.py`, `gear.py` | Weapon, Armor, Item |
| 6 | Spell | `spell.py` | Spell |
| 7 | Feat, background | `feat.py`, `background.py` | Feat, Background |
| 8 | Race | `race.py` (+ `_races` in `assemble.py`) | Race, Subrace |
| 9 | Class | `charclass.py`, `subclass.py`, `charcommon.py` | Class, Subclass |
| 10 | Monster | `monster.py` | Monster |
| 11 | World | `rule.py`, `world.py`, `sections.py` (+ `_world` in `assemble.py`) | Rule, Plane, Faction, Location, Lore |

Shared helpers used across families (`charcommon`, `sections`, `monster._ENTRY`, `_join_text` …) stay functions
imported by layouts. Where today's code finds and reads in one interleaved pass, `find` may compute the full
per-entry result into `Block.meta` and `read` turn it into builders — output identity outranks a purer split.

### Task 12: Remove the transition

**Files:** Modify `bookextractor/layouts/__init__.py`, `bookextractor/assemble.py`; Test `tests/test_layouts.py`

- [ ] **Step 1: Test** `test_every_type_has_a_real_2014_layout` — for each `EntityType` in `ALL_TYPES`,
  `layout_for(t, DND5E_2014)` exists and is not a `FunctionLayout` (then delete the class and the test's import of it
  in Step 2, asserting instead `type(layout).__module__.startswith("bookextractor.layouts.")`).
- [ ] **Step 2: Delete `FunctionLayout`, `_PARSERS` leftovers and helpers no longer referenced** (Serena
  `find_referencing_symbols` before each delete).
- [ ] **Step 3: Unit suite + `test_no_type_literals` + fingerprint `0 changed`; commit** `refactor(extractor): drop transitional parser dispatch`

### Task 13: PHB 2024 fixtures, roster tool, Spell2024Layout

**Files:**
- Create: `tests/fixtures/ocr/phb24/NNN.json` (copied from the cache: pages 273, 274 spells; 199, 200 feats;
  187, 188 species; 163–166 Wizard class; 173 Evoker), rows in `tests/fixtures/PAGES.md`,
  `tools/roster_compare.py` (from the controller's scratch `compare.py`: `roster_compare.py <5etools dir> <SOURCE> <file.json> [<file2.json>]`),
  `bookextractor/layouts/spell2024.py`, `tests/test_spell2024.py`

**Interfaces:**
- Consumes: Task 6's `Spell2014Layout` helpers (`_time_field`, `_range_field`, `_components_field`, `_duration_field`).
- Produces: `Spell2024Layout` registered for `(SPELL, DND5E_2024)`; constants `LEVEL_LINE` (`Level N <School> (<Classes>)`),
  `CANTRIP_LINE` (`<School> Cantrip (<Classes>)`), `HIGHER_LEVEL = "Using a Higher-Level Spell Slot."`,
  `CANTRIP_UPGRADE = "Cantrip Upgrade."`; field `classes` (list of class names as printed).

- [ ] **Step 1: Tests** (pages loaded with `load_ocr_page`, parsed with `ParseContext(slug="phb24", source="XPHB", system=DND5E_2024, ...)`)

```python
def test_fireball():  # level 3, school "V", classes ["Sorcerer", "Wizard"], time [{"number": 1, "unit": "action"}],
                      # range 150 feet point, components v/s/m with "a ball of bat guano and sulfur", duration instant
def test_cantrip():   # Fire Bolt: level 0, school "V"
def test_noisy_level_line(): assert _level_line_2024("Level 3 Evocatlon (Sorcerer, WizARd)")[:2] == (3, "V")
def test_fireball_text_excludes_neighbour(): assert "Cantrip Upgrade" not in fireball.text
def test_higher_level_paragraph_is_an_entry():  # "Using a Higher-Level Spell Slot." lands in entriesHigherLevel like 2014's "At Higher Levels."
```

- [ ] **Step 2: Implement** — 2024 casting times have no count (`Action`, `Bonus Action`, `Reaction, which you take when …`,
  `1 minute`, `Action or Ritual`): number defaults to 1; a trailing `or Ritual` sets `meta.ritual`.
- [ ] **Step 3: Whole-book check** — extract PHB 2024 from the cache
  (`.venv/bin/python -m bookextractor extract "../../books/_OceanofPDF.com_Dungeons_and_Dragons_Players_Handbook_2024_-_Wizards_of_the_Coast.pdf" --slug phb24 --cache $BOOKEXTRACTOR_OCR_CACHE --out $TMPDIR/phb24.json`)
  then `tools/roster_compare.py ../../5etools XPHB $TMPDIR/phb24.json`. Expected: Spell ≥ 352/391. Report the number and
  the first 30 missing names.
- [ ] **Step 4: Unit suite + fingerprint `0 changed`; commit** `feat(extractor): PHB 2024 spell layout`

### Task 14: Feat2024Layout

**Files:** Create `bookextractor/layouts/feat2024.py`, `tests/test_feat2024.py`

- Produces: `Feat2024Layout`; `CATEGORIES = ("Origin Feat", "General Feat", "Fighting Style Feat", "Epic Boon Feat")`;
  field `category` (one of `O`, `G`, `FS`, `EB`, 5etools codes); a printed `(Prerequisite: …)` after the category goes to `prerequisite`.
- [ ] **Step 1: Tests** `test_alert` (category `O`, two named benefits in entries), `test_general_feat_prerequisite`,
  `test_feat_index_table_is_not_feats` (page 199's `Feat / Category` table yields no feat entities).
- [ ] **Step 2: Implement; Step 3: whole-book roster** — Feat ≥ 70/77, Background still 16/16.
- [ ] **Step 4: Unit suite + fingerprint; commit** `feat(extractor): PHB 2024 feat layout`

### Task 15: Race2024Layout (species)

**Files:** Create `bookextractor/layouts/race2024.py`, `tests/test_race2024.py`

- Produces: `Race2024Layout` for `(RACE, DND5E_2024)`; `TRAITS_BOX = "<Name> Traits"`, labels
  `CREATURE_TYPE = "Creature Type"`, `SIZE = "Size"`, `SPEED = "Speed"`; fields `creatureTypes`, `size`, `speed` in the
  2014 Race field shapes; each `<Trait>.` paragraph after `As a <Name>, you have these special traits.` is an entry.
  A 2024 book yields no Subrace entities (lineages stay inside their species' entries).
- [ ] **Step 1: Tests** `test_dwarf` (Humanoid, size M, speed 30, entries include Darkvision 120 and Dwarven Resilience),
  `test_two_column_box_text_order` (the description lines interleaved with the box are not in the box fields).
- [ ] **Step 2: Implement; Step 3: whole-book roster** — Race ≥ 9/10.
- [ ] **Step 4: Unit suite + fingerprint; commit** `feat(extractor): PHB 2024 species layout`

### Task 16: Class2024Layout

**Files:** Create `bookextractor/layouts/class2024.py`, `tests/test_class2024.py`

- Produces: `Class2024Layout`; reads the `Core <Class> Traits` table (Primary Ability, Hit Point Die, Saving Throw
  Proficiencies, Skill Proficiencies, Weapon Proficiencies, Armor Training, Starting Equipment) into the 2014 Class
  field shapes, and `Level N: <Feature>` headings into `classFeatures` refs (`"<Feature>|<Class>||<N>"`, as 2014).
- [ ] **Step 1: Tests** `test_wizard_core_traits` (hit die d6, saves Int/Wis), `test_wizard_features_have_levels`
  (Spellcasting at 1, Arcane Recovery at 1, Scholar at 2).
- [ ] **Step 2: Implement; Step 3: whole-book roster** — Class 12/12 (≥90% of 12 is 11; aim for 12).
- [ ] **Step 4: Unit suite + fingerprint; commit** `feat(extractor): PHB 2024 class layout`

### Task 17: Subclass2024Layout

**Files:** Create `bookextractor/layouts/subclass2024.py`, `tests/test_subclass2024.py`

- Produces: `Subclass2024Layout`; a subclass starts at a heading followed by its tagline heading (Evoker → "Create
  Explosive Elemental Effects") on the class's subclass pages; `LEVEL N: <Feature>` headings become
  `subclassFeatures` refs with `className` set from the enclosing class chapter.
- [ ] **Step 1: Tests** `test_evoker` (className Wizard, features at 3, 6, 10, 14), `test_level_heading_not_a_subclass`
  (`LEVEL` / `LEVEL 3: …` never starts a subclass).
- [ ] **Step 2: Implement; Step 3: whole-book roster** — Subclass ≥ 44/48.
- [ ] **Step 4: Unit suite + fingerprint; commit** `feat(extractor): PHB 2024 subclass layout`

### Task 18: Verification (controller)

- [ ] Full unit suite, `test_no_type_literals`, fingerprint `0 changed`.
- [ ] Roster table for PHB 2024 (all types) against the targets; misses listed per type for the owner.
- [ ] Coverage gate: `tests/fullbook_compare.py --cache $BOOKEXTRACTOR_OCR_CACHE --ref 157079d6` on the 16 2014 books — no `coverage ROSE`.
- [ ] Rebuild `book-extractor` (`docker compose -f docker-compose.yml up -d --build book-extractor`, only after the
  DMG 2024 LLM run has finished), run `extract-programmatic` for PHB 2024 (book id 19), compare with the LLM run.
- [ ] Tick `tasks.md`.
