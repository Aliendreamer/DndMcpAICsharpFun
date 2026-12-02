# Monster Manual 2025 Layout Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Read 2025 monster stat blocks programmatically (Monster Manual 2025 and the 2024 Player's Handbook summons) on
the layout registry, after making the 2014 helpers the 2024 layouts use public and keying required fields by system.

**Architecture:**

- A new `Monster2024Layout` is registered for `(MONSTER, DND5E_2024)`.
  - It finds each block by its size-type-alignment line followed by `AC` and `Initiative`.
  - It reads the block into the existing 2014 Monster field shape, reusing the 2014 monster helpers.
- `REQUIRED_FIELDS` is keyed by `(type, system)` and falls back to the 2014 entry.
- Private 2014 names imported by the 2024 layouts become public.

**Tech Stack:** Python 3 (`Tools/BookExtractor`, `.venv`), pytest, jsonschema, rapidfuzz, the existing OCR page model.

**Spec:** `openspec/changes/extractor-monster-2025-layout/specs/extraction-monster-2025/spec.md`. The design is in
`design.md` in the same folder.

## Global Constraints

- 2014 output identical: run `tests/fingerprint.py check --cache /home/aliendreamer/.cache/bookextractor-ocr`.
  - It must print `0 changed` for the 16 2014 books.
  - `phb24` may only gain Monster ids. Task 5 re-captures it on purpose.
- Canonical format unchanged: every Monster's `fields` validates against `Schemas/canonical/MonsterFields.schema.json`
  (`additionalProperties: false`). `Initiative` and `Gear` stay in the text only.
- No loose strings (ruling R9 from the previous change):
  - every printed label, regex and geometry factor is a named module constant, aliased as a class attribute on the
    layout;
  - no duplicated constants across modules.
- Scores come from `tools/roster_compare.py ../../5etools <SOURCE> <file.json>`. Never tune against individual 5etools
  texts.
- Targets: `XMM` Monster ≥453/503; `XPHB` Monster ≥13/15.
- Unreadable numbers fail a named check. They are never guessed.
- Between columns and pages, skip the other column's lines; never stop at them. Every exclusion test also asserts the
  entry's own text is present.
- OCR caches:
  - MM 2025: `~/.cache/bookextractor-ocr/401204932d8cd442bfdf845448c8013d5050f91bc89f2724cd40452015cfbe8c/ocr`
    (390 pages).
  - PHB 2024: `…/f2ea73369a6c4afbf6a7047249f06e5c51af503d9e42f87fe7a9c2c50aefafea/ocr`.
- The whole-book run for mm24:
  `.venv/bin/python -m bookextractor extract "../../books/Monster Manual_2024.pdf" --slug mm24 --cache $BOOKEXTRACTOR_OCR_CACHE --out $TMPDIR/mm24.json`.

## Review Focus

- Several stat blocks on one page, such as dragon ages or an NPC family. Each must be its own entity, with nothing from
  the next block. Pinned in Task 4.
- An ability table whose six names OCR as garbage (`Srn`, `lrr`, `Cxr`) or split across lines. Every score and save must
  still be read, or a check must fail. Pinned in Task 3.
- A block that starts at the bottom of one column and continues in the next column or on the next page. It must be one
  complete entity. Pinned in Task 4.
- Lore text and the `Habitat …; Treasure …` line printed beside a block must not land inside the block's sections.
  Pinned in Task 4.
- The 2014 books must not move, and the existing `phb24` entities must not change. Pinned in Tasks 1, 2 and 5.

---

### Task 1: Public helpers for the 2024 layouts

**Files:**
- Modify:
  - `bookextractor/parsers/spell.py`, `race.py`, `charclass.py`, `charcommon.py`, `subclass.py`, `feat.py`, `monster.py`;
  - `bookextractor/layouts/spell2024.py`, `feat2024.py`, `race2024.py`, `class2024.py`, `subclass2024.py`.
- Create: `bookextractor/parsers/text.py`.
- Test: `tests/test_layouts.py`.

**Interfaces:**
- Produces:
  - every name the 2024 layouts import from a 2014 parser module is public (no leading underscore);
  - `parsers/text.py` exports `join_text` (from `monster._join_text`) and `tidy_case`, the single definition behind both
    `race.tidy_case` and `subclass._tidy_case`. Check first that the two are identical; if they differ, keep both and
    report.
- The names to promote, with the `_` dropped:
  - `spell`: `_school _time_field _range_field _paragraphs _num _name _header _duration_field _components_field _collect_body _PAGE_FURNITURE _ORD`
  - `race`: `_traits_name _speed_check _size_check _size _num _TRAITS_MAX_WORDS _TRAITS_HEADING _TRAIT _RACIAL_WORD _LABEL_MAX_WORDS _DARKVISION_LABEL`
  - `feat`: `_ability`
  - `charcommon`: `_ORD_DIGIT`
  - `charclass`: `_ref _base _ref_name _majority_spelling _items _abilities _SECTION_MATCH _NUMBER_WORDS _NONE _NAME_MATCH _ITEM_SPLIT _HEADING_MAX_WORDS _FIRST_GRANT _EMPTY_CELLS`
  - `subclass`: `_tidy_case _short_name _parent_known _levels_match`
  - `monster`: `_join_text _lab`
  - Also any other `<module>._<name>` the 2024 layouts import. Find them with the grep in Step 1.

- [ ] **Step 1: Test** `test_2024_layouts_import_no_private_2014_names`. For each `bookextractor/layouts/*2024.py`, read
  the source and assert no match of `r"\b(spell|race|feat|charclass|charcommon|subclass|monster|background|equipment|gear)\._[A-Za-z]"`
  and no `from ..parsers.X import _name`.
- [ ] **Step 2: Run it.** Expected: FAIL, listing the private names.
- [ ] **Step 3: Rename.** Use Serena `rename_symbol` where it works. Otherwise use `replace_content`, after
  `search_for_pattern` finds every use in `bookextractor/` and `tests/`. Update the 2014 call sites too; keep no
  private aliases. Move `join_text` and `tidy_case` into `parsers/text.py` and import them where they were used.
- [ ] **Step 4: Gate.**
  - Full suite `.venv/bin/python -m pytest -q` green.
  - The fingerprint check prints `0 changed` for all 17 books.
- [ ] **Step 5: Commit** `refactor(extractor): public helpers for the 2024 layouts`.

### Task 2: Required fields per game system

**Files:**
- Modify: `bookextractor/builder.py`, `bookextractor/layouts/__init__.py` (`parse_with`), and every `REQUIRED_FIELDS`
  reader.
- Test: `tests/test_builder.py`.

**Interfaces:**
- Consumes: `GameSystem`, `EntityType`, and `ParseContext.system`.
- Produces:
  - `REQUIRED_FIELDS: dict[tuple[EntityType, GameSystem], frozenset[str]]`, holding today's sets under
    `(type, DND5E_2014)`;
  - `required_fields(t: EntityType, system: GameSystem) -> frozenset[str]`, which falls back to `(t, DND5E_2014)`;
  - `EntityBuilder.build(system: GameSystem = GameSystem.DND5E_2014)`. `parse_with` passes `ctx.system`.
- [ ] **Step 1: Tests.**
  - `test_required_fields_fall_back_to_2014`: `required_fields(SPELL, DND5E_2024) == required_fields(SPELL, DND5E_2014)`.
  - `test_a_2024_requirement_overrides`: monkeypatch a `(FEAT, DND5E_2024)` entry. A 2024 feat missing a 2014-only
    field then builds; the same entity built for 2014 raises `IncompleteEntity`.
- [ ] **Step 2: Run.** Expected: FAIL.
- [ ] **Step 3: Implement.** Add no 2024 entries; the design says none is needed yet.
- [ ] **Step 4: Gate.** Full suite green, fingerprint `0 changed` for 17 books.
- [ ] **Step 5: Commit** `refactor(extractor): required fields per game system`.

### Task 3: Monster2024Layout — header, abilities, properties, CR

**Files:**
- Create:
  - `bookextractor/layouts/monster2024.py`;
  - `tests/test_monster2024.py`;
  - fixtures `tests/fixtures/ocr/mm24/033.json` (Barbed Devil) and two more pages with `Bonus Actions` and
    `Legendary Actions`, picked from MM pages 8–42. Add a row for each in `tests/fixtures/PAGES.md`.
- Modify: `bookextractor/layouts/__init__.py` (`_register_families`).

**Interfaces:**
- Consumes:
  - the public 2014 monster helpers from Task 1;
  - `required_fields` from Task 2;
  - `load_ocr_page`, `reading_order`, `ParseContext(slug="mm24", source="XMM", system=DND5E_2024, …)`.
- Produces:
  - `Monster2024Layout`, registered for `(MONSTER, DND5E_2024)`;
  - `read_monster_2024(block, ctx) -> EntityBuilder`;
  - `ability_table(lines) -> dict[str, tuple[int|None, int|None, int|None]]`, mapping each ability to (score, mod,
    save);
  - constants `SIZE_TYPE_LINE`, `INITIATIVE_LABEL = "Initiative"`, `CR_LINE` (`CR <cr> (XP <n>; PB +<n>)`),
    `ABILITY_NAMES = ("Str", "Dex", "Con", "Int", "Wis", "Cha")`, and `SECTION_HEADS = ("Traits", "Actions",
    "Bonus Actions", "Reactions", "Legendary Actions")`.
- [ ] **Step 1: Tests.**
  - `test_barbed_devil`:
    - `size == ["M"]`;
    - `type` is fiend with the devil tag, in the 2014 shape;
    - `alignment` is lawful evil, in the 2014 shape;
    - AC 15, `hp` average 110 with formula `13d8 + 52`;
    - speed walk 30, climb 30;
    - `str == 16`, `save["str"] == "+6"`;
    - `cr == "5"`;
    - the traits include Barbed Hide.
  - `test_ability_table_reads_ocr_noise`: on the p33 lines (`Srn '16 +3 +6`, `lrr '12 +l +l`), all six scores are read.
  - `test_unreadable_score_fails_a_check`: a synthetic table with one score unreadable leaves that score `None` and
    fails a named check (`abilities-read`).
  - `test_initiative_and_habitat_stay_in_text`: `"Initiative +3"` is in the text and no field holds it.
  - `test_monster_fields_validate`: `jsonschema.validate` against `MonsterFields` for each fixture monster.
- [ ] **Step 2: Run.** Expected: FAIL.
- [ ] **Step 3: Implement** `find` and `read`.
  - Find a block by its size-type-alignment line followed within 4 lines by `AC`, then `Initiative`. The name is the
    nearest heading line above it.
  - Read the ability table by the fixed order of `ABILITY_NAMES`, matched fuzzily, then three signed numbers per name.
    Normalise `l`/`I` to 1, `O` to 0, and a leading `'` to nothing, using the shared digit map. Any other noise is
    unreadable.
- [ ] **Step 4: Gate.**
  - Full suite green.
  - Fingerprint `0 changed` for the 16 2014 books.
  - phb24 may add Monster ids; do not re-capture it yet.
- [ ] **Step 5: Commit** `feat(extractor): 2025 monster stat block header and abilities`.

### Task 4: Monster2024Layout — sections, several blocks, columns and pages

**Files:**
- Modify: `bookextractor/layouts/monster2024.py`.
- Test: `tests/test_monster2024.py`.
- Fixtures: a dragon page with several blocks (from MM 258/259), and a page where a block continues into the next
  column or page.

**Interfaces:**
- Consumes: Task 3.
- Produces:
  - sections filled into `trait`, `action`, `bonus`, `reaction` and `legendary` (plus `legendaryHeader`), in the 2014
    entry shape;
  - block end at the next block's name, the next lore heading, or the page and column reach rule.
- [ ] **Step 1: Tests.**
  - `test_sections`: on the Bonus/Legendary fixture, every section is filled, `bonus` is separate from `action`, and the
    legendary intro sentence is in `legendaryHeader`.
  - `test_several_blocks_on_one_page`: each dragon block is its own entity. Its text holds its own name and AC. It does
    not hold the next block's name.
  - `test_block_across_columns`: the continued block holds the text from the next column. A line from the other column's
    lore is absent, and the block's own last action is present.
  - `test_lore_beside_block_not_in_sections`: the `Habitat` line and the lore paragraph next to the block are not in any
    section entry.
- [ ] **Step 2: Run.** Expected: FAIL.
- [ ] **Step 3: Implement.**
- [ ] **Step 4: Whole-book score.** Extract mm24 (command in Global Constraints) and run
  `tools/roster_compare.py ../../5etools XMM $TMPDIR/mm24.json`. Expected: Monster ≥453/503. If it falls short, report
  the score and the missing names grouped by diagnosis, and return DONE_WITH_CONCERNS. Also validate every Monster
  against the schema, and report the count of invalid ones, which must be 0.
- [ ] **Step 5: Gate.** Full suite green; fingerprint `0 changed` for the 16 2014 books.
- [ ] **Step 6: Commit** `feat(extractor): 2025 monster sections and block bounds`.

### Task 5: Player's Handbook 2024 summons and deliberate re-capture

**Files:**
- Test: `tests/test_monster2024.py`, plus fixtures from phb24 OCR page 345 and one summon-spell page among 240, 272 and
  278.
- Modify: `tests/data/fingerprints.json.gz`, by re-capturing phb24 only.

**Interfaces:**
- Consumes: Tasks 3–4.
- [ ] **Step 1: Tests.**
  - `test_phb24_summon_block`: a summon creature on p345 parses with AC, HP, CR and actions, and is schema-valid.
  - `test_summon_spell_page_block`: the stat block inside a summon spell's page becomes a Monster. The spell's own text
    must still hold everything it held before. Compare the `phb24` Spell text before and after.
- [ ] **Step 2: Whole-book check.**
  - Extract phb24.
  - Roster: `XPHB` Monster ≥13/15. All other types stay unchanged: Spell 387, Feat 75, Race 10, Class 12, Subclass 48,
    Background 16.
  - Fingerprint check on phb24: the only differences may be added Monster ids, with 0 changed and 0 removed. Any changed
    id means a defect; report it.
  - Unheld lines must not rise above 10 of 17528. Use the Task 16 method from the previous change.
- [ ] **Step 3: Re-capture.** Run `tests/fingerprint.py capture phb24 --cache …`, then check that all 17 books show
  `0 changed`.
- [ ] **Step 4: Gate.** Full suite green.
- [ ] **Step 5: Commit** `feat(extractor): 2024 Player's Handbook summon creatures; re-capture phb24 fingerprints`. Say
  in the body that the re-capture is deliberate and adds N Monsters.

### Task 6: Live data and review (controller)

- [ ] Run the coverage gate: `tests/fullbook_compare.py --cache … --ref 2dd4fdea` on the 16 2014 books shows no
  `coverage ROSE`.
- [ ] Copy the uncommitted LLM `books/canonical/mm24*.json` files to the scratchpad. Rebuild `book-extractor`.
  Run `extract-programmatic` for book 21 (mm24), then for book 19 (phb24).
- [ ] Run the roster on the live files. Run the AI review loop on mm24, and on the new phb24 Monsters, until only a
  handful of entries need a person.
- [ ] Commit the canonical files and tick `tasks.md`.
