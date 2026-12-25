# Session From Story Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: superpowers:subagent-driven-development, task by task.

**Goal:** The DM pastes a tagged text on the Sessions tab and gets the session, its entries and rolls in one save.

**Architecture:** `StoryParser` and `StoryPlanner` are pure; `StoryRepository` writes everything in one transaction as the
user; the tab only draws the plan. **Spec:** `design.md` and `specs/` beside this file decide when this plan is unclear.

**Order:** start after `give-between-heroes` is committed (same files: log texts, journal, `SessionText`). Tasks 1 and 2 run
at the same time in separate copies of the repo (they share no file; only Task 2 adds a migration). Then 3, 4, 5.

## Global Constraints

- Serena for every tracked code file; never sed, python or heredoc on code. Read `git diff` of each file before a commit.
- Failing test first. Only the tests of what changed (`--filter-class "*Name*"`); the whole suite runs once, in Task 5.
- Test rules of CLAUDE.md: a rule once at the lowest place, a table as one test in an `AssertionScope`, no tests of wording
  or markup, no second-press tests of `UiAction`.
- Database tests: `[Collection("postgres")]`, `PostgresFixture`, as `dnd_app`.
- Never log or store the story's text, a name or a title. Enums, no magic strings. Warnings are errors.
- New `.cs` files end without a newline. No `git stash`, no `git add -A`. Never read the production settings or `.env`.
- Namespace of new code: `DndMcpAICsharpFun.Features.Campaigns.Stories`. Commits on `main`, no push.

---

### Task 1: The parser (parallel with Task 2)

**Files:** create `Features/Campaigns/Stories/StoryParser.cs`, `DndMcpAICsharpFun.Tests/Campaign/StoryParserTests.cs`.

```csharp
public enum StoryTag { Session, With, History, Note, Roll, Fight, Fighters, Round, End, Hp, Spent, Use, Xp, Treasure, Unknown }
public sealed record StoryBlock(StoryTag Tag, int Line, string Head, string Body); // Line is 1-based; Head is the rest of the tag line
public sealed record Story(IReadOnlyList<StoryBlock> Blocks, string Before);      // Before: text above the first tag
public sealed record SessionHead(DateOnly? Date, string Title);
public sealed record RollHead(string Subject, int? Total);                         // "Mira Perception 17" -> ("Mira Perception", 17)
public static class StoryParser
{
    public static Story Parse(string text);
    public static bool IsLater(StoryTag tag);                  // Fight .. Treasure
    public static SessionHead ReadSession(string head);        // date as yyyy-MM-dd first
    public static IReadOnlyList<string> ReadNames(string head); // by commas, trimmed, no empty ones
    public static RollHead ReadRoll(string head);
    public static string Hash(string text);                    // SHA-256 hex, line ends and outer blank lines normalised
}
```

- [ ] Tests, each a table: blocks and line numbers (`\r\n` and `\n`, tag words in any case, `#1 goblin` and `# Title` stay
  text, `#histroy` is `Unknown`, text before the first tag); the three heads with good and bad input; `Hash` equal and
  different.
- [ ] Implement; the tag words are mapped to the enum in this one place. Commit `feat(story): read a tagged story`.

### Task 2: Storage and badge (parallel with Task 1)

**Files:** migration `SessionFromStory`; modify `Domain/CampaignSession.cs` (`bool FromStory`), create
`Domain/CampaignStoryPaste.cs` (`long CampaignId`, `string Hash`, `DateTime PastedAt`; key campaign + hash, cascade with the
campaign), `Infrastructure/Persistence/AppDbContext.cs`, `Features/Campaigns/CampaignLogPayloads.cs`,
`Sessions/SessionRepository.cs`, `Sessions/SessionJournal.cs`, `CompanionUI/Live/SessionText.cs`,
`CompanionUI/Pages/Campaigns/SessionsTab.razor`, `CompanionUI/Components/SessionJournalView.razor`,
`CampaignLog.razor`, `DiceBox.razor`, `CompanionUI/Live/DiceBoxRules.cs`; tests `Campaign/StoryStorageTests.cs`.

**Produces:**

- `SessionView(long Id, int Number, string Title, DateTime StartedAt, DateTime? EndedAt, bool FromStory)`
- `JournalItem(JournalKind Kind, long Id, DateTime At, string Title, string? Detail, bool FromStory = false)`
- `RollLogPayload(..., bool HeavyLoad = false, bool FromStory = false)`
- `SessionText.FromStory = "From a story"`; `static bool DiceBoxRules.FromStory(CampaignLogEntry entry)`
- SQL `app_session_record(cid bigint, sid bigint, heroes bigint[]) RETURNS boolean`

- [ ] Failing tests: `app_session_record` as a table (Owner and Co-DM yes; Player, Viewer, stranger, admin without a role,
  archived, open session, another campaign's session or hero: false and no row; a dead hero is written);
  `CampaignStoryPastes` read and insert for Owner and Co-DM only (in `RlsPolicyMatrixTests` as the other tables are);
  a typed-in roll read by the journal has `FromStory`.
- [ ] Migration like `20261224201638_SessionAttendance.cs` (definer function, `REVOKE ALL` then `GRANT` to `dnd_app`, forced
  RLS as the other campaign tables). The function: caller signed in, campaign not archived, role Owner or CoDm, session of
  `cid` with `EndedAt` set, every hero of `cid` whose user passes `app_session_plays`; then insert players as `Joined` and
  heroes, `ON CONFLICT DO NOTHING`.
- [ ] Badge: `<span class="badge">` with `SessionText.FromStory` on the session card, on a journal row (and on a folded line
  of rolls when one of them has it), on a log entry and in the dice history.
- [ ] Run `*StoryStorage*`, `*Rls*`, `*SessionJournal*`, `*SessionRepository*`, `*SessionsTab*`, `*DiceBox*`, `*CampaignLog*`.
  Commit `feat(story): mark what came from a story, store who was there for a past session`.

### Task 3: Plan and save (after 1 and 2)

**Files:** create `Stories/StoryPlanner.cs`, `Stories/StoryRepository.cs`, tests `Campaign/StoryPlannerTests.cs`,
`Campaign/StoryRepositoryTests.cs`; modify `Features/Campaigns/NoteRepository.cs` (its `Changed` signals become
`internal static`), `Extensions/DatabaseExtensions.cs` (singleton beside `SessionRepository`).

```csharp
public sealed record StoryHero(long Id, long UserId, string Name, bool OwnerPlays);
public sealed record StoryContext(DateOnly Today, IReadOnlyList<StoryHero> Heroes, DateOnly? OpenSessionDate);
public enum StoryLineState { Ready, Asks, NotSaved }
public sealed record StoryLine(int Line, StoryTag Tag, StoryLineState State, string Text, string? Problem);
public sealed record StoryRoll(long HeroId, string Hero, string Label, int Total);
public sealed record StoryEntry(StoryTag Tag, string Title, string Body, StoryRoll? Roll); // History, Note or Roll
public sealed record StoryPlan(DateOnly? Date, string Title, bool IntoOpenSession, IReadOnlyList<long> HeroIds,
    IReadOnlyList<StoryEntry> Entries, IReadOnlyList<StoryLine> Lines)
{
    public bool CanSave { get; } // a date, and no line that asks
}
public static class StoryPlanner
{
    public const int TextMax = 50_000;
    public static StoryPlan Plan(Story story, StoryContext context, bool newSession);
}

public sealed record StorySource(IReadOnlyList<StoryHero> Heroes, SessionView? Open); // Open: SessionRepository.TakingAsync
public enum StorySave { Saved, SameText, Changed, NotAllowed }
public sealed record StorySaved(StorySave Result, long? SessionId);
// StoryRepository(IDbContextFactory<AppDbContext>, TimeProvider, CampaignAccess, SessionRepository, ILiveAnnouncer? = null)
Task<StorySource?> ReadAsync(long userId, long campaignId, CancellationToken ct);
Task<StorySaved> SaveAsync(long userId, long campaignId, StoryPlan plan, string hash, long? openSessionId, bool again, CancellationToken ct);
```

- [ ] Failing planner tests, one table: longest hero name wins in a roll ("Mira the Red Stealth 12"); an unknown or twice
  used name asks; two or no `#session`; future date; missing total; missing history title; limits of
  `HistoryRepository`, `NoteRepository` and `SessionRepository` (title) `Validate`; `#with` into the open session and later
  tags are `NotSaved`; open session of the same day is chosen unless `newSession`.
- [ ] Failing repository tests: a full story makes session (`FromStory`), history, note, roll and attendance, journal in
  text order, one announcement per part; a last row refused leaves nothing (also no paste row); the same text is
  `SameText`, saved with `again`; a player and an archived campaign are `NotAllowed`; an open session that ended meanwhile
  is `Changed`; a past story while a session is open adds nothing to the open one.
- [ ] Implement: `ReadAsync` null unless `CanWriteSessions`; heroes of every standing by their id, user and name (query
  `Heroes`, no sheets), `OwnerPlays` from `app_session_people`. `SaveAsync` in `CampaignWriter.RunInTransactionAsync`:
  lock 7005 as `RunAsync`; paste row; session (noon UTC of the date, or now for today, `EndedAt` after the last entry) or
  the checked open one; rows with `SessionId` set and `CreatedAt` 1 ms apart; `app_session_record` for a new session
  (false is `Changed`). Announce `Sessions`, `History`, `Log`, `Rolls`, `Attendance`, and the note signals.
- [ ] Run `*Story*`, `*CampaignWriteGuard*`, `*PartyReadGuard*`. Commit `feat(story): save a story in one step`.

### Task 4: The Sessions tab

**Files:** create `CompanionUI/Components/StoryPanel.razor`; modify `SessionsTab.razor` (button "+ From a story" beside
"+ Add a past session"; `Kept` also keeps the text and whether the panel is open), `SessionText.cs`, `wwwroot` CSS only if
needed; tests `DndMcpAICsharpFun.Tests/Components/StoryPanelTests.cs`.

**Produces:** `StoryPanel` with `[Parameter] long CampaignId`, `long UserId`, `SessionsTab.Kept State`,
`EventCallback<long> OnSaved`.

- [ ] Failing tests: only a writer has the button; a line that asks leaves nothing to save; a refused save keeps the text;
  a live reload and a tab switch keep it.
- [ ] Panel: text box, "Read", the lines with their state and problem, where it goes (with "New session instead" when the
  open one is offered), "again" after `SameText`, "Save". Save is a `UiAction`; it plans again from the text and a fresh
  `ReadAsync`, so an edited text is never saved by an old preview. After `Saved` the new session's journal opens. Today
  comes from `BrowserTimes`; the open session's day is its start in the browser's zone. One screen: the panel scrolls
  inside; it works at 390 px.
- [ ] Run `*StoryPanel*`, `*SessionsTab*`, `*SaveActionGuard*`. Commit `feat(story): paste a story on the Sessions tab`.

### Task 5: Finish (coordinator)

- [ ] README and a CLAUDE.md paragraph on stories and the badge; `lint:md` 0 errors.
- [ ] Rebuild the app, one look in the browser: paste the example of `design.md`, open the journal and the log. Delete the
  test data.
- [ ] The whole suite once, tick `tasks.md`, archive, roadmap and memory.
