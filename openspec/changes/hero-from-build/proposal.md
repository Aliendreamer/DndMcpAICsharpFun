# Proposal: hero from a build

## Why

Players pick a curated build on the Builds page but then have to set up and level their hero by hand, looking the
build up every session. Linking a hero to a build lets the level-up wizard pre-fill the build's picks and catch
choices that leave the plan (roadmap item 0r).

## What Changes

- A hero can follow one curated build of its edition: chosen at creation or linked later after a compare step;
  unlink at any time.
- Builds store, per level, the allowed subclasses and ASI/feat choices next to the class.
- The level-up wizard of a linked hero pre-fills class, subclass and ASI/feat from the build and shows the
  build's text as a hint; an off-build pick asks for confirmation before the level is saved.
- Hero cards and the hero page show "On build" or "Off build since level N".
- The Builds page gains the two per-level lists in the admin form and a "Make a hero from this build" action.
- The curated seed data gets the two lists, filled once into existing seeded builds.

## Capabilities

### New Capabilities

- `build-following-heroes`: linking a hero to a curated build, pre-filling its level-ups, confirming off-build
  picks and showing whether the hero is on build.

### Modified Capabilities

- `popular-builds`: admin management gains per-level allowed subclasses and ASI/feats, validated against the
  edition's options, and refuses an edition change while heroes follow the build; seeding fills the new lists
  once into existing seeded builds.

## Impact

- Domain: `ProgressionStep` (two optional lists), `Hero` (nullable build link), `SeededBuildSlug` (picks-seeded
  marker); one EF migration.
- UI: Builds page, `/heroes/new`, hero list and hero page, level-up wizard.
- Data: `Data/popular-builds.json` (19 builds).
- No HTTP route changes.
