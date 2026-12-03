# Tasks

## 1. Groundwork

- [x] 1.1 Promote the private 2014 helpers imported by the 2024 layouts to public names in their owning or shared modules;
  fingerprints 0 changed
- [x] 1.2 `REQUIRED_FIELDS` keyed by `(EntityType, GameSystem)` with `required_fields()` falling back to 2014; the builder
  uses the context's system

## 2. Monster 2025 layout

- [x] 2.1 Cut Monster Manual 2025 OCR fixtures (Barbed Devil, a dragon page with several blocks, a page with Bonus
  Actions and Legendary Actions, a two-column page) and `phb24` summon-block pages
- [x] 2.2 `Monster2024Layout`: find blocks, read header, ability table (saves), property lines, CR, sections
- [x] 2.3 Schema validation test, roster scores (`XMM` ≥453/503, `XPHB` monsters ≥13/15), fingerprint and coverage gates,
  deliberate `phb24` re-capture

## 3. Live data

- [x] 3.1 Rebuild `book-extractor`; `extract-programmatic` for `mm24` (after saving a copy of the LLM files) and `phb24`
- [x] 3.2 AI page-image review loop on both books until only a handful of entries need a person
- [x] 3.3 Commit the reviewed canonical files
