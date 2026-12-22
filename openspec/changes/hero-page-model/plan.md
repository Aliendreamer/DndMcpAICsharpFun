# Hero Page Model Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development to implement this plan
> task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** the hero page's decisions live in `HeroPageModel`, tested without drawing the page; the page looks and works as before.

**Architecture:** `HeroDetail.razor` keeps markup, route and query parameters, navigation and component references.
`HeroPageModel` holds state and rules, reads through `IHeroPageSource`, and reaches the planner and the loadouts panel
through `IHeroPagePanels`, which the page implements. Methods that end elsewhere return a `HeroPageStep`.

**Tech Stack:** C# / .NET 11, Blazor Server, bUnit, NSubstitute, AwesomeAssertions.

**Spec:** `design.md` and `specs/` in this folder. `shared-save-action` is built, so design 10 applies: `UiAction`.

## Global Constraints

- No visible change: same texts, buttons, order, CSS classes, addresses and history entries (`replace`, `forceLoad`).
- The model has no Blazor types and never navigates. Its methods run only from component callbacks.
- One read (`ReadAsync`) for the first load and every reload; one rights rule (`HeroPageRules.CanEditHero`).
- Unsaved edits and an open level plan are never replaced; a newer version raises the notice.
- A failed side read (Bastion links, move targets, spell lists, equipment list, class rules, breakdowns) leaves its part empty and
  is logged as a warning with the hero's id, never the sheet.
- On a live access change of the reader's own hero the access is read before the hero (comment in `OnLiveAsync`).
- Existing tests keep passing unchanged, apart from registering the source and `SaveActionGuardTests` losing its `HeroDetail` line.
- Warnings are errors. Serena tools for code edits. One commit per area; the page works after each.

## Review Focus

- Another hero opened while the first load, a live reload, a save, a review or a level-up read is running: the late answer is dropped.
- The page left (disposed) during a read: no navigation.
- The hero leaves its campaign while the editor or a level plan is open, then Save, Cancel, or closing the planner.
- A failed "Load the new version": edits and notice stay, the message shows, the button unlocks.
- A second press of Save, Delete, Move or Unlink while the first runs.

---

### Task 1: Page tests for what the page does now

**Files:** modify `DndMcpAICsharpFun.Tests/Components/HeroPageTests.cs`.

- [ ] Compare the scenarios of the spec with `HeroPageTests`, `CampaignDetailPageTests`, `Live/LiveFixRoundTests`, `Live/EditNoticeTests`, and
  add page tests for those without one: role changed while open (Co-DM to Viewer: Edit and Level up go away), two heroes opened
  quickly, the hero changed during a review, removed from the campaign while editing then Save (typed value saved, address
  `/heroes/{id}`), Bastion links failing (2024 campaign, sheet still shown).
- [ ] They pass against today's page. "Failure is logged" is not true today for the links: write that assertion in task 2.

### Task 2: Source, model, reading and rights

**Files:** create `CompanionUI/Pages/Campaigns/{IHeroPageSource,HeroPageModel}.cs`,
`DndMcpAICsharpFun.Tests/Components/HeroPageModelTests.cs`; modify `HeroDetail.razor`, the DI extension that registers the
page services, `HeroPageTests.cs` (registration).

**Produces:**

```csharp
public sealed record HeroRead(
    Hero Hero, DndVersion Edition, CampaignAccessInfo? Access, IReadOnlyList<HeroSnapshotMeta> Snapshots,
    HeroBuildStatus? Build, IReadOnlyList<BastionLink> Bastions, string? CampaignName);

public interface IHeroPageSource   // tasks 3 and 4 add their own members
{
    Task<HeroRead?> ReadAsync(long heroId, long userId, CancellationToken ct);
    Task<CampaignAccessInfo?> AccessAsync(long campaignId, long userId, CancellationToken ct);
    Task<HeroSnapshot?> SnapshotAsync(long snapshotId, long userId, CancellationToken ct);
    HeroMovePicker MovePicker(long userId, DndVersion edition);
}

public interface IHeroPagePanels
{
    bool PlanOpen { get; }                              // the wizard's InProgress
    bool PlanSaving { get; }                            // the wizard's Locked
    Task RestartPlanAsync(CharacterSheet sheet);
    Task ReloadLoadoutsAsync();
}

public abstract record HeroPageStep
{
    public sealed record Stay : HeroPageStep;
    public sealed record GoTo(string Address, bool ForceLoad = false, bool Replace = false) : HeroPageStep;
    public sealed record OwnPage : HeroPageStep;        // this address without ?edit, or the practice page after leaving; replaces
}

public sealed class HeroPageModel(IHeroPageSource source, IHeroPagePanels panels, long userId, ILogger log);
```

- [ ] Model tests with a fake source: rights for owner, Co-DM, Player, Viewer, practice hero, archived campaign (edit, old sheets,
  owner buttons, tabs); not found; a campaign the reader can't open leads to `/campaigns`; two heroes opened quickly; a
  failing Bastion read is logged and leaves the list empty.
- [ ] `OpenAsync(heroId)` returns a step; the page's `LoadHeroAsync` and `ReadHeroAsync` are gone.

### Task 3: Tabs, old sheets, live updates, spell popup

**Files:** modify `HeroPageModel.cs`, `IHeroPageSource.cs` (`SpellAsync(name, edition, ct)`), `HeroDetail.razor`, `HeroPageModelTests.cs`.

- [ ] Tabs and old sheets (`Tab`, `Tabs`, `ChangeTabAsync`, `ViewSnapshotAsync`, `ClearSnapshot`): tests per role, with and without a
  saved sheet; an old sheet that arrives after another hero was opened is dropped. Commit.
- [ ] Live updates (`OnLiveAsync(LiveChange)`, `LoadNewVersionAsync`, `LeftCampaign`, notice): move `OnLiveAsync`,
  `BecomePracticeAsync`, `ApplyAccess`, `ReloadSameHeroAsync`, `ApplyHeroAsync`, `LoadNewVersionCoreAsync`, `GoPracticeIfLeft` with
  their comments. Tests: every line of Review Focus that names a live change, and the read order (access before hero). Commit.
- [ ] Spell popup (`OpenSpellAsync`, `CloseSpell`): answers in the wrong order. A failed lookup is logged and shows the popup as it does today. Commit.

### Task 4: Editor, saving, and the other buttons

**Files:** the same, plus `DndMcpAICsharpFun.Tests/Architecture/SaveActionGuardTests.cs`.

- [ ] Editor (`EnterEditAsync`, `LeaveEdit`, `ToggleAttuneAsync`, `Managed`, `BasicsManaged`, `CurrentAc`, option lists, class
  rules, breakdowns) and `SaveAsync` through `UiAction`. Source members: `EditOptionsAsync`, `ReplayAsync`, `AttuneErrorAsync`,
  `RecomputeAsync`, `SaveSheetAsync`. Tests: a language that is not in the book, a managed hero (classes kept, magic bonus from
  items), a failed save keeps the edits, a class not on file shows its own text, a newer version saved while the editor opened. Commit.
- [ ] Delete, move, build link, build review, level taken, through `UiAction` where they save. Tests: success with the address to
  go to, refusal, look-only, the hero changed during the review. Commit.
- [ ] The page's code block asks only for `IHeroPageSource`, `NavigationManager` and the log. Small display helpers may stay.

### Task 5: Finish (coordinator)

- [ ] Full suite, build without warnings, app rebuilt; open, edit, save and level a hero, old sheet and spell, at 1280 and 390 px;
  tasks ticked, change archived.
