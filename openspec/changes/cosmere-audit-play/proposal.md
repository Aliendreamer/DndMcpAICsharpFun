# Proposal

## Why

The audit of 2026-12-30 found that Cosmere rests and injuries can be doubled, stuck or carried wrongly to another campaign, and that a
running Cosmere fight is not treated like a D&D one.

## What Changes

- A dead or former hero's open short rest no longer keeps its helper busy.
- One press of "Roll an injury" from what a page showed; a second page's press is refused. The same for an injury's effect.
- A helper can't roll their own short rest at the same moment.
- A hero who leaves a campaign loses the open rest and the healed injuries; the others stay, and are healed by hand.
- **BREAKING** (for habit, not data): a hero can't be marked dead or swapped while the campaign's Cosmere fight runs.
- A player who joins the session during a Cosmere fight joins the fight.
- The stakes tick and the scene's needed numbers are never dropped by a save that is still running.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `cosmere-dice-and-rests`: rests, injuries, moving a hero, values that save on their own.
- `cosmere-fights`: dead and swapped heroes during a fight, late joiners.

## Impact

`HeroCare`, `CosmereHeroNow`, `CosmereFightPanel`, `CosmereDiceBox`, `CosmereSceneCard`, the late-hero path, the help page, and **one new
migration** (hero-place functions, a trigger on leaving a campaign).
