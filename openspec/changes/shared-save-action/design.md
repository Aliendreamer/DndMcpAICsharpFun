# Design

## Context

See proposal.md for why. The copies look alike but differ in ways that matter:

- **Refusal**: a sentence (`EncounterResult.Error`, `LoadoutResult.Error`), an enum turned into a sentence
  (`RollRefusal`, `FightRefusal`), or `false`/`null` (history and notes).
- **Look-only**: most panels call `OnLookOnly`; `HistoryTab`, `DiceBox` and the fight panels show the look-only sentence
  as their message. `CampaignEncountersPanel` and `SpellLoadoutsPanel` also treat a refusal in a read-only session as look-only.
- **Reload**: most reload after every outcome, still locked, so the page shows what is really saved. `PlayerFightPanel`
  also lets waiting live updates through after unlocking.
- **Fight tracker**: `GuardedAsync` ignores a second press, but typed values (hit points, initiative) go through the plain
  `RunAsync` on purpose: ignoring one would lose what the DM typed.

## Goals / Non-Goals

**Goals:** one tested implementation of the steps; the ten files named in the proposal use it; new copies are caught.

**Non-Goals:** converting all 24 files at once; a load state for lists; an undo or a command history; new texts.

## Decisions

1. **`UiAction` is a plain class held by the component**, not a base class and not a button component. It has `Busy`,
   `Message`, `Failed`, `Clear()` and `Task<bool> RunAsync(Func<Task<string?>> work, UiActionOptions options)`. `work`
   returns null for saved or the sentence to show. The result is true only when it saved.
   *Alternative:* a `<SaveButton>` component; rejected because many saves start from a select, a tick box or Enter.
2. **`UiActionOptions` is a record** made once per component and varied with `with`: `What` (for the log, fixed text and
   ids only, never typed text), `FailedText`, `Log`, and optional `Done`, `After`, `OnLookOnly`, `IsReadOnly`, `Explain`
   (turns a known exception into a sentence: the dice box's timeout, the review page's `ArgumentException`).
3. **Order of steps:** busy → return false and change nothing; lock and clear the message; run `work`; set the message;
   run `After` still locked, after success, refusal and failure alike; unlock in `finally`.
4. **Look-only:** recognised by `LookOnlyText.IsLookOnly`, or a refusal while `IsReadOnly` says so. It calls `OnLookOnly`,
   and without one it shows `LookOnlyException.Text`. It is never rethrown: a child component's unhandled exception ends the
   user's connection to the page.
5. **Cancellation and a closed browser** (`OperationCanceledException`, `JSDisconnectedException`) pass through after unlocking.
   The fight panels catch everything today, so their conversion checks that no fight call can time out as a cancellation;
   if one can, `Explain` handles it.
6. **A failing `After`** is logged and shows `FailedText` only when the action has no message of its own.
7. **The fight tracker keeps its unguarded path for typed values**, renamed so its purpose is clear. Only
   `GuardedAsync` and `AddMonstersAsync` move to `UiAction` (which is why `RunAsync` returns a bool).
8. **One `UiAction` per thing that may run on its own.** The campaign page gets one each for invites, notes, Bastions and
   settings; the History tab keeps one for the whole tab, as today.
9. **`CampaignDetailModel.GuardAsync` and the page's `OnceAsync` go away** once nothing calls them. The model's `Notice` stays:
   it also carries live-update lines.
10. **`ActionMessage.razor`** draws the message with the existing notice and error classes and `role="status"` or
    `role="alert"`. Components that show a toast (`Review`) read `Message` themselves.
11. **Guard test** beside `ClockGuardTests`: it searches `CompanionUI` for hand-written busy flags (`_busy = true` and its
    named variants) and compares the count per file with a list of the 14 remaining files. A new file, a higher count, or a
    list entry that no longer matches fails the test.

## Risks / Trade-offs

- [A subtle difference between two wrappers gets lost] → each component's current behaviour is pinned by a test before
  it is converted, one component per commit.
- [An action with two locks where there was one lets two saves run side by side] → decision 8 lists the split; notes and
  invites share no data.
- [The guard test matches a flag that is not a save] → such a flag goes on the list with a reason.

## Migration Plan

No data. Each component is its own commit and can be reverted alone.

## Open Questions

None.
