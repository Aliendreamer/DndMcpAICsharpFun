# Tasks

## 1. BastionFacility type

- [x] 1.1 App: `EntityType.BastionFacility`, `BastionFacilityFields` record, generated schema, canonical-text renderer
  and dispatcher entry, `search_entities` and extraction-prompt type lists, tests
- [x] 1.2 Extractor: entity type, required fields, OCR fixtures (Armory/Barrack page, a page with a facility running
  into the next column), `BastionFacility2024Layout`, tests
- [x] 1.3 Roster 29/29 special facilities on `dmg24`; schema validation; fingerprints 0 changed

## 2. 2024 section headings

- [x] 2.1 Measure heading-size tiers on `dmg24`, `phb24`, `mm24` and report
- [x] 2.2 2024 heading-level path for lore and rules, with the dungeon-rooms fixture; 2024 heading-doubt line classification; `dmg24` flags below 656
- [x] 2.3 Gates: fingerprints (2014 unchanged; deliberate `phb24`/`mm24` re-capture if changed), coverage, roster

## 3. Live data

- [x] 3.1 Rebuild the app and `book-extractor`; `extract-programmatic` for `dmg24` (and `phb24`/`mm24` if re-captured)
- [x] 3.2 AI page-image review loop until only a handful of entries need a person
- [x] 3.3 Commit the reviewed canonical files
