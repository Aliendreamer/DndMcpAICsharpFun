# Proposal

## Why

The programmatic extractor only knows the 2014 print layout. On the Player's Handbook 2024 it found 9 of 391
spells, 11 of 77 feats and no classes, subclasses or species, because the 2024 book prints the same entries
differently ("Level 3 Evocation (Sorcerer, Wizard)" instead of "3rd-level evocation"). More game systems will
follow, so the extractor needs a clean place to add a layout per system rather than more special cases in each
parser.

## What Changes

- Every parser in `Tools/BookExtractor` moves to a **strategy + builder** shape:
  - a layout strategy per (entity type, game system) that finds entries and reads their printed headers;
  - one entity builder that assembles every parsed entry, so field shapes are the same whatever layout produced
    them.
- A `GameSystem` enum (`DND5E_2014`, `DND5E_2024`, open for more) resolved from the book's 5etools source key
  through one table, carried in the parse context.
- A layout registry; a type with no layout for the book's system falls back to the 2014 layout explicitly.
- No loose strings: an `EntityType` enum replaces the type literals, printed labels become named constants.
- A refactor guard: per-entity fingerprints of every 2014 book's output are captured before the refactor, and a
  test asserts the refactored extractor produces identical output.
- New 2024 layouts for the Player's Handbook 2024: spells, feats, species, classes and subclasses.
- Not in this change: Monster Manual 2025 monsters and DMG 2024 magic items (later changes, same pattern), the
  LLM route, and any change to 2014 output.

## Capabilities

### New Capabilities

- `extraction-layout-strategies`: how the programmatic extractor picks a print layout per game system, assembles
  entries the same way for every layout, guards existing books' output, and parses the 2024 Player's Handbook.

### Modified Capabilities

(none)

## Impact

- Code: `Tools/BookExtractor/bookextractor/` (all `parsers/*`, `assemble.py`, `parsers/__init__.py`, new layout,
  builder and system modules) and its tests.
- Data: a new fingerprint test data file under `Tools/BookExtractor/tests/data/`. PHB 2024 canonical output
  (`books/canonical/phb24.json`) is produced again after the change.
- No API, C# or database change. The `book-extractor` container must be rebuilt to take effect.
