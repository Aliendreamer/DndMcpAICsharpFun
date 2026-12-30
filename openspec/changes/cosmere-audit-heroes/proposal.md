# Proposal

## Why

The audit of 2026-12-30 found three traps on the Cosmere hero pages.

## What Changes

- A new hero is checked against the same text and goal limits as an edit.
- A talent whose expertise can be of two kinds asks which.
- Deleting an active hero warns a player that the next one needs the DM's yes.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `cosmere-heroes`: the three rules above.

## Impact

`CosmereHeroes`, `HeroEdits`, `LevelUpModel`, `CosmereLevelUp.razor`, `NewHeroSteps.razor`, `CosmereHeroPage.razor`, the help page.
No migration.
