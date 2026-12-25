## Why

The DMG 2014 treasure tables exist in our corpus only as scattered, mislabelled Lore text, so the chat answers treasure questions badly. `dmg14.lore.gp-pp`
is actually "Treasure Hoard: Challenge 11-16" and jumps from the 07-09 row to 11-12 (a row is lost); the individual-treasure tables, Table A and the gem/art
lists sit under odd ids (`gp-pp-trimmed`, `potions-trimmed`, `identifying-a-magic-item-trimmed`). Nothing is a clean, named table. This change makes one
proper entry per treasure table in `books/canonical/dmg14.json` and restores the lost rows, so chat answers about treasure are right. (The encounter-reward
feature reads the structured `5etools/loot.json`, so it does not depend on this; this is for chat and lore.)

## What Changes

- One Lore entry per DMG 2014 treasure table, each named and complete: Individual Treasure 0-4 / 5-10 / 11-16 / 17+, Treasure Hoard 0-4 / 5-10 / 11-16 /
  17+, Magic Item Table A (and Tables B-I where they are not already clean), and the Gemstones and Art Objects lists.
- Restore every lost or misplaced row (the Hoard 11-16 gap, any row buried in a `-trimmed` rescue), checked against the page images and `5etools/loot.json`.
- Correct the mislabelled ids/names (`dmg14.lore.gp-pp` and the `-trimmed` rescues) so each table reads under its own name.
- Done through the book-ingestion skill (overrides, loss guard): no printed text another entity holds is stripped, and the coverage gate does not rise.

## Capabilities

### New Capabilities

- `dmg14-treasure-tables`: the DMG 2014 treasure tables as clean, complete, correctly named canonical entries.

## Impact

`books/canonical/dmg14.json` (and its `dmg14.overrides.json`), re-ingested into `dnd_entities`. No code change, no schema change. Helps chat and lore answers
about treasure; the encounter-reward feature is unaffected.
