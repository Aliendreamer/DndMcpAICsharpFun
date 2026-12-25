## 1. Source readers

- [ ] 1.1 Read the three sources from a git-ignored scratch area: Foundry YAML (`packs/_source`), Aurora XML (`elements`), MPMB JS→JSON. Parse each into a common shape (edition, type, name, fields). Tests over a small committed fixture per source.
- [ ] 1.2 Match source entities to our `books/canonical` entities by edition and normalised name; collect unmatched names separately.

## 2. Field comparison and report

- [ ] 2.1 Field-by-field classifier per type: held / added-by-source / disagree; group by type→field with count, source and a sample. Tests over a fixture with one of each class.
- [ ] 2.2 Record each source's licence beside its data; the report carries it. The console takes scratch paths and the types/fields as arguments; it never writes into `books/canonical` or commits source data.

## 3. Run and deliver

- [ ] 3.1 Run the console against the three sources; write the gap report under `docs/`. Spot-check a few known gaps (magic-item weights, feature uses) appear as expected.
- [ ] 3.2 Commit the console and the report; archive. Filling any gap is a separate later change per the owner's picks.
