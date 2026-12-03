# Tasks

## 1. BastionFacility type

- [ ] 1.1 App: `EntityType.BastionFacility`, `BastionFacilityFields` record, generated schema, canonical-text renderer
  and dispatcher entry, `search_entities` and extraction-prompt type lists, tests
- [ ] 1.2 Extractor: entity type, required fields, OCR fixtures (Armory/Barrack page, a page with a facility running
  into the next column), `BastionFacility2024Layout`, tests
- [ ] 1.3 Roster 29/29 special facilities on `dmg24`; schema validation; fingerprints 0 changed

## 2. 2024 section headings

- [ ] 2.1 Measure heading-size tiers on `dmg24`, `phb24`, `mm24` and report
- [ ] 2.2 2024 heading-level path for lore and rules, with the dungeon-rooms fixture; `dmg24` flags ≤150
- [ ] 2.3 Gates: fingerprints (2014 unchanged; deliberate `phb24`/`mm24` re-capture if changed), coverage, roster

## 3. Live data

- [ ] 3.1 Rebuild the app and `book-extractor`; `extract-programmatic` for `dmg24` (and `phb24`/`mm24` if re-captured)
- [ ] 3.2 AI page-image review loop until only a handful of entries need a person
- [ ] 3.3 Commit the reviewed canonical files
