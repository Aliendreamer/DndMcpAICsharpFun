# Design

## Context

`books/canonical/<book>.json` is the source of truth for entities (Class, Monster, Spell, MagicItem, …), each with typed `fields`. We filled it from
5etools and hand corrections. Three other open projects hold overlapping data in different formats and licences (found 2026-12-23). Earlier spot checks:
Foundry had 65 of 280 missing magic-item weights, Aurora and MPMB about 25 more; feature use counts were taken for the rest feature. This change makes that
comparison whole and repeatable, and stops at the report — the owner decides what to fill.

## Approaches

1. **One-off manual diff per field.** What we did for weights and uses; does not scale to every type and field, and is not repeatable. Rejected as the whole
   job.
2. **A `Tools/` console that parses each source and reports gaps.** Repeatable, re-runnable when a source updates, and it stops at a report the owner triages.
   Chosen.
3. **Import everything automatically into `books/canonical`.** Rejected: licences differ (Aurora states none), quality varies, and the owner wants to pick
   field by field — a bulk import would launder unlicensed or wrong data into our source of truth.

## Decisions

1. **A `Tools/` console, not an endpoint** (a one-off/periodic data job is a console, never a permanent HTTP surface). It reads the sources from a git-ignored
   scratch area; the operator clones or downloads them there first (the console does not commit source data into the repo).
2. **Parse per source format**: Foundry YAML (`packs/_source`), Aurora XML (`elements`), MPMB JS (exported to JSON). Match entities to ours by edition and
   normalised name; report unmatched names separately rather than guessing.
3. **Compare field-by-field** within an entity type: for each field, classify as *we have it*, *source adds it* (we are empty), or *disagree* (both have it,
   different value). Group the output by type → field, with the count, the source, and a short sample, so the owner can accept or skip a whole field.
4. **Record each source's licence** beside its data in the report (Foundry CC-BY-4.0 credit-required, Aurora none-stated, MPMB per its repo), so a use
   decision carries its licence. If we later use Foundry content, the credit requirement is noted for the attribution the owner agreed to.
5. **The report is the deliverable**, written under `docs/` (committed). This change changes no entity. Filling a gap is a later change, decided per field.
6. **Re-runnable**: the console takes the scratch paths and the types/fields to compare as arguments, so a later run against updated sources is one command.

## Risks

- Licence: Aurora states no licence and MPMB's import repo mixes sources; the report must flag these so the owner does not use them unknowingly. The console
  only reads and reports — it never writes source data into `books/canonical`.
- Name matching across projects is imperfect; unmatched entities are listed, not force-matched, so a mismatch is visible rather than a wrong gap.
