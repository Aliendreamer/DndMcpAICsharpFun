# Campaign Sessions Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development to implement this plan
> task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** a Sessions tab that is the campaign's journal: each session lists its history entries, notes, encounters, fights and rolls in the order they
happened, with links.

**Architecture:** `CampaignSessions` plus a nullable session on history entries, notes and log entries, set by a trigger while a session is open, and a
link table for encounters. The journal reads every source as the user, so row-level security of each source decides.

**Tech Stack:** .NET 11, Blazor Server, EF Core + Npgsql, xunit v3, AwesomeAssertions, bUnit, Testcontainers.

**Spec:** `openspec/changes/campaign-sessions/` (proposal.md, design.md, specs/)

## Global Constraints

- Title at most 120 characters, may be empty (shown as "Session 3"). 20 sessions per page. Quiet time for a forgotten session: 12 hours.
- Campaign writes through `CampaignWriter`, announced once after the commit as the new `CampaignPart.Sessions`; buttons through `UiAction`.
- Owner and Co-DMs of a live campaign write sessions; everyone who can open the campaign reads them. A note is linked by its writer only.
- Nothing about a hidden entry, a private note or an encounter may reach someone who can't read it, a count included.
- Pages fit one screen; only inner lists scroll.

## Review Focus

- The Owner and a Co-DM press "Run session" at the same moment → one open session, both arrive at the table (task 1).
- A table roll is written in system mode by the table actor while a session is open → it is linked too (task 1).
- A player opens the journal of a session with a hidden log entry, another player's note and an encounter → none of them, and no "3 hidden" (task 1).
- A session id of another campaign is sent when linking → refused (task 1).
- A session is deleted while its journal is open in another tab → the journal closes with a sentence, no error (task 2).

---

### Task 1: Data and journal

**Files:**

- Create: `Domain/CampaignSession.cs`, `Domain/CampaignSessionEncounter.cs`, `Features/Campaigns/Sessions/SessionRepository.cs`,
  `Features/Campaigns/Sessions/SessionJournal.cs`, a migration `CampaignSessions`
- Modify: `CampaignHistoryEntry`, `Note`, `CampaignLogEntry` (`long? SessionId`), `AppDbContext`, `CampaignPart`, `CampaignPermissions`,
  `UserPurgeService` (classification), `HistoryRepository` and `NoteRepository` (`SessionId` in reads), service registration
- Test: `Campaign/SessionRepositoryTests`, `Campaign/SessionJournalTests`, `Persistence/RlsPolicyMatrixTests`

**Interfaces (produces):**

```csharp
public sealed class CampaignSession
{ long Id; long CampaignId; string Title; DateTime StartedAt; DateTime? EndedAt; long? CreatedByUserId; DateTime CreatedAt; DateTime UpdatedAt; }

public sealed record SessionView(long Id, int Number, string Title, DateTime StartedAt, DateTime? EndedAt);
public sealed record SessionPage(IReadOnlyList<SessionView> Sessions, bool HasOlder);
public sealed record SessionCursor(DateTime StartedAt, long Id);

public sealed class SessionRepository
{
    Task<SessionPage> ListPageAsync(long campaignId, SessionCursor? before, CancellationToken ct); // newest first
    Task<SessionView?> OpenAsync(long campaignId, CancellationToken ct);
    Task<SessionView?> RunAsync(long userId, long campaignId, CancellationToken ct);  // starts or continues; null = may not
    Task<bool> EndAsync(long campaignId, long sessionId, CancellationToken ct);
    Task<long?> AddPastAsync(long userId, long campaignId, string title, DateTime startedAt, CancellationToken ct); // ended at once; not in the future
    Task<bool> RenameAsync(long campaignId, long sessionId, string title, CancellationToken ct);
    Task<bool> DeleteAsync(long campaignId, long sessionId, CancellationToken ct);
    Task<bool> LinkHistoryAsync(long campaignId, long entryId, long? sessionId, CancellationToken ct);
    Task<bool> LinkNoteAsync(long userId, long campaignId, long noteId, long? sessionId, CancellationToken ct);
    Task<bool> LinkEncounterAsync(long campaignId, long campaignEncounterId, long sessionId, CancellationToken ct); // again = fine
    Task<bool> UnlinkEncounterAsync(long campaignId, long campaignEncounterId, long sessionId, CancellationToken ct);
}

public enum JournalKind { History, Note, Encounter, Fight, Roll, SavedEncounterRating }
public sealed record JournalItem(JournalKind Kind, long Id, DateTime At, string Title, string? Detail);
public sealed class SessionJournal { Task<IReadOnlyList<JournalItem>?> ReadAsync(long userId, long campaignId, long sessionId, CancellationToken ct); }
```

`null` from `ReadAsync` means the session is gone or not readable. `At` is when the row was made (history: `CreatedAt`). Log entries of kind `Combat`
are fights, `Roll` rolls, `Encounter` a saved rating; their texts come from the same functions `CampaignLog.razor` uses, moved out of it if needed.

**Database:** unique filtered index on `CampaignId` where `EndedAt IS NULL`; index (`CampaignId`, `StartedAt`, `Id`) descending; foreign keys
(`CampaignId`, `SessionId`) → `CampaignSessions` with `ON DELETE SET NULL ("SessionId")` in SQL; a `BEFORE INSERT` trigger on the three tables that
fills an empty `SessionId` through a `SECURITY DEFINER` function; policies for sessions as for history entries; for the encounter links as for
`CampaignEncounters` (Owner and Co-DMs only).

**Steps:**

- [x] Tests first: the policy matrix for sessions and encounter links; the Review Focus lines of task 1; the 12-hour rule with a fake clock (old session
  ends at its last entry, or at its start when it is empty); numbering after adding a past session and after a delete; deleting keeps the entries;
  archived campaign; announcements once and none when refused.
- [x] Entities, migration, repository, journal.

### Task 2: Pages

**Files:**

- Create: `CompanionUI/Pages/Campaigns/SessionsTab.razor`, `CompanionUI/Components/SessionJournalView.razor`
- Modify: `CampaignDetail.razor`, `CampaignDetailModel.cs`, `CampaignTable.razor`, `HistoryTab.razor`, `CompanionUI/Live/LiveReloadPlans.cs`,
  `wwwroot/app.css`, `README.md`, `CLAUDE.md`
- Test: `Components/SessionsTabTests`, `CampaignPageTests`, the live plan tests

**Steps:**

- [x] Tab "Sessions" after "Party". List newest first: number, title, date, "open" mark; "Show older". Pressing one opens its journal below it, one at a
  time. Rows: local time, kind, title, detail, link: History, Notes and Maps-style `?tab=` links on the campaign page, the Game table for fights,
  rolls and encounters. Rolls that follow each other fold into "12 rolls".
- [x] Owner and Co-DMs: "+ Add a past session" (title, date), rename, delete with "Its entries stay where they are.".
- [x] "Run session": for the Owner and Co-DMs a button that starts or continues and then opens the table; for others the link as today; in a look-only
  view it only opens the table.
- [x] Game table head: "Session 3 · The broken bridge" for everyone while one is open, "End session" for the Owner and Co-DMs with a confirm.
- [x] An encounter added to the fight from the campaign's list is linked to the open session; a failed link never undoes or blocks the fight.
- [x] History entries (Owner, Co-DMs) and notes (writer): a "Session" select in the edit form, and in the add form where an open session is preselected.
- [x] README and CLAUDE.md.

### Task 3: Finish (coordinator)

- [x] Review of both diffs, full suite in parallel parts, app rebuilt, browser check with temporary data at 1280 and 390 px as DM and viewer.
- [x] `tasks.md` ticked, change archived.
