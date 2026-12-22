# Proposal

## Why

A button that saves has to ignore a second press, clear the last message, show a refusal, show the look-only bar while an
admin is viewing, log a failure and unlock itself. That is written by hand at 44 places in 24 UI files, and every copy
that forgot a step was a bug in the audit of 2026-12-22 (E6, E9, E12, F10). Some copies still miss one: deleting a
history entry, and editing or deleting a note, do not ignore a second press.

This is pattern 1 (Command) of `docs/audits/2026-12-22-design-pattern-proposal.md`.

## What Changes

- One shared object for "the user pressed a button that saves", with its steps tested once, and one small component
  that shows its message.
- The eight components with their own private wrapper use it: dice box, encounter library, campaign encounters,
  encounter save bar, spell loadouts, DM fight tracker, player fight panel, review page.
- The campaign page and its History tab use it for every button that saves. Deleting a history entry, and editing or deleting a note, then
  ignore a second press. The settings (selects and tick boxes) are never ignored, so a quick second tick is not lost.
- An invite that does not succeed keeps the typed email; today it is cleared.
- A failed review action is written to the log; today it is only shown.
- A test stops new hand-written copies. The other 14 files (30 places) are on its list and move over when they are next
  changed; the list can only get shorter.

Out of scope: the 14 files on the list, the "nothing here" flash before a list is read (the load state idea in the
proposal), and any change to texts or layout.

## Capabilities

### New Capabilities

- `ui-save-actions`: how every button that saves behaves while it works, when it is refused and when it fails.

### Modified Capabilities

None.

## Impact

- New: `CompanionUI/Live/UiAction.cs`, `CompanionUI/Components/ActionMessage.razor`, unit tests, a guard test.
- Changed: `DiceBox`, `EncounterLibraryPanel`, `CampaignEncountersPanel`, `EncounterSaveBar`, `SpellLoadoutsPanel`,
  `InitiativeTracker`, `PlayerFightPanel`, `Review`, `CampaignDetail` (with `CampaignDetailModel.GuardAsync`), `HistoryTab`.
- No database, HTTP endpoint, MCP tool or prompt change. No GPU run needed.
