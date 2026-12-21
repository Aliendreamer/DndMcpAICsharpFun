## Why

Roadmap 41 (3). Prepared casters (wizard, cleric, druid, paladin, and every 2024 caster that prepares) change their
prepared spells each day, and players keep a few standard sets ("dungeon day", "court day"). The app only stores the
spells a hero knows, so the player tracks today's list on paper.

## What Changes

- A hero page gets a **Spell loadouts** panel: named sets of the hero's own spells. The owner creates, renames,
  deletes and switches them; one loadout is active ("prepared today").
- The active loadout's spells are marked as prepared in the hero's spell list for everyone who can see the hero.

## Capabilities

### Modified Capabilities

- `campaign-hero-pages`: spell loadouts on the hero page.

## Impact

- New table `HeroSpellLoadouts` with FORCE RLS, one migration, `HeroSpellLoadoutRepository`, live announce after
  writes.
- New component `SpellLoadoutsPanel.razor`, wired into `HeroDetail.razor`; the spell chips mark prepared spells.
- No HTTP endpoint, no change to the sheet JSON or to snapshots (switching a loadout makes no snapshot).
