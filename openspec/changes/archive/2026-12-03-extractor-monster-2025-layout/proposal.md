# Proposal

## Why

The programmatic extractor reads the 2025 Monster Manual (`XMM`, slug `mm24`) with the 2014 monster layout and finds 0 of the
503 monsters, because the 2025 stat block is printed differently. The 2025 block has Initiative, a six-ability table that
gives score, modifier and save together, a CR line carrying XP and proficiency bonus, and a Bonus Actions section. The
current `mm24` data comes from the LLM route instead. That run found 440 of 503 monsters, and its output falls outside the
programmatic pipeline (reviewed overrides, coverage gate, re-extraction). The same 2025 block also prints the 15 summon
creatures in the 2024 Player's Handbook, which the programmatic `phb24` run misses today.

## What Changes

- A `Monster2024Layout` for 2024 books on the layout registry from `extraction-layout-strategies`. It reads the 2025 stat
  block into the existing `MonsterFields` shape, and reuses the 2014 monster helpers where the print is the same.
- Groundwork the previous change's final review asked for, before more 2024 layouts depend on 2014 internals:
  - the 2014 helpers that 2024 layouts import become public, named functions in shared modules;
  - required fields can differ per game system: `REQUIRED_FIELDS` is keyed by type and system, and falls back to 2014.
- The Monster Manual 2025 is extracted programmatically in the app, replacing the uncommitted LLM run. The 2024 Player's
  Handbook is re-extracted to gain its summon creatures. Both then go through the AI page-image review loop.
- Not in this change:
  - Dungeon Master's Guide 2024 magic items (a later change);
  - any change to the canonical file format or the C# app;
  - the LLM route;
  - empty 2024 layouts for types whose 2014 fallback misreads 2024 books. Layouts are chosen per game system, not per book,
    and the 2014 MagicItem layout already finds 278 of 435 items in the 2024 DMG. Junk on `phb24` is declined through
    overrides instead.

## Capabilities

### New Capabilities

- `extraction-monster-2025`: how the programmatic extractor reads the 2025 monster stat block in 2024 books, and the bar it
  must reach on the Monster Manual 2025 and the 2024 Player's Handbook.

### Modified Capabilities

(none)

## Impact

- Code: `Tools/BookExtractor/bookextractor/` (new `layouts/monster2024.py`, shared helper modules, `builder.py`, the 2024
  layouts that import 2014 internals) and its tests.
- Data:
  - `books/canonical/mm24.json` with its report and overrides (programmatic, reviewed);
  - `books/canonical/phb24.json` gains Monster entities;
  - the fingerprints file gets a deliberate `phb24` re-capture.
- The `book-extractor` container must be rebuilt.
