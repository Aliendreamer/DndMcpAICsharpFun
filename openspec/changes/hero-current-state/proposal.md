# Proposal

## Why

A rest gives back what was spent, but the app doesn't track spending. Hit points change only by hand in the hero editor or after a fight, used spell
slots are shown but can't be changed, and Hit Dice, temporary hit points and exhaustion don't exist. This is the first of four changes (current state,
rests, feature uses, Game table) and the base of the other three.

## What Changes

- **A "Now" panel on the hero page**: hit points, temporary hit points, spell slots, warlock slots, Hit Dice and exhaustion, each changed with one press.
- **Stored apart from the sheet.** Spending a slot doesn't add a version to the hero's history.
- **Warlock slots are counted on their own**, because they come back on a short rest.
- "Current HP" leaves the hero editor; the panel replaces it.
- The end of a fight saves the hit points to the current state instead of adding a "Post-combat" version.

Out of scope: the rest itself (`hero-rests`), counters for features such as Rage (`hero-feature-uses`), changes to the fight and effects of exhaustion
on rolls (`rests-at-the-table`), anything the chat knows.

## Capabilities

### New Capabilities

- `hero-current-state`: what a hero has left right now, and who may change it.

### Modified Capabilities

- `combat-initiative-tracker`: the approved hit points go to the current state.
- `practice-heroes`: export and import carry the current state.

## Impact

- New: table `HeroStates` under forced row-level security, its repository, the panel.
- Changed: the hero page and editor, hero cards, the start and end of a fight, `app_save_fight_hp`, hero JSON, the level-up save.
- A migration fills the table from each hero's latest version. Nothing is deleted.
