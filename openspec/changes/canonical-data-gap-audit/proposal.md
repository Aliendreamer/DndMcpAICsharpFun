## Why

We filled our corpus from 5etools, but other open D&D projects carry fields and values 5etools does not, and we have only spot-checked them (feature use
counts for the rest feature, magic-item weights for starting equipment). The owner wants a proper, repeatable comparison: line up `books/canonical`
field-by-field against the other projects, list every gap, and let the owner pick what to fill. The deliverable is the gap list; filling each gap is a
separate per-field decision, because licences and quality differ by source.

## What Changes

- A `Tools/` console (no new HTTP surface) that downloads or reads the three sources into a scratch area, parses each, and compares them field-by-field with
  our `books/canonical` entities of the matching edition.
- It emits a **gap report**: per entity type and field, where each source has a value we lack (or disagree on), with the source and a short sample, grouped so
  the owner can decide a whole field at once.
- Sources (found 2026-12-23): (a) `github.com/foundryvtt/dnd5e` `packs/_source` (YAML; free-rules only, both editions; code MIT, **content CC-BY-4.0 — credit
  required if we use it**); (b) `github.com/AuroraLegacy/elements` (XML; both PHBs with subclasses, plus Xanathar/Tasha and more; **no licence stated**); (c)
  `github.com/safety-orange/Imports-for-MPMB-s-Character-Sheet` (JS; both PHBs without the free-rules part, plus most books).
- The report records each source's licence beside its data, so the owner weighs use against licence. Nothing in `books/canonical` is changed by this change —
  filling a gap is a later, separate edit the owner approves field by field.

## Capabilities

### New Capabilities

- `canonical-data-gap-audit`: a repeatable field-by-field comparison of `books/canonical` against the other open projects, emitting a gap report for the
  owner to triage, with each source's licence recorded.

## Impact

A new `Tools/` console and a scratch download area (git-ignored); the gap report committed under `docs/`. No change to `books/canonical`, to the app, to
Postgres or to Qdrant. Filling any gap is out of scope and happens later per the owner's picks.
