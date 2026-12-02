# Tasks

## 1. Fingerprint guard (before any refactor)

- [x] 1.1 Add `tests/fingerprint.py capture|check` and `tests/test_fingerprints.py` (env `BOOKEXTRACTOR_OCR_CACHE`, skip with a message when unset)
- [x] 1.2 Capture `tests/data/fingerprints.json.gz` for every cached 2014 book on the unchanged extractor and commit it

## 2. Foundations

- [x] 2.1 `EntityType` and `GameSystem` enums; `ALL_TYPES` built from `EntityType`; replace type string literals across the package
- [x] 2.2 `SYSTEM_BY_SOURCE` table and `ParseContext.system`, set in `extract_book`; keep the `phb24`/`dmg24`/`xmm` slugs in `SOURCE_BY_SLUG`
- [x] 2.3 `Layout` protocol, `LAYOUTS` registry with `layout_for` falling back to 2014; `assemble.py` dispatches through it
- [x] 2.4 `EntityBuilder`, `REQUIRED_FIELDS`, `IncompleteEntity`, with unit tests

## 3. Move every parser to layout + builder (one commit each, fingerprints green)

- [x] 3.1 Simple parsers: item, trap, god, vehicle/object, hazard rules, conditions/diseases
- [x] 3.2 Equipment family: weapons, armor, gear
- [x] 3.3 Spell
- [x] 3.4 Feat and background
- [x] 3.5 Race and subrace
- [x] 3.6 Class and subclass
- [x] 3.7 Monster
- [x] 3.8 Rule and world family (plane, faction, location, lore, sections)
- [x] 3.9 Remove the old dispatch and dead helpers; no type or label literal left outside its definition

## 4. Player's Handbook 2024 layouts

- [x] 4.1 Cut PHB 2024 OCR page fixtures (spells, feats, species, classes, subclasses)
- [x] 4.2 `Spell2024Layout` (level/school/classes line, cantrip line, count-less casting time, higher-level slot paragraph)
- [x] 4.3 `Feat2024Layout` (category line)
- [x] 4.4 `Race2024Layout` (species traits box)
- [x] 4.5 `Class2024Layout` (core traits table, features)
- [x] 4.6 `Subclass2024Layout` (`LEVEL N:` feature headings)

## 5. Verification

- [x] 5.1 Full unit suite and fingerprint check green
- [x] 5.2 Score PHB 2024 against 5etools `XPHB`: spells, feats, species, classes, subclasses ≥90%, backgrounds 16/16; report misses
- [x] 5.3 Coverage gate: `fullbook_compare` on the 2014 books shows no coverage rise
- [x] 5.4 Rebuild `book-extractor`, re-run `extract-programmatic` for PHB 2024, compare with the LLM run

## Workflow follow-up

- Archive with `openspec archive extractor-layout-strategies -y`, then run the skill-optimizer finish step.
- Later changes: Monster Manual 2025 and DMG 2024 layouts on the same structure.
