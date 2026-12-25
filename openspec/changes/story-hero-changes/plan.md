# Story Hero Changes Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: superpowers:subagent-driven-development, task by task.

**Goal:** A pasted story also changes hit points, slots, uses, experience and treasure, and the party gets a stash.

**Architecture:** Heads and changes are read and worked out by pure code on top of `HeroStateRules.Apply`; `StoryRepository`
saves them in its one transaction; the stash is a small repository of its own. **Spec:** `design.md` and `specs/` beside this
file decide when this plan is unclear.

**Order:** Tasks 1 and 2 at the same time in separate copies (they share no file). Then 3, then 4.

## Global Constraints

- Serena for every tracked code file; never sed, python or heredoc on code. Read `git diff` of each file before a commit.
- Failing test first. Only the affected classes (`--filter-class "*Name*"`, `*` only at the start or end). Never the whole
  suite or the browser tests, never `dotnet format`.
- Test rules of CLAUDE.md: a rule once at the lowest place, a table as one test in an `AssertionScope`.
- Database tests: `[Collection("postgres")]`, `PostgresFixture`, as `dnd_app`.
- Never log or store the story's text, a name, a title or an amount. Enums, no magic strings. Warnings are errors.
- A secret item never shows in a label, count, refusal or log entry seen by others.
- New `.cs` files end without a newline. No `git stash`, no `git add -A`, no push.

## Review Focus

- `#hp Mira 12` for a hero with temporary hit points: ends at 12 with none.
- `#treasure Mira: 50 gp, 20 gp`: both count. `0 gp`, `-5 gp` and `x0` ask.
- A hero named "Mira" and one named "Mira the Red" in the same story: the longest whole name wins, as in `#roll`.
- `#xp shared 2` for three heroes: nobody gets anything, so the line says so and is not saved.
- The stash of an archived campaign can be read and not changed; a deleted campaign takes its stash along.

---

### Task 1: The stash (parallel with Task 2)

**Files:** migration `PartyStash`; create `Domain/CampaignStash.cs`, `Domain/CampaignStashItem.cs`,
`Features/Campaigns/Stash/StashRepository.cs`, `Features/Campaigns/Stash/StashLog.cs`,
`Features/Campaigns/Stories/ExperienceLog.cs`, `CompanionUI/Components/StashPanel.razor`; modify `AppDbContext`,
`Domain/CampaignLogEntry.cs` (kinds `Experience`, `Stash` at the end), `CampaignPart.cs` (`Stash` at the end), the places
that switch over both enums, `CampaignLogTexts.cs`, `SessionJournal.cs`, `PartyTab.razor`, `CampaignDetail.razor` (live
plan), `UserPurgeService.GlobalEntityTypes` if its test asks. Tests `Campaign/StashRepositoryTests.cs` and rows in
`RlsPolicyMatrixTests`.

```csharp
public sealed record StashLine(long Id, string Name, int Quantity);
public sealed record StashView(Coins Coins, IReadOnlyList<StashLine> Items, bool CanChange);
public sealed record StashItem(string Name, int Quantity);          // what goes in
public enum StashResult { Done, NotAllowed, NotEnough, TooMany, BadAmount, InFight, HeroNotActive, Unreadable, Changed, PurseFull }
public sealed class StashRepository
{
    public Task<StashView?> ReadAsync(long campaignId, CancellationToken ct);                 // null: not a member
    public Task<StashResult> PutAsync(long campaignId, Coins coins, IReadOnlyList<StashItem> items, CancellationToken ct);
    public Task<StashResult> TakeAsync(long campaignId, Coins coins, long? itemId, int quantity, CancellationToken ct);
    public Task<StashResult> HandOutAsync(long campaignId, long heroId, Coins coins, long? itemId, int quantity, CancellationToken ct);
    internal static Task<StashResult> PutInAsync(AppDbContext db, long campaignId, Coins coins, IReadOnlyList<StashItem> items, CancellationToken ct); // in the caller's transaction, no log entry
}
public enum StashMove { In, Out, ToHero }
public sealed record StashLogPayload(StashMove Move, Coins Coins, IReadOnlyList<StashItem> Items, string? Hero, bool FromStory = false);
public sealed record ExperienceLogHero(long HeroId, string Hero, int Xp);
public sealed record ExperienceLogPayload(IReadOnlyList<ExperienceLogHero> Heroes, bool FromStory = false);
```

`app_hero_receive(hid bigint, seen bigint, items jsonb, xp integer) RETURNS text`: the newest text of `app_hero_give`
(migration `SecretGifts`) with several lines `{Name, Quantity, Secret}` and experience added to `ExperiencePoints`; at most 50
items, quantity 1 to 999, xp 0 to 1,000,000, never both empty; the answers are the names of `GiftResult`. The version's label
is 'Treasure' or 'Experience' and never names an item; when everything in it is secret it is empty.

- [ ] Tests: who reads and writes (member, watcher, player, Co-DM, archived; rows of the matrix); hand-out moves once, also
  at the same time; more than there is; a hero in a fight; `app_hero_receive` adds to an existing sheet and refuses an old
  version; the log entry. The panel: buttons only for the DMs.
- [ ] Commit `feat(stash): a stash for the party`.

### Task 2: Reading and planning (parallel with Task 1)

**Files:** create `Features/Campaigns/Stories/StoryHeads.cs`, `Features/Campaigns/Stories/StoryChanges.cs`; tests
`Campaign/StoryHeadsTests.cs`, `Campaign/StoryChangesTests.cs`. `StoryPlanner` and `StoryParser` stay as they are; Task 3
joins them.

```csharp
public closed record StoryChange
{
    public sealed record Hp(int Amount, bool Sets) : StoryChange;      // -7, +5 or "has 12"
    public sealed record Slots(int SlotLevel, int Count) : StoryChange;
    public sealed record PactSlots(int Count) : StoryChange;
    public sealed record HitDice(int Size, int Count) : StoryChange;
    public sealed record Uses(string Name, int Count) : StoryChange;
    public sealed record Experience(int Amount) : StoryChange;
    public sealed record Treasure(Coins Coins, IReadOnlyList<StoryItem> Items) : StoryChange;
}
public sealed record StoryItem(string Name, int Quantity, bool Secret);
public enum XpTo { Unsaid, Each, Shared, Hero }
public sealed record XpHead(XpTo To, string Subject, int? Amount);
public sealed record TreasureHead(string Subject, bool Party, Coins Coins, IReadOnlyList<StoryItem> Items, string? Problem);
public static class StoryHeads   // each gives a problem in words instead of guessing
{
    public static (string Subject, StoryChange? Change, string? Problem) Hp(string head);
    public static (string Subject, StoryChange? Change, string? Problem) Spent(string head);
    public static (string Subject, StoryChange? Change, string? Problem) Use(string head);
    public static XpHead Xp(string head);
    public static TreasureHead Treasure(string head, string body);   // one thing per line in the body, commas in the head
}

/// What one hero is before the story. ChangedOn: the browser's day of State.UpdatedAt.
public sealed record StoryHeroNow(long Id, string Name, CharacterSheet Sheet, HeroState State, HeroBooks Books,
    HeroStanding Standing, bool InFight, DateOnly ChangedOn);
/// One change of one hero: Key is stable for the text (line and hero), Before and After are words such as "20 of 30 HP".
public sealed record StoryHeroChange(string Key, int Line, long HeroId, StoryChange Change);
public sealed record StoryChangeRow(StoryHeroChange Of, string Before, string After, bool Ticked, string? Problem, string? Notice);
public sealed record StoryHeroResult(long HeroId, DateTime Stamp, HeroState Next, IReadOnlyList<StoryItem> Items, int Xp, Coins Coins);
public static class StoryChanges
{
    public static (IReadOnlyList<StoryChangeRow> Rows, IReadOnlyList<StoryHeroResult> Results) Work(
        IReadOnlyList<StoryHeroChange> changes, IReadOnlyList<StoryHeroNow> heroes, DateOnly storyDay,
        IReadOnlyDictionary<string, bool> ticks, ItemNames names);
    public static int Share(int total, int heroes);
}
```

`ticks` holds only what the DM touched; without an entry D3 and D6 decide. A row with a `Problem` is never in the results.
Names of uses match the counters of `FeatureUseRules.Read` and the hero's own ones, ignoring case; two of the same name are a
problem.

- [ ] Tests: heads as tables with good and bad input; order and before/after; every refusal of D2; the tick rules of D3 and
  D6 and unticking in the middle; share; the Review Focus lines.
- [ ] Commit `feat(story): work out what heroes got and spent`.

### Task 3: Saving (after 1 and 2)

**Files:** modify `StoryPlanner.cs` (the five tags give rows; `StoryPlan` gets `Changes`, `Stash`, `Experience`),
`StoryRepository.cs`, `HeroGiftRepository`'s payloads only as needed; tests in `StoryPlannerTests`, `StoryRepositoryTests`.

`StorySource` also carries a `StoryHeroNow` for each hero and the ids of who joined the open session. `SaveAsync` gets the
stamps from the plan and works the changes out again under the locks (order of D9). Every log row carries the story's session
id and time.

- [ ] Tests: one story with all tags changes heroes, stash and log and tells each part once; refused at the end leaves
  nothing; a hero changed after the preview; a hero who entered a fight; a past story while another session is open; a secret
  item leaves no trace for others; the same text twice.
- [ ] Commit `feat(story): save what heroes got and spent`.

### Task 4: Preview (after 3)

**Files:** modify `CompanionUI/Components/StoryPanel.razor`, `CompanionUI/Live/SessionText.cs`, `wwwroot/app.css` only when no
class fits; tests in `StoryPanelTests`.

Ticks live in the panel's state and survive a live reload; typing in the text clears them. The tick names hero and change for
a screen reader.

- [ ] Tests: unticking reaches the save; a changed hero shows the new preview and keeps the ticks.
- [ ] Commit `feat(story): before, after and ticks in the preview`.

### Task 5: Finish (coordinator)

- [ ] README, CLAUDE.md, one final review together with `story-without-tags`, affected tests, live, archive.
