# Conditions, death saves and Simulate

## Why

A hero's conditions exist only as a mark in a running fight: they change no roll, and they are gone when the fight ends. Nobody counts death saves. And a player
can't see what a condition would do to their hero before it happens.

Owner, 2026-12-25: "dm set them in session as some conditions maybe outside of fights, effects we apply them automatically, and we should allow players to
experiment in hero page ... so i can predict what rools will look lik with advante or poisoned ect"; the dice box moves there, "not in the encounter"; the tab
is named "Simulate". Death saves in a fight: "yes".

## What Changes

- The Owner and Co-DMs set a hero's conditions in a fight, as now, and also outside one, on the Game table and the hero page. Players see them.
- Conditions change the hero's rolls, saves and speed by the campaign's edition, together with exhaustion. Each result says why. What the app can't know is a
  reminder, never a guess.
- A hero takes its conditions into a fight. At the end of the fight the DM keeps or clears each one that is left.
- A hero at 0 hit points in a fight makes death saves, rolled by the app. Three successes make it stable, and it stays alive when the fight ends.
- The hero page gets a tab **Simulate**: choose conditions, exhaustion and advantage, see what a roll would be, and roll it. Nothing is saved.
- The dice box leaves the Encounter builder page. Free rolls without a hero, off the table, go away with it.

## Capabilities

### New Capabilities

- `hero-conditions`: who sets a hero's conditions, what they do and how they pass through a fight.
- `death-saves`: death saves, being stable and dying in a fight.
- `hero-simulate`: the Simulate tab.

### Modified Capabilities

- `combat-initiative-tracker`: the end review keeps or clears conditions, and a stable hero is not marked dead.
- `active-hero`: the note about dying at the end of a fight names stable heroes.
- `campaign-hero-pages`: the hero page's new tab.
- `scratch-surface`, `dice-roller`: no dice on the Encounter builder page.

## Impact

- Database: conditions on `HeroStates`, death saves on `Combatants`, a trigger that lets only the DMs change
  conditions, a new version of `app_save_fight_hp`.
- `RollService`, `FightRules`, `PlayerFightViews`, the end review, the hero page, the Game table, the Encounter builder page, CLAUDE.md, README.
- No chat tool, no endpoint, no graphics card.
