# Design-pattern proposal — 2026-12-22

A proposal, not a change: nothing here is built. It follows the full audit of the same night
([2026-12-22-full-audit.md](2026-12-22-full-audit.md)) and builds on the pattern review of the day before
([2026-12-21-design-patterns.md](2026-12-21-design-patterns.md)). Finding numbers such as C1 or E6 refer to the audit.

The question for each pattern was: which bugs of tonight would it have made impossible, or at least visible? A pattern
that prevents none of them is listed under "Not recommended". Counts were taken at commit `8d3431fc`.

## Short version

| # | Pattern | Where | Removes | Size | Advice |
| --- | --- | --- | --- | --- | --- |
| 1 | Command | Buttons that save (24 UI files) | Double clicks, stale messages, lost refusals | M, file by file | Do first |
| 2 | Strategy | Level-up choices (`LevelUpEngine`) | Choices that one place forgets | L, one choice at a time | Do second |
| 3 | Template Method | Campaign writes (repositories) | Forgotten refusal handling or announcement | M | New code first |
| 4 | Facade | `HeroDetail` page | Logic no test can reach | L | When the page is next changed |
| 5 | Command, again | The 14 companion tools of the chat | One 360-line method | M | Only when tools are added |

## 1. Command: one object for "the user pressed a button that saves"

**Today.** A button that saves has to do seven things: ignore a second click, clear the last message, run the work, show a
refusal, show the look-only bar when an admin is viewing, log and explain a failure, and unlock the button. This is written
by hand at 44 places in 24 files. Eight components have their own private `RunAsync` wrapper for it (`DiceBox`,
`EncounterLibraryPanel`, `CampaignEncountersPanel`, `EncounterSaveBar`, `SpellLoadoutsPanel`, `InitiativeTracker`,
`PlayerFightPanel`, `Review`), each a little different, and `CampaignDetail` has two (`OnceAsync` and `GuardAsync`).

**What it cost.** Every copy that forgot a step was a finding: E6 (a second click creates a second row), E9 and E12 (an old error
stays after a success; a refused note clears the text), F10 (two log entries).

**Proposal.** One small class in `CompanionUI/Live`, held by the component:

```csharp
private readonly UiAction _save = new();   // Busy, Message, Failed

private Task InviteAsync() => _save.RunAsync(
    work: () => Members.InviteAsync(Id, _email, _role, CancellationToken.None),
    failed: "The invite could not be sent. Try again.",
    onLookOnly: OnLookOnly,
    log: Log);
```

```razor
<button disabled="@_save.Busy" @onclick="InviteAsync">Invite</button>
<ActionMessage Of="_save" />
```

`work` returns null for success or the sentence to show, which most services already do. The class is plain C#, so the seven
steps are tested once instead of 44 times.

**How.** Build it from the best existing wrapper (`SpellLoadoutsPanel.RunAsync`), replace the eight private wrappers, then
convert the other places when their file is next touched.

**Cost.** One more type to know. A few buttons need two separate `UiAction`s on one page because they may run side by side.

## 2. Strategy: one class per kind of level-up choice

**Today.** A level-up choice (subclass, ability increase, spells, maneuvers, expertise and so on) is a text key. Four places
must agree on what the key means: `LevelUpEngine` makes the choice in the planning method, checks the answer, and applies it
in a `switch` of 11 labels and a `default`; `LevelStepPanel` draws it. Only three of the keys are constants
(`ChoiceKeys`); the rest are repeated string literals, against our own "no magic strings" rule.

**What it cost.** C1 (Battle Masters were never asked for maneuvers, and nothing failed) and C6 (an already taken fighting
style, maneuver or invocation could be picked again, because the check covered only some kinds).

**Proposal.**

```csharp
public interface ILevelChoice
{
    string Key { get; }                                                   // stored in the level history: never change it
    Task<StepChoice?> OfferAsync(LevelContext ctx, CancellationToken ct); // null: this level does not ask for it
    string? Refuse(StepChoice choice, string answer, CharacterSheet sheet);
    Task ApplyAsync(LevelContext ctx, StepChoice choice, string answer, CancellationToken ct);
}
```

`SubclassChoice`, `AbilityIncreaseChoice`, `SpellChoice`, `ManeuverChoice` and the others each hold their three rules
together. The engine keeps an ordered list of them and becomes a loop. A new kind of pick (Arcane Shots, Runes and Elemental
Disciplines are still missing) becomes one new class with its own test.

A test can then check every strategy the same way: what it offers it accepts, what it accepts it applies, and what was taken
is not offered again. That one test would have caught C1 and C6.

**How.** One choice at a time, starting with maneuvers and fighting style, with the old `switch` as the fallback until it is
empty. The saved level histories keep their keys, so no data changes.

**Cost.** The largest of the five, in code that every hero depends on. The order of the choices matters today (skills before
expertise, subclass before its picks), so the list must state it explicitly. The existing replay tests are the safety net.

## 3. Template Method: one skeleton for a campaign write

**Today.** Every write to campaign data has the same steps: run the change, turn a database refusal into "not allowed",
commit, then announce it to open pages. The announcement after the commit is a project rule that only reviewers enforce. The
refusal is caught by hand at 25 places in 10 repositories, three of which define their own constant for the same error code.
`HeroSpellLoadoutRepository.Guard` and `CampaignRepository.GuardedAsync` are already private versions of this idea.

**What it cost.** B1 (saving a loadout without a change said "You cannot change this hero's loadouts") came from reading
"0 rows changed" as a refusal. Yesterday's review found inserts with no refusal handling at all.

**Proposal.** The skeleton in one place, with the steps passed in as functions, which is how Template Method is normally
written in C# without a base class:

```csharp
return await write.RunAsync(
    change: async db => { db.CampaignHistoryEntries.Add(entry); await db.SaveChangesAsync(ct); return entry.Id; },
    announce: id => new CampaignChange(campaignId, CampaignPart.History, id),
    ct);
// WriteResult<long>: Saved(id) | NothingToChange | Refused | Conflict(constraint)
```

`announce` is a required parameter. A write that should tell nobody has to say so, with `CampaignChange.None` and a reason. The result
separates "nothing to change" from "refused", which is exactly what B1 mixed up.

**How.** Use it for the Maps repository, which is the next new write path, then for a repository when it is next changed.
Rewriting the working ones all at once gains little.

**Cost.** Low. Deletes with `ExecuteDeleteAsync` and the `SECURITY DEFINER` functions raise a different exception type, so the skeleton must cover both.

## 4. Facade: a page model for the hero page

**Today.** `HeroDetail.razor` is 1605 lines and asks for 15 services. What the page may show and do is decided in the middle
of the markup, so a test has to build all of it. E3 (a player was offered old sheets that could not open), E13 (`?edit=true`
opened the editor for someone who may not edit) and E16 (a slow answer put one spell's text under another spell's name) were all
logic of this kind, in a place where no plain test looks.

**Proposal.** `HeroPageModel`, a plain class that hides the services behind what the page needs: `LoadAsync`,
`CanEdit`, `CanSeeSheets`, `OpenSheetAsync`, `SaveAsync`, `OpenSpellAsync`. This is what `CampaignDetailModel` and `CampaignsPageModel`
already do, so it copies a house style rather than adding one.

**How.** Move one area at a time (rights, then snapshots, then the editor). `HeroCreate` (1073 lines), `LevelUpWizard` (1017)
and `EncounterPanel` (1006) can follow if the first one proves its worth.

**Cost.** Large, with no visible result for a user. Do it when the hero page has to change anyway.

## 5. Command, again: one class per companion tool

`CompanionToolset.CompanionTools` creates 14 chat tools as lambdas in one method of about 360 lines. Some lambdas also hold
rules; the crafting tool is the clearest case. One class per tool (name, description, `InvokeAsync`) would let each be tested on its
own. No finding of the audit came from here, and any change of a tool's text needs a chat eval on the GPU, so this
waits until tools are added.

## Small helpers, not patterns

- **A load state.** E1, E2, E14 and F7 are the same bug: an empty list is drawn as "nothing here" before it was read. A
  `Loadable<T>` with `NotRead`, `Read` and `Failed`, and a `<Loaded>` component that draws the empty text only in `Read`,
  makes it impossible to forget. It resembles the State pattern, but it is just a type. Cheap, and worth doing together with number 1.
- **A cache helper** for "an empty answer is kept only briefly". This is written by hand at 14 places with different times. A Decorator
  would be the textbook answer; one extension method on the cache does the same with less.
- **One reader for the structured book tables**, which four classes parse on their own (item 5 of yesterday's review).

## Patterns we already use well

| Pattern | Where |
| --- | --- |
| Observer | Live updates: `ILiveAnnouncer`, `LiveWorker`, `LiveUpdates.razor` |
| Mediator | `TableActor`: pages, fights and rolls never talk to each other directly |
| Facade | `FightService` and `RollService`: the only way for a page to reach a fight or a roll |
| Command with replay | The fight's journal: each change is a command, stored and replayed after a restart |
| Memento | Hero snapshots: an old sheet can be opened as it was |

## Not recommended

- **Strategy per edition (2014 and 2024).** Tempting, but most edition checks are one line, and the real differences already
  live in the book data. Two class trees would double the files for little gain.
- **State pattern for a fight.** `FightRules` is a set of pure functions over one record, and it is among the best-tested code
  here. Objects per state would make it harder to follow.
- **Visitor over the entity types.** New entity types are rare and new operations are few.
- **Singleton and Abstract Factory by hand.** The service container already does both jobs.
- **A generic repository base class.** The repositories differ in exactly the parts that matter (who may read what). Number 3
  shares the steps without hiding the queries.

## Suggested order

1. Number 1 and the load state together: they touch the same components, and they cover the largest group of tonight's bugs.
2. Number 3 as part of the Maps work, which needs a new campaign write anyway.
3. Number 2, starting with maneuvers and fighting style.
4. Numbers 4 and 5 only when that code has to change for another reason.
