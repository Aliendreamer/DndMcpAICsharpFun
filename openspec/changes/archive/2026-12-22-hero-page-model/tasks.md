# Tasks

## 1. Safety net

- [x] 1.1 Page tests for every scenario in the spec that has none yet, against the page as it is. Verify: they pass before anything moves.

## 2. Reading and rights

- [x] 2.1 `IHeroPageSource` and `HeroPageSource` (design 2), registered as scoped. Verify: the container test resolves it.
- [x] 2.2 `HeroPageModel` with the one read, rights and late answers (design 1, 3, 4, 6); the page uses it for the first
  load and for reload. Verify: model tests for owner, Co-DM, Player, Viewer, practice hero, archived campaign, not found, and two
  heroes opened quickly; page tests unchanged.

## 3. The other areas (one commit each)

- [x] 3.1 Tabs and old sheets. Verify: model tests per role, with and without a saved sheet.
- [x] 3.2 Live updates: access change, back to practice, reload, notice, "Load the new version" (design 5, 8). Verify: model
  tests during edit, during save, after leaving, and the read order; the live page tests unchanged.
- [x] 3.3 Spell popup. Verify: a model test with the answers arriving in the wrong order.
- [x] 3.4 Editor: opening, attunement, hand edits, saving. Verify: model tests for a refused language, a managed hero, a failed
  save that keeps the edits, and a newer version saved meanwhile.
- [x] 3.5 Delete, move, build link, build review. Verify: model tests for success, refusal, look-only and a hero that
  changed during the review.

## 4. Finish

- [x] 4.1 The page asks only for the source, navigation and the log; no rule is left in the markup. Verify: read the page's
  code block; the second read path and the second rights rule are gone.
- [x] 4.2 Full test suite and build without warnings. Verify: `dotnet test` summary.
- [x] 4.3 Rebuild the app; open, edit, save and level a hero, open an old sheet and a spell, at 1280 and 390 px wide.
  Verify: the page looks and works as before, app log has no errors.
