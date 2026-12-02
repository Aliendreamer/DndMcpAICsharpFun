# Tasks

## 1. Fingerprint guard (before any refactor)

- [ ] 1.1 Add `tests/fingerprint.py capture|check` and `tests/test_fingerprints.py` (env `BOOKEXTRACTOR_OCR_CACHE`, skip with a message when unset)
- [ ] 1.2 Capture `tests/data/fingerprints.json.gz` for every cached 2014 book on the unchanged extractor and commit it

## 2. Foundations

- [ ] 2.1 `EntityType` and `GameSystem` enums; `ALL_TYPES` built from `EntityType`; replace type string literals across the package
- [ ] 2.2 `SYSTEM_BY_SOURCE` table and `ParseContext.system`, set in `extract_book`; keep the `phb24`/`dmg24`/`xmm` slugs in `SOURCE_BY_SLUG`
- [ ] 2.3 `Layout` protocol, `LAYOUTS` registry with `layout_for` falling back to 2014; `assemble.py` dispatches through it
- [ ] 2.4 `EntityBuilder`, `REQUIRED_FIELDS`, `IncompleteEntity`, with unit tests

## 3. Move every parser to layout + builder (one commit each, fingerprints green)

- [ ] 3.1 Simple parsers: item, trap, god, vehicle/object, hazard rules, conditions/diseases
- [ ] 3.2 Equipment family: weapons, armor, gear
- [ ] 3.3 Spell
- [ ] 3.4 Feat and background
- [ ] 3.5 Race and subrace
- [ ] 3.6 Class and subclass
- [ ] 3.7 Monster
- [ ] 3.8 Rule and world family (plane, faction, location, lore, sections)
- [ ] 3.9 Remove the old dispatch and dead helpers; no type or label literal left outside its definition

## 4. Player's Handbook 2024 layouts

- [ ] 4.1 Cut PHB 2024 OCR page fixtures (spells, feats, species, classes, subclasses)
- [ ] 4.2 `Spell2024Layout` (level/school/classes line, cantrip line, count-less casting time, higher-level slot paragraph)
- [ ] 4.3 `Feat2024Layout` (category line)
- [ ] 4.4 `Race2024Layout` (species traits box)
- [ ] 4.5 `Class2024Layout` (core traits table, features)
- [ ] 4.6 `Subclass2024Layout` (`LEVEL N:` feature headings)

## 5. Verification

- [ ] 5.1 Full unit suite and fingerprint check green
- [ ] 5.2 Score PHB 2024 against 5etools `XPHB`: spells, feats, species, classes, subclasses ≥90%, backgrounds 16/16; report misses
- [ ] 5.3 Coverage gate: `fullbook_compare` on the 2014 books shows no coverage rise
- [ ] 5.4 Rebuild `book-extractor`, re-run `extract-programmatic` for PHB 2024, compare with the LLM run

## Workflow follow-up

- Archive with `openspec archive extractor-layout-strategies -y`, then run the skill-optimizer finish step.
- Later changes: Monster Manual 2025 and DMG 2024 layouts on the same structure.
