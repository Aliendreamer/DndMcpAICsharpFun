## Why

We filled our book files from 5etools. Other open D&D projects hold facts that 5etools or our fill left out, and we have only spot-checked them (feature use
counts for the rest feature, magic-item weights for starting equipment). The owner wants a repeatable comparison (roadmap 49): line up `books/canonical` field by
field against those projects, list the gaps, and pick what to fill. The deliverable is the gap list; filling is a later decision per field.

## What Changes

- A `Tools/` console (no new HTTP surface) that reads source files the operator has downloaded to a git-ignored scratch folder and compares them field by field
  with our `books/canonical` entities of the same edition. It never downloads or clones.
- It writes a gap report: per source, entity type and field, what we lack or hold differently, with counts and samples.
- Sources: (a) `foundryvtt/dnd5e` `packs/_source` (YAML; content CC-BY-4.0, **credit required**; code MIT); (b) `AuroraLegacy/elements` (XML; no licence
  stated); (c) `safety-orange/Imports-for-MPMB-s-Character-Sheet` (JavaScript; no licence stated); (d) `morepurplemorebetter/MPMBs-Character-Record-Sheet`
  (JavaScript, free-rules part; GPL-3.0). 5etools is our existing fill source and is not compared.
- From (b), (c) and (d) only facts such as numbers are taken, never text or code. Source files are read as data and never run.
- Nothing in `books/canonical` changes.

## Capabilities

### New Capabilities

- `canonical-data-gap-audit`: a repeatable field-by-field comparison of `books/canonical` against other open projects, emitting a gap report with each source's
  licence.

## Impact

A new `Tools/` console, a git-ignored `scratch/` folder, two parser packages (YAML, JavaScript syntax tree) and a report under `docs/audits/`. No change to
`books/canonical`, the app, Postgres or Qdrant.
