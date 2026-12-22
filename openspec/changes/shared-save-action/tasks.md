# Tasks

## 1. The shared action

- [ ] 1.1 `CompanionUI/Live/UiAction.cs` with `UiActionOptions` (design 1-6), test first. Verify: unit tests for second
  press, message cleared, refusal, look-only with and without a handler, refusal in a read-only session, failure logged without
  typed text, `Explain`, cancellation passes through, `After` runs locked after every outcome, a failing `After`, unlock.
- [ ] 1.2 `CompanionUI/Components/ActionMessage.razor` (design 10). Verify: bUnit tests for no message, status and alert.
- [ ] 1.3 Guard test in `DndMcpAICsharpFun.Tests/Architecture` with the current count per file (design 11). Verify: it
  passes now, and fails for an invented file and for a stale entry.

## 2. Panels with their own wrapper (one commit each; pin today's behaviour first, then convert, then shorten the list)

- [ ] 2.1 `SpellLoadoutsPanel`, `CampaignEncountersPanel`, `EncounterLibraryPanel`. Verify: their component tests, plus a
  double-press test for each.
- [ ] 2.2 `EncounterSaveBar` (success line, callback after saving). Verify: its component tests.
- [ ] 2.3 `DiceBox` (timeout text, reload after a refusal). Verify: `DiceBoxTests`.
- [ ] 2.4 `PlayerFightPanel` (waiting live updates run after unlocking) and `InitiativeTracker` (guarded actions and
  `AddMonstersAsync` only; the path for typed values stays, design 7). Verify: `FightPanelsTests`, plus a test that two
  quick hit point changes are both saved.
- [ ] 2.5 `Review` (toast, `ArgumentException` text, failures now logged). Verify: `ReviewPageTests`.

## 3. Campaign page

- [ ] 3.1 `HistoryTab`: add, edit, delete and "Show older". Verify: `HistoryTabTests`, plus double-press on delete.
- [ ] 3.2 `CampaignDetail`: invites, notes, Bastions, settings (design 8); remove `OnceAsync` and `GuardAsync` when unused
  (design 9). Verify: `CampaignPageTests`, plus double-press on note save and delete.

## 4. Finish

- [ ] 4.1 CLAUDE.md: one sentence with the rule "a button that saves uses `UiAction`". Verify: `pnpm lint:md` 0 errors.
- [ ] 4.2 Full test suite and build without warnings. Verify: `dotnet test` summary.
- [ ] 4.3 Rebuild the app; in the browser add, edit and delete a history entry and a note, save a loadout and roll dice.
  Verify: messages and buttons behave as before, app log has no errors.
