# Design

## Context

See proposal.md for why. The copies look alike but differ in ways that matter:

- **Refusal**: a sentence (`EncounterResult.Error`, `LoadoutResult.Error`), an enum turned into a sentence
  (`RollRefusal`, `FightRefusal`), or `false`/`null` (history and notes).
- **Look-only**: the encounter and loadout panels call `OnLookOnly`; the History tab, the campaign page, the dice box and
  the fight panels show the look-only sentence as their message. Three panels also treat a refusal in a read-only session
  as look-only (`Session.IsReadOnly`).
- **Reload**: most reload after every outcome, still locked, so the page shows what is really saved. The fight panels also
  let waiting live updates through after unlocking.
- **Log**: the fight panels log only the kind of a failure, because what a fight holds is the DM's secret. The dice box
  does not log a timeout.
- **Read errors**: the dice box and the fight panels keep "could not read" and "could not save" in one field.
- **Changes that must not be ignored**: typed fight values, and the campaign's settings (selects and tick boxes). Ignoring one
  because another is still saving would lose it.

## Goals / Non-Goals

**Goals:** one tested implementation of the steps; the ten files named in the proposal use it; new copies are caught.

**Non-Goals:** converting all 24 files at once; a load state for lists; an undo or a command history; new texts.

## Decisions

1. **`UiAction` is a plain class held by the component**, not a base class and not a button component. It has `Busy`,
   `Message`, `Failed`, `Clear()` and `Task<bool> RunAsync(Func<Task<string?>> work, UiActionOptions options)`. `work`
   returns null for saved or the sentence to show. The result is true only when it saved.
   *Alternative:* a `<SaveButton>` component; rejected because saves also start from Enter or from another panel.
2. **`UiActionOptions` is a record** with two required functions, `FailureText(Exception)` and `LogFailure(Exception)`, and
   optional `Done`, `After`, `OnLookOnly` and `IsReadOnly`. The component decides what is logged and how, so the fight panels keep their
   secret and every log line stays as it is.
3. **Order of steps:** busy → return false and change nothing; lock and clear the message; run `work`; set the message;
   run `After` still locked, after success, refusal and failure alike; unlock in `finally`.
4. **Look-only:** recognised by `LookOnlyText.IsLookOnly`, or a refusal while `IsReadOnly` says so. It calls `OnLookOnly`,
   and without one it shows `LookOnlyException.Text`. It is never rethrown: a child component's unhandled exception ends the
   user's connection to the page. It is not logged as a failure.
5. **Cancellation and a closed browser** (`OperationCanceledException`, `JSDisconnectedException`) pass through after
   unlocking. Fight calls cannot end that way: `FightService.AskAsync` turns a cancelled ask into a `TimeoutException`.
6. **A failing `After`** goes to `LogFailure` and shows `FailureText` only when the action has no message of its own.
7. **Read errors get their own field** (`_readError`) in the dice box and the fight panels; the page shows
   `action.Message ?? _readError`, as the History tab does already.
8. **The fight tracker keeps its unguarded path for typed values**, renamed `ChangeNowAsync`. It shares the tracker's error line
   with the guarded actions, so there `UiAction` only holds the lock, for `GuardedAsync` and `AddMonstersAsync`.
9. **The campaign page has one `UiAction` per area:** members (invite, remove, leave, visibility, admin delete, add hero),
   Bastions, new note, and existing notes (edit, delete). `OnceAsync` goes away. `CampaignDetailModel.GuardAsync` stays for the settings,
   which must not be ignored; they are saved one after another, because each books save writes the whole list. Notes and Bastions keep
   `GuardAsync` inside their action, so a failure stays in the notice line. The model keeps its `Notice`; each action clears it when it starts.
   In the players' fight panel a typed initiative or concentration waits for the running change in the same way.
10. **Inviting keeps the typed email when it does not succeed.** Today it is cleared on every outcome, so
    `CampaignDetailModel.InviteAsync` returns whether it worked.
11. **`ActionMessage.razor`** draws the message with the existing classes: `error` with `role="alert"` when it failed, else
    `muted` with `role="status"`. `Review` shows a toast and reads `Message` itself.
12. **Guard test** beside `ClockGuardTests`: it searches `CompanionUI` for a hand-written lock (`_busy`, `_saving`, `_creating` or
    `_reviewing` set to `true`) and compares the count per file with its list. A new file, another count, or a
    listed file without one fails the test. `Bastions.razor` counts one flag that only opens a form.

## Risks / Trade-offs

- [A subtle difference between two wrappers gets lost] → each component's current behaviour is pinned by a test before
  it is converted, one component per commit.
- [Splitting the campaign page's one lock lets two saves run side by side] → the areas share no data.
- [The guard test matches a flag that is not a save] → it is on the list with a comment.

## Migration Plan

No data. Each component is its own commit and can be reverted alone.

## Open Questions

None.
