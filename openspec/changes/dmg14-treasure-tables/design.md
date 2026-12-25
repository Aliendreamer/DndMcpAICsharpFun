# Design

## Context

`books/canonical/dmg14.json` is the hand-correctable source of truth; entities are projected into `dnd_entities` and the chat finds them as Lore text. The
DMG 2014 treasure tables were extracted into mislabelled and trimmed Lore entries (found 2026-12-25): `dmg14.lore.gp-pp` carries "Treasure Hoard: Challenge
11-16" and skips from 07-09 to 11-12; other tables hide under `gp-pp-trimmed`, `potions-trimmed`, `identifying-a-magic-item-trimmed`. The structured tables
for the encounter-reward feature come from `5etools/loot.json`, not from here, so this change is about the readable text the chat serves.

## Decisions

1. **One Lore entry per table**, named for the table (e.g. "Treasure Hoard: Challenge 11-16", "Magic Item Table A", "Individual Treasure: Challenge 0-4",
   "Gemstones", "Art Objects"). Each holds the whole table, every d100 (or dgp) row, in reading order.
2. **Hand-authored canonical, through the book-ingestion skill.** Edit `dmg14.json` (and record the fixes in `dmg14.overrides.json`) via the app container as
   the skill requires; keep margin notes; never strip text another entity holds.
3. **Checked against two sources.** Every row is verified against the DMG 2014 page images and cross-checked against `5etools/loot.json` (the same data,
   structured), so no row is missing or mis-transcribed. The Hoard 11-16 gap is filled from there.
4. **Loss and coverage guards.** Before re-ingesting, the keep-all-content and coverage gates from the book-ingestion skill must pass: no printed line moves
   to unheld, and the book's coverage does not rise.
5. **Scope is the treasure tables only.** Magic-item entities (275 in dmg14, all with a rarity) are already fine and are not touched. Tables B-I that already
   read cleanly are left alone; only the mislabelled or trimmed ones are rebuilt.

## Risks

- A `-trimmed` rescue may hold a row no other entity has; dropping it would lose a row. The loss guard catches this, and any such row is folded into the
  correct named table, not deleted.
