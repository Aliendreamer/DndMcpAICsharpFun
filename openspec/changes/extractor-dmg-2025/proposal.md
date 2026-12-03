# Proposal

## Why

The 2024 Dungeon Master's Guide (`XDMG`, slug `dmg24`) has only an uncommitted LLM extraction (498 entities, 139 of 435
magic items), outside the programmatic pipeline. Run today, the programmatic extractor finds the magic items, but its
2014 section reader flags 618 of 642 lore sections. The book's bastion facilities have no entry type, so the chat cannot
answer "what does a Workshop do?" from a typed entry.

## What Changes

- A new entity type `BastionFacility`, end to end:
  - the extractor reads each facility block (`Level N Bastion Facility`, Prerequisite, Space, Hirelings, Order) into
    typed fields, with its description and order sections as text;
  - the app gets the type, its field record (canonical schema generated from it), its canonical-text renderer and its
    place in the `search_entities` type list and the LLM extraction prompt's type list.
- A 2024 section reader for lore and rules, so the 2024 DMG's chapters, tables and sidebars split with correct heading
  levels.
- The 2024 DMG is extracted programmatically in the app (replacing the uncommitted LLM run) and goes through the AI
  page-image review loop.
- Not in this change:
  - other 2024 books' bastion content, and the 5etools import of facilities;
  - changes to magic item extraction beyond what the review finds (the 2014 layout already finds every printed item);
  - the chat persona or eval.

## Capabilities

### New Capabilities

- `bastion-facility-entities`: the BastionFacility entity type: its fields, how the extractor reads the 2024 facility
  block, and how the app stores, renders and searches it.
- `extraction-dmg-2025`: how the programmatic extractor reads the 2024 Dungeon Master's Guide sections, and the bar it
  must reach on that book.

### Modified Capabilities

(none)

## Impact

- Code:
  - `Tools/BookExtractor/bookextractor/` (entity type, new facility layout, 2024 section reader) and its tests;
  - `Domain/Entities/EntityType.cs`, `Domain/Entities/Fields/BastionFacilityFields.cs`,
    `Features/Entities/CanonicalText/` (renderer and dispatcher), `Features/Mcp/DndMcpTools.cs`,
    `Features/Ingestion/EntityExtraction/ExtractionPromptBuilder.cs`, and their tests;
  - `Schemas/canonical/BastionFacilityFields.schema.json` (generated).
- Data: `books/canonical/dmg24.json` with report and overrides (new); `phb24` only if the 2024 section reader changes it,
  through a deliberate fingerprint re-capture.
- The app image and the `book-extractor` container must be rebuilt.
