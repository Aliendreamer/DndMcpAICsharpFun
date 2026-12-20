# Proposal

## Why

Three parked leftovers (owner asked to fix them 2026-12-20). An encounter theme never matches: it filters on the
monster keyword list, and no monster has keywords (0 of 434 in mm14), so "goblin" for a level 3 party found nothing.
Warlocks at 11/13/15/17 gain Mystic Arcanum but are never asked for its spell. A newly registered book takes up to an
hour to show in the Library because its book list is cached for an hour and never cleared. (The fourth leftover,
duplicate feats in the level-up planner, was already fixed on 2026-12-11/12 and checked live.)

## What Changes

- Encounter theme matches a monster's name, creature type or tags (case-insensitive, contains), applied after the CR
  and edition search instead of the keyword filter. When nothing in range matches, the result says so instead of using
  unrelated monsters.
- Warlock level-up at 11, 13, 15 and 17 (both editions) asks for one Mystic Arcanum spell of level 6, 7, 8 and 9 from
  the warlock list, in the hero level-up step and in the chat/MCP level-up plan.
- The Library's book list cache is cleared when a book is registered, deleted, or a book job ends.

## Capabilities

### New Capabilities

(none)

### Modified Capabilities

- `encounter-design`: how a theme selects monsters, and the no-match result.
- `character-level-up-advice`: Mystic Arcanum spell choice.
- `book-library`: a new or removed book shows without waiting for the cache.

## Impact

`Features/Encounters/EntitySearchMonsterSource.cs` (+ generator note), `Features/LevelUp/LevelUpEngine.cs`,
`Features/CharacterAdvice/LevelUpPlanner.cs` / `LevelUpAdviceService.cs`, `Features/Library/*` and the book
registration/deletion path. No HTTP route contract changes.
