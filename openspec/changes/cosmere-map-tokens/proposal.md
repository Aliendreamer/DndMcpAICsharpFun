# Proposal

## Why

A Cosmere fight is run on the Game table beside the map, but nobody can show on it who stands where. The try-out on this branch
moves tokens, forgets them on a restart and has faults.

## What Changes

- The fighters of a running Cosmere fight stand as tokens on the table's map.
- Where they stand and the token size are saved with the fight.
- A player moves only their own hero; the Owner and Co-DMs move everyone and set the size.
- A token shows the game's picture of the creature where `books/tokens` has one, else its initials.
- The try-out's faults are fixed.

## Capabilities

### New Capabilities

- `cosmere-map-tokens`: tokens of a running Cosmere fight on the table's map.

### Modified Capabilities

None.

## Impact

`MapTokens`, `FightState`, `CosmereFightService`, `MapTokenLayer.razor`, `map-tokens.js`, `app.css`, the help page, `CLAUDE.md`.
No migration. Not in scope: D&D fights, tokens without a fight, measuring distance, grids.
