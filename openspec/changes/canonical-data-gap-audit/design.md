# Design

## Context

`books/canonical/<book>.json` is the source of truth for entities, each with typed `fields`; some values sit in file-level lists instead (`itemWeights`,
`startingEquipment`, `featureUses`). Other open projects hold overlapping facts in other formats and under other licences.

## Decisions

1. **A `Tools/` console, not an endpoint.** A one-off data job is a console. A manual diff per field does not repeat; a bulk import would put unlicensed or wrong
   data into our source of truth.
2. **The operator downloads, the console reads.** Sources live in a git-ignored `scratch/gap-sources/`. The console never clones, downloads or runs anything.
3. **One reader per format**: Foundry YAML, Aurora XML, MPMB JavaScript. JavaScript is parsed to a syntax tree and only literal values are read; it is never
   executed or exported by running it.
4. **Matching** uses entity type, normalised name and edition; a subrace also needs its race name, and a book tag decides between reprints when the source gives
   one. More than one candidate is listed as ambiguous, no candidate as unmatched. Nothing is force-matched.
5. **What is not a gap**: declined entities are not compared; a field a review removed (`<slug>.overrides.json`, `value: null`) is not offered again; a value we
   hold in a file list or under another field counts as held.
6. **Only mapped fields are compared.** Each reader maps the source's keys to our field names; the report counts the keys it read but did not compare. Prose is
   never compared.
7. **Licences and facts only.** The report records each source's licence beside its data. The repository is public: for Aurora and both MPMB sources it shows only
   entity names and scalar facts, never their text or code.
8. **The report is the deliverable**, committed under `docs/audits/`. Filling a gap is a later change, decided per field.

## Out of scope

Feature use counts: ours are a file list per class feature, not an entity field, so this comparison does not cover them, and the report says so.

## Risks

- Licence: two sources state none and one is GPL-3.0. Only facts are taken, and the report marks each source.
- Name matching across projects is imperfect; unmatched and ambiguous names are listed so a mismatch is visible.
- The MPMB and Aurora formats are hand-written; what a reader can't read is counted, not guessed.

## Seen on the way, for the owner

Unverified results of a throwaway probe against **5etools** (not a source of this change), made on the committed book files of 2026-12-25:

- 5etools has structured fields we do not: derived monster and spell tags (`damageTags` about 1,700 monsters, `miscTags`, `areaTags` about 590 spells), and on
  magic items `tier` (about 260), `attachedSpells` (about 200), `charges` / `recharge` (about 150).
- Values that differ from ours, for example Vine Blight `hp`, Banshee `save`, Mass Cure Wounds `school`, Crusader's Mantle `range`. Which side is right was not
  checked against the books.
