# Design

## Context

- The 2024 DMG OCR is cached at `~/.cache/bookextractor-ocr/f2f3ede1…/ocr` (388 pages). A local run of today's
  extractor (`extract_book(pages, "dmg24", ALL_TYPES)`) gives 1,158 entities:
  - 348 MagicItem: 278 of the 435 roster names. The misses are the variants 5etools splits out (+1/+2/+3, each Dragon
    Scale Mail colour, Potion and Ring of Resistance types, Scroll of Protection, Enspelled Staff). Eye and Hand of
    Vecna and Stone of Good Luck (Luckstone) are found under their printed names. 1 item is flagged.
  - 642 Lore and 103 Rule. 618 Lore are flagged: `entry-level` 491, `text-complete` 339, `name-words-known` 29,
    `neighbour-absorbed` 22, `table-cut` 21.
  - `entry-level` fires because the 2024 heading sizes do not sit in the 2014 tiers. For example "Guard Posts" (p71, size
    0.55) is read as a sibling of its parent "Designing Dungeon Rooms" because "Dungeon Quirks" was 0.53.
- The facility block (p343):
  `BARRACK` / `Level 5 Bastion Facility` / `Prerequisite: None` / `Space: Roomy` / `Hirelings: 1` / `Order: Recruit`,
  then the description and `Recruit: Bastion Defenders. …`. Pages are two columns, and OCR interleaves them line by line.
- 5etools `bastions.json` lists 35 `XDMG` facilities: 29 special (with level) and 6 basic (Bedroom, Courtyard, Dining
  Room, Kitchen, Parlor, Storage), which the book describes in one Basic Facilities section rather than blocks.
- Adding a type in the app touches `Domain/Entities/EntityType.cs`, a schema in `Schemas/canonical/` (mostly hand-authored
  `SCHEMA-OVERRIDE` files; Lore and Rule have no C# record), `EntityCanonicalTextDispatcher` and a
  renderer in `SimpleEntityRenderers.cs`, the `search_entities` type list in `DndMcpTools.cs`, and
  `ExtractionPromptBuilder`'s valid types. In Python it touches `entity_types.py`, the layout registry and
  `REQUIRED_FIELDS`.

## Goals / Non-Goals

**Goals:**

- BastionFacility end to end, 29 of 29 special facilities in `dmg24`.
- `dmg24` flagged entities below today's 656 before review (measured estimate 450-500 after both heading fixes), then a
  handful after the AI review.
- No 2014 fingerprint change; `phb24` and `mm24` change only through deliberate re-captures with no held line lost.

**Non-Goals:**

- Basic facilities as entities: they stay in the Basic Facilities section (my call: no block, no level or order to
  read).
- 5etools import or backfill for BastionFacility.
- Splitting magic item variants into separate entities.

## Decisions

1. **Facility layout.** `layouts/bastion2024.py` registers `BastionFacility2024Layout` for
   `(BASTION_FACILITY, DND5E_2024)`.
   - It anchors on the `Level N Bastion Facility` line. The name is the heading line above it in the same column.
   - It reads Prerequisite, Space, Hirelings and Order by label. `orders` splits the Order value on commas and `or`.
   - The text runs to the next facility name or section heading in reading order, using the column rules the 2024
     class and species layouts use: the other column's lines are skipped, never treated as a stop.
   - Labels and regexes are module constants aliased on the class (R9).
   - No 2014 layout exists for the type, and 2014 books print no such block, so the fallback finds nothing.
2. **Fields schema.** A hand-authored `Schemas/canonical/BastionFacilityFields.schema.json` (with the `SCHEMA-OVERRIDE`
   comment the Lore and MagicItem schemas carry), not a C# record: like Lore and Rule, the app reads the fields as JSON
   in the renderer. `level` integer, `prerequisite`/`space`/`hirelings` string, `orders` string array, `entries` array
   of string or object; `additionalProperties: false`; required `level`, `orders`, `entries`. The extractor's required
   fields are `{level, orders}`.
3. **Renderer.** `BastionFacilityCanonicalTextRenderer`: `"<Name>. Level <n> bastion facility. Prerequisite: <p>.
   Orders: <o>. <first entry>"`. The full text still comes from `canonicalText` as for other programmatic types.
4. **2024 heading levels.** Lore and rule heading levels in 2024 books come from heading-size tiers measured for each
   book (clusters of heading font sizes), not from the 2014 fixed tiers. This is a 2024-only path behind the same
   system gate used in `parsers/world.py`.
   - Alternative: hand-tune 2014 tiers for the DMG. Rejected because it is tuning on one book.
   - The implementer measures the tiers on `dmg24`, `phb24` and `mm24` and reports them before wiring.
5. **Gates.**
   - Fingerprint check: 0 changed for the 16 2014 books. A change on `phb24` or `mm24` is re-captured on purpose,
     named in the commit, and passes the coverage gate.
   - Coverage gate: no unheld rise for any book (`fullbook_compare.py`).
   - Schema validation for `dmg24`.
   - Roster: MagicItem ≥278 of 435 (the variants count as misses), BastionFacility 29 of 29 special.
   - `dotnet test` green, schemas regenerated.
6. **Live data.**
   - Rebuild the app image and `book-extractor`.
   - Run `extract-programmatic` for `dmg24`, and for `phb24` and `mm24` too if their fingerprints changed.
   - Run the AI review loop with the guards from the `mm24`/`phb24` round, then commit.

## Risks / Trade-offs

- **Interleaved columns** on facility pages could mix two facilities. Tests assert that the Barrack holds none of the
  Armory's text.
- **Per-book heading tiers could shift phb24 and mm24 sections** that were already reviewed. Re-captures are
  deliberate, coverage-gated, and their changed entities go through the same review round. If phb24 churn is large, the
  implementer reports it and the tiers stay `dmg24`-scoped (ruling in the ledger).
- **The flag bar was revised after measurement (Task 3 diagnosis):** 2024 headings below chapter level print at body
  height, so heading work alone cannot bring the pile near 150; the AI review clears the rest.
