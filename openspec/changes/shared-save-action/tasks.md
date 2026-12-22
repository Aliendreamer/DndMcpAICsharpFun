# Tasks

## 1. The shared action

- [x] 1.1 `CompanionUI/Live/UiAction.cs` with `UiActionOptions` (design 1-6), test first. Verify: unit tests for every step.
- [x] 1.2 `CompanionUI/Components/ActionMessage.razor` (design 11). Verify: bUnit tests for no message, status and alert.
- [x] 1.3 Guard test in `DndMcpAICsharpFun.Tests/Architecture` with the current count per file (design 12). Verify: it
  passes now, and fails for an invented file and for a stale entry.

## 2. Encounter and loadout panels

- [x] 2.1 `SpellLoadoutsPanel`, `CampaignEncountersPanel`, `EncounterLibraryPanel`. Verify: their component tests, plus a
  double-press test for each.
- [x] 2.2 `EncounterSaveBar` (success line, callback after saving). Verify: its component tests.

## 3. Game table panels and review page

- [x] 3.1 `DiceBox` (timeout text, reload after a refusal, own read error). Verify: `DiceBoxTests`.
- [x] 3.2 `PlayerFightPanel` and `InitiativeTracker` (design 7, 8). Verify: `FightPanelsTests`, plus a test that two quick
  hit point changes are both saved.
- [x] 3.3 `Review` (toast, `ArgumentException` text, other failures now logged). Verify: `ReviewPageTests`.

## 4. Campaign page

- [x] 4.1 `HistoryTab`: add, edit, delete and "Show older". Verify: `HistoryTabTests`, plus double-press on delete.
- [x] 4.2 `CampaignDetail` (design 9, 10). Verify: `CampaignPageTests`, plus double-press on note save and delete, two quick
  book ticks both saved, and a refused invite that keeps the email.

## 5. Finish

- [x] 5.1 CLAUDE.md: one sentence with the rule "a button that saves uses `UiAction`". Verify: `pnpm lint:md` 0 errors.
- [ ] 5.2 Full test suite and build without warnings. Verify: `dotnet test` summary.
- [ ] 5.3 Rebuild the app; in the browser add, edit and delete a history entry and a note, save a loadout and roll dice.
  Verify: messages and buttons behave as before, app log has no errors.
