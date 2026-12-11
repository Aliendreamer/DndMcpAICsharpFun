# Proposal: level-up spell lists

## Why

The level-up planner offers spells the class cannot learn (a 2014 Bard was offered Chaos Bolt) and entries that are
not spells ("Bard"). It only searches for spells similar to the class name. The app already holds each class's spell
list. The owner approved fixing this (2026-12-11).

## What Changes

- Spell options are the complete list of the new spell level that the class can learn, each spell once.
- Eldritch Knight and Arcane Trickster get the Wizard list.
- A Warlock who reaches a higher pact slot level is offered those spells.
- A multiclass hero is offered spells by the level in that class, not by the combined slots.
- Build recommendations keep their concept search but only offer spells the class can learn.
- Feat and subclass options hold only feats and subclasses.

## Capabilities

### Modified Capabilities

- `character-level-up-advice`: class-accurate spell options.
- `character-build-recommender`: class-accurate spell options.

## Impact

- **Code:** `Features/CharacterAdvice` (new `SpellAccess.cs`, `EntityOptionProvider`, `LevelUpPlanner`,
  `LevelUpAdviceService`) and their tests.
- **Not affected:** the database, stored books, HTTP routes, tool arguments, pages.
