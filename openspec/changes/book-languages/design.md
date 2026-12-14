## Context

`OriginData` already reads a species' and a background's fixed languages (`TrueKeys(.., "languageProficiencies")`) and
open grants. Hero creation does not copy them to `CharacterSheet.Languages`. `HeroDetail.razor` passes an empty option
list for Languages, so `ListPicker` falls back to a text box. `5etools/languages.json` (186 entries, many books) is in
the repo but unused.

## Decisions (owner, 2026-12-14)

- Prefill the languages that come from the creation choices (species, background); the rest are added later by the
  player.
- Only book languages: the picker offers the list and nothing else (no "Other", no homebrew).

## Controller's calls

- **List per edition.** Distinct language names from `languages.json`; 2014 uses every source except `XPHB`, 2024
  every source except `PHB` (core-book duplicates collapse by name). Sorted by name. Read once and cached in memory
  (FusionCache if the app already uses it for this kind of data, otherwise a simple lazy singleton).
- **Names.** Granted names are written as the book shows them, title case ("Common", "Auran"), so they match the list.
- **Only at creation.** Existing heroes and later level-ups are untouched; a language added by a feat or class later
  stays a manual add.
- **Where the file comes from.** Read it the same way other `5etools/*.json` files are read in the app (follow the
  existing configured directory and container mount); if the container doesn't have it, add it the same way.

## Risks

- A species whose languages are all open grants gets nothing filled; that's by design.
