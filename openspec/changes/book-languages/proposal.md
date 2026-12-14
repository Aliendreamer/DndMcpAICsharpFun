## Why

The hero sheet's Languages tab is a free-text box (the other proficiency tabs pick from a list), and hero creation never
records the languages the species and background give, so new heroes show "Languages 0".

## What Changes

- Creating a hero fills in the languages its species and background grant by name (e.g. Common, Auran). Open grants
  ("one language of your choice") are not asked for; the player adds them later.
- The Languages tab picks from the edition's book languages (`5etools/languages.json`), like the other tabs. No free
  text and no homebrew entry.
- Existing heroes are not changed.

## Capabilities

### New Capabilities

- `hero-languages`: languages granted at creation and the book language list.

## Impact

- Hero creation (`HeroCreationService` and/or the level-1 path that builds the sheet), `OriginData` (already parses
  fixed `languageProficiencies`), `HeroDetail.razor` Languages tab options, a small language list source.
