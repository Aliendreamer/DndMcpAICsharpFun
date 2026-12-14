# Tasks

## 1. Data model

- [x] 1.1 `ProgressionStep` gains optional `Subclasses` and `Feats` lists; `Hero` gains nullable `BuildId` (FK, set
  null on delete); `SeededBuildSlug` gains nullable `PicksSeededAt`; one EF migration — verified by persistence tests
  (round-trip of the lists, delete build → hero unlinked)

## 2. Build picks and drift

- [x] 2.1 Drift/match service: on-build rule per level (class, subclass, ASI/feat incl. split ability matching, gaps,
  unknown choices, edition mismatch) and "off build since" — verified by unit tests for every rule in design.md
- [x] 2.2 Admin validation of allowed lists against the edition's option lists; refuse edition change while heroes
  follow — verified by service tests
- [x] 2.3 Draft `subclasses`/`feats` for the 19 builds in `Data/popular-builds.json` (only values that validate) and
  the seeder's once-only backfill — verified by seeder tests and a validation pass over the file

## 3. UI

- [x] 3.1 Builds page: two per-row inputs in the admin form, shown in the detail view, and "Make a hero from this
  build" — verified live
- [x] 3.2 `/heroes/new`: build picker / `?build=<slug>`, edition lock, level-1 pre-fill — verified by tests and live
- [x] 3.3 Level-up wizard: build hint, pre-fill, no-guidance note, off-build confirm dialog — verified by tests and live
- [x] 3.4 Hero list and hero page: marker, Link (with compare) and Unlink, other-edition state — verified live

## 4. Docs and checks

- [x] 4.1 README/skills mention build-following heroes; markdown lint clean
- [x] 4.2 Full test suite green, app rebuilt, live walk-through: create a Sorlock hero, level to 6 with pre-fill, take
  an off-build pick and confirm, see the marker, unlink

## 5. Minimum ability scores (owner addendum)

- [ ] 5.1 `BuildRequirements`: minimum scores per build from `MulticlassRules` (none for one class, "or" kept), plus
  the missing-score check for a sheet; tests
- [ ] 5.2 Optional build ability order (data, admin form, seeder once-only fill for the 19 builds, validation)
- [ ] 5.3 New-hero form: standard array placed by the ability order, "Needs ..." text, Create refused with named
  missing scores (server-side too); Builds detail and Link panel show the text
- [ ] 5.4 Tests green, app rebuilt, live check

## Workflow follow-up

- Archive with `openspec archive hero-from-build -y`, then the skill tune-up and roadmap refresh.
