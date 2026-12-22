# Shared Save Action Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development to implement this plan
> task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** one tested object runs the steps of every button that saves; ten UI files use it.

**Architecture:** `UiAction` (plain C#) holds the lock and the message; the component passes the work and two functions for the
failure text and the log. `ActionMessage.razor` draws the message. A guard test stops new hand-written locks.

**Tech Stack:** .NET 11, Blazor Server, xunit v3, AwesomeAssertions, bUnit, Testcontainers.

**Spec:** `openspec/changes/shared-save-action/` (proposal.md, design.md, specs/ui-save-actions/spec.md)

## Global Constraints

- Work on `main`; stage files by name; commit messages end with
  `Co-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>`. Never push, never `git stash`. Never stage `.serena/project.yml`,
  `.claude/loop.md`, `.claude/output-styles`, `.claude/launch.json` or anything under `Config/`.
- Read and edit C#, Razor and Markdown with Serena tools (`replace_content` in literal mode, `replace_symbol_body`,
  `create_text_file`); no sed or python on them. Check `git diff` before each commit.
- `dotnet build` and `dotnet test` need the sandbox off; Docker must be running. Warnings are errors.
- User-facing texts, CSS classes and log messages stay as they are unless a step says otherwise.
- Never log what a fight holds; the fight panels log only the exception's type name.
- Test first: write the test, see it fail (or, for "pin" tests, pass on the old code), then change the code.

## Review Focus

- A second press while the first is still waiting for the database → one save (every converted component).
- A hit point change, or a book tick, while another is still saving → both saved (tasks 3 and 4).
- A look-only refusal in a component without `OnLookOnly` → the look-only sentence; the page stays connected (task 1).
- The reload after a save fails → the button unlocks and the save's own message stays (task 1).
- A read error next to a save error → a later good read clears only the read error (task 3).

---

### Task 1: UiAction, ActionMessage and the guard test

**Files:**

- Create: `CompanionUI/Live/UiAction.cs`, `CompanionUI/Components/ActionMessage.razor`
- Test: `DndMcpAICsharpFun.Tests/Live/UiActionTests.cs`, `DndMcpAICsharpFun.Tests/Components/ActionMessageTests.cs`,
  `DndMcpAICsharpFun.Tests/Architecture/SaveActionGuardTests.cs`

**Interfaces — produces** (namespace `DndMcpAICsharpFun.CompanionUI.Live`):

```csharp
public sealed record UiActionOptions(Func<Exception, string> FailureText, Action<Exception> LogFailure)
{
    public UiActionOptions(string failureText, Action<Exception> logFailure);  // the same text for every failure
    public string? Done { get; init; }            // shown after a save
    public Func<Task>? After { get; init; }       // runs locked, after every outcome
    public Func<Task>? OnLookOnly { get; init; }
    public Func<bool>? IsReadOnly { get; init; }
}

public sealed class UiAction
{
    public bool Busy { get; }
    public string? Message { get; }
    public bool Failed { get; }                   // Message is a refusal or failure, not Done
    public void Clear();                          // message only, never the lock
    public Task<bool> RunAsync(Func<Task<string?>> work, UiActionOptions options);
}
```

`ActionMessage` has one parameter `UiAction Of` and optional `string? Class` added to its class list.

- [ ] **Step 1:** `UiActionTests`, one test each:
  - `SecondPress_WhileRunning_DoesNothing`: work waits on a `TaskCompletionSource`; the second `RunAsync` returns false, runs nothing
    and keeps `Message`; after release `Busy` is false.
  - `Start_ClearsTheLastMessage`; `Refusal_ShowsTheSentence_AndReturnsFalse` (nothing logged); `Success_ReturnsTrue_ShowsDone`.
  - `RefusalInReadOnlySession_IsLookOnly`; `LookOnlyException_CallsOnLookOnly_AndIsNotLogged`;
    `LookOnlyException_WithoutHandler_ShowsTheLookOnlyText` (`LookOnlyException.Text`, `Failed` true, nothing thrown).
  - `Failure_IsLoggedOnce_AndShowsFailureText`; `Cancellation_PassesThrough_AndUnlocks`;
    `ClosedBrowser_PassesThrough_AndUnlocks` (`JSDisconnectedException`).
  - `After_RunsLocked_AfterSuccessRefusalAndFailure` (theory); `FailingAfter_IsLogged_KeepsTheRefusal`;
    `FailingAfter_AfterSuccess_ShowsFailureText`.
- [ ] **Step 2:** run `dotnet test DndMcpAICsharpFun.Tests --filter "FullyQualifiedName~UiActionTests"`; expect compile errors.
- [ ] **Step 3:** implement `UiAction` by design decisions 3-6. A failing `After` after a success still returns true: it was saved.
- [ ] **Step 4:** `ActionMessageTests`: nothing drawn without a message; `<p class="error" role="alert">` when `Failed`; else
  `<p class="muted" role="status">`. Implement.
- [ ] **Step 5:** `SaveActionGuardTests`, modelled on `ClockGuardTests`: search `*.razor` and `*.cs` under `CompanionUI`, comments ignored,
  for `(?<![A-Za-z0-9_])_(busy|saving|creating|reviewing)\s*=\s*true`. The list is a dictionary of relative path to count, today 24 files
  and 45 matches; comment the extra one in `Bastions.razor` (it opens a form). Tests: `NoNewHandWrittenLocks` (exact match both ways, the
  message names the file), and `Guard_FlagsANewFile_AndAStaleEntry` on a temporary folder.
- [ ] **Step 6:** run the three test classes; all pass. Commit `feat(ui): one shared action for buttons that save, and a guard against new copies`.

---

### Task 2: Encounter and loadout panels

**Files:** Modify `CompanionUI/Components/{SpellLoadoutsPanel,CampaignEncountersPanel,EncounterLibraryPanel,EncounterSaveBar}.razor`,
`SaveActionGuardTests.cs`. Test: `SpellLoadoutsPanelTests.cs`, `EncounterLibraryComponentsTests.cs`.

**Interfaces — consumes:** `UiAction`, `UiActionOptions`, `ActionMessage` from task 1.

- [ ] **Step 1:** add double-press tests where missing: saving a loadout, using an encounter in a campaign, deleting from
  the library, "Save…" in the save bar. Hold the write with `GatedDbFactory`, press twice, release, expect one write. They pass on the old code.
- [ ] **Step 2:** in the three panels replace `_busy`, `_message` and the private `RunAsync` with one `UiAction _save` and one options
  field: `FailureText` = the panel's existing `FailedText`, `LogFailure` = its existing log line, `After` = `LoadAsync`,
  `OnLookOnly` = `OnLookOnly.InvokeAsync`, `IsReadOnly` = `() => Session.IsReadOnly`. Work returns `result.Error`. The places that
  set `_message = null` call `_save.Clear()`.
- [ ] **Step 3:** `EncounterSaveBar`: `Done` is `SavedText` or `UpdatedText`; on success the work closes the form and awaits the
  callback before returning null; no `After`, no `IsReadOnly`. Keep its `<span class="… enc-save-message">` markup, reading
  `_save.Message` and `_save.Failed`.
- [ ] **Step 4:** shorten the guard list by these 4 files. Run the two test classes and `SaveActionGuardTests`; all pass.
- [ ] **Step 5:** one commit per component: `refactor(ui): <component> uses the shared save action`.

---

### Task 3: Game table panels and the review page

**Files:** Modify `CompanionUI/Components/{DiceBox,PlayerFightPanel,InitiativeTracker}.razor`, `CompanionUI/Pages/Review/Review.razor`,
`SaveActionGuardTests.cs`. Test: `DiceBoxTests.cs`, `FightPanelsTests.cs`, `ReviewPageTests.cs`.

- [ ] **Step 1:** pin tests, passing on the old code where the behaviour exists: two quick hit point changes on the DM tracker are both sent;
  a double press on "Next turn" sends one; a timeout on a roll shows `DiceBoxRules.TimeoutText`; after a failed read and a good
  one the read error is gone but a refusal stays.
- [ ] **Step 2:** `DiceBox`: `UiAction _roll` plus `_readError` for the three `_message ??=` reads and the hero read. Shown:
  `_roll.Message ?? _readError`. `FailureText`: `TimeoutException` → `TimeoutText`, else `UnreachableText`. `LogFailure` logs as today and
  skips `TimeoutException` and `InvalidOperationException`. `After` = `LoadRollsAsync`. Starting an action clears `_readError`. Check whether a roll
  call can end in `OperationCanceledException`; if so, turn it into a `TimeoutException` in the roll service, as
  `FightService.AskAsync` does, with a test.
- [ ] **Step 3:** `PlayerFightPanel`: `UiAction _act` plus `_readError`; `FailureText` = `FightTrackerRules.WriteFailureText`; `LogFailure` =
  the existing `LogFailure("a change to", ex)` (type name only); `After` = `ReloadAsync`. `_typing = null` stays at the start, and
  `FlushLiveAsync` runs after `RunAsync` returned, only when this press was not ignored.
- [ ] **Step 4:** `InitiativeTracker`: rename the plain `RunAsync` to `ChangeNowAsync` (same body, `_error` stays). `GuardedAsync` becomes a call
  of `UiAction _act` whose work awaits `ChangeNowAsync(action)` and returns null, then `FlushLiveAsync` as today. `AddMonstersAsync` uses the
  same `_act` and keeps its own catch, reload, return value, `StateHasChanged` and flush. `_busy` reads become `_act.Busy`.
- [ ] **Step 5:** `Review`: `UiAction _act`. Entity check first. `FailureText`: `ArgumentException` → its message, else
  `$"Failed: {ex.Message}"`. `LogFailure` is new: a warning with the entity id, not for `ArgumentException`. The success sentence set by each
  action stays in `_message`; the toast shows the failure, else `_message`. `_error` goes away; its readers use `_act.Failed`.
- [ ] **Step 6:** shorten the guard list by these 4 files; run the three test classes and the guard. One commit per component.

---

### Task 4: Campaign page and History tab

**Files:** Modify `CompanionUI/Pages/Campaigns/{HistoryTab,CampaignDetail}.razor`, `CampaignDetailModel.cs`, `SaveActionGuardTests.cs`.
Test: `HistoryTabTests.cs`, `CampaignPageTests.cs`, and the existing tests of `CampaignDetailModel`.

- [ ] **Step 1:** new tests, failing first where the old code is wrong: a double press on confirming a history delete, on saving a note edit and on
  deleting a note runs one write and shows no error; two quick book ticks are both saved; a refused invite keeps the email and a successful one
  clears it; a refused new note keeps title and text.
- [ ] **Step 2:** `HistoryTab`: one `UiAction _act` for "Show older", add, edit and delete. Validation returns its sentence from the work. The failure text
  is `CampaignDetailModel.FailureNotice`, the log line stays with its action name. The line at the top shows `_act.Message ?? _readError`.
  A refused edit still reloads the list.
- [ ] **Step 3:** `CampaignDetailModel`: `InviteAsync` returns `Task<bool>` (true for `Invited` and `RoleUpdated`); add `ClearNotice()`.
- [ ] **Step 4:** `CampaignDetail`: four actions `_memberAct`, `_bastionAct`, `_newNoteAct`, `_noteAct` (design 9), each started through one
  private helper that clears the notice. Every button of an area is disabled while its action is busy. Members and add hero: the model
  writes the notice itself, so the work returns null. Notes and Bastions: the sentence comes back from the work and is drawn where
  `_addNoteError`, `_editNoteError` and `_bastionError` are drawn now; those fields go away. `OnceAsync` goes away. The settings
  (`OnUsesBastionsChangedAsync`, `OnSettingChangedAsync`, `OnEditionChangedAsync`, `OnBookToggledAsync`) keep `GuardAsync` and are never ignored.
- [ ] **Step 5:** take both files off the guard list; 14 files stay. Run both component test classes, the model's tests and the guard. Two commits:
  `refactor(campaigns): the History tab uses the shared save action`, `fix(campaigns): …` for the page, naming the double press on notes and
  the kept invite email.

---

### Task 5: Finish (coordinator)

- [ ] CLAUDE.md sentence, `pnpm lint:md`, full suite, build, app rebuild, browser check (tasks.md 5.1-5.3), review of all diffs.
