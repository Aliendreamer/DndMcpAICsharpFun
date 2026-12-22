# Campaign Write Steps Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development to implement this plan
> task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** one place runs the steps of a campaign write (change, refusal, commit, announcement); history and notes use it.

**Architecture:** `CampaignWriter` takes the change and the announcement as functions and returns a `WriteResult<T>` union. A repository creates
its own writer from the context factory and announcer it already has. A guard test stops new hand-written refusal handling.

**Tech Stack:** .NET 11, EF Core + Npgsql (Postgres 18, row-level security), xunit v3, AwesomeAssertions, Testcontainers.

**Spec:** `openspec/changes/campaign-write-steps/` (proposal.md, design.md, specs/campaign-writes/spec.md)

## Global Constraints

- Work on `main`; stage files by name; commit messages end with
  `Co-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>`. Never push, never `git stash`. Never stage `.serena/project.yml`,
  `.claude/loop.md`, `.claude/output-styles`, `.claude/launch.json` or anything under `Config/`.
- Read and edit C# and Markdown with Serena tools (`replace_content` in literal mode, `replace_symbol_body`, `create_text_file`); no
  sed or python on them. Check `git diff` before each commit.
- `dotnet build` and `dotnet test` need the sandbox off; Docker must be running. Warnings are errors.
- Database tests run as `dnd_app` through `TestDb`, so row-level security applies.
- Public methods of `HistoryRepository` and `NoteRepository`, and what they announce, do not change.
- Announce only after the commit, once, and never when nothing was saved.

## Review Focus

- The announcer reads the row on another connection at the moment it is told → the row is there (task 1).
- The first try of a transaction is lost and repeated → one row, one announcement (task 1).
- An admin viewing as a user → `LookOnlyException` reaches the caller, not "refused" (task 1).
- The campaign is deleted while a DM saves an entry → refused, no exception (task 2).
- Building the announcement throws → the save stands and the caller gets `Saved` (task 1).

---

### Task 1: The shared steps and the guard test

**Files:**

- Create: `Features/Campaigns/Writes/CampaignWriter.cs`, `WriteResult.cs`, `LiveSignal.cs`
- Test: `DndMcpAICsharpFun.Tests/Campaign/CampaignWriterTests.cs`,
  `DndMcpAICsharpFun.Tests/Architecture/CampaignWriteGuardTests.cs`

**Interfaces — produces** (namespace `DndMcpAICsharpFun.Features.Campaigns.Writes`):

```csharp
public sealed record Saved<T>(T Value);
public sealed record NothingToChange;
public sealed record Refused(string? Constraint = null);   // the constraint when a foreign key stopped it
public sealed record Conflict(string? Constraint);
public readonly union WriteResult<T>(Saved<T>, NothingToChange, Refused, Conflict);

public readonly record struct Change<T>                    // created only through Change
public static class Change
{
    public static Change<T> Done<T>(T value);
    public static Change<T> Nothing<T>();
    public static Change<T> Rows<T>(int count, T value);   // 0 rows: refused
}

public abstract record LiveSignal
{
    public static LiveSignal Campaign(long campaignId, CampaignPart part, long? itemId = null);
    public static LiveSignal Invites(long userId);
    public static IReadOnlyList<LiveSignal> None(string reason);
}

public sealed class CampaignWriter(IDbContextFactory<AppDbContext> dbf, ILiveAnnouncer? live)
{
    public Task<WriteResult<T>> RunAsync<T>(Func<AppDbContext, Task<Change<T>>> change,
        Func<T, IReadOnlyList<LiveSignal>> announce, CancellationToken ct);
    public Task<WriteResult<T>> RunInTransactionAsync<T>(/* the same */);
}
```

If a generic `union` does not compile, use an abstract record `WriteResult<T>` with four nested sealed cases and say so in the report.

- [ ] **Step 1:** `CampaignWriterTests` against real tables (`CampaignHistoryEntries`, `Notes`, `SavedEncounters` for a unique name), each checking
  the result, the stored rows and `RecordingAnnouncer`:
  - `Insert_ByAPlayer_IsRefused_AndTellsNobody`; `Update_ByAPlayer_IsRefused` and `Delete_ByAPlayer_IsRefused` (0 rows);
    `TrackedUpdate_OfAHiddenRow_IsRefused` (`DbUpdateConcurrencyException`).
  - `DuplicateName_IsAConflict_WithTheConstraint`; `MissingParent_IsRefused_WithTheConstraint`; `Nothing_IsNotARefusal_AndTellsNobody`.
  - `Saved_TellsOnce_AfterTheCommit` for both methods: a test announcer reads the row on a new connection when told.
  - `FailingAnnounce_KeepsTheSave`: result `Saved`, `LookupFailures` has one entry.
  - `LookOnly_PassesThrough`; `OtherDatabaseError_PassesThrough`; `NoneWithReason_TellsNobody`.
  - `Transaction_IsRepeatedAfterALostConnection`: the change throws a transient `NpgsqlException` after its insert on the first try; one row, one signal.
- [ ] **Step 2:** run them; expect compile errors. Implement by design decisions 1-6: the announcement runs through
  `LiveLookup.AfterCommitAsync`; the transaction uses `CreateExecutionStrategy` and clears the change tracker before each try, as
  `EncounterLibraryRepository.UseInCampaignAsync` does. The refusal is recognised both bare and inside `DbUpdateException`.
- [ ] **Step 3:** `CampaignWriteGuardTests`, modelled on `ClockGuardTests`: search `*.cs` under `Features`, comments ignored, for lines with `catch` and
  `InsufficientPrivilege`. The list is a dictionary of relative path to count: Combat 1, Bastion 3, Campaign 3, CampaignLog 1, History 3,
  HeroSpellLoadout 2, Hero 3, HeroAura 1, Note 3, EncounterLibrary 5. `Features/Campaigns/Writes/` is exempt. Tests as in `SaveActionGuardTests`.
- [ ] **Step 4:** run both test classes; all pass. Commit `feat(campaigns): shared steps for campaign writes, and a guard against new copies`.

---

### Task 2: History and notes use them

**Files:** Modify `Features/Campaigns/HistoryRepository.cs`, `Features/Campaigns/NoteRepository.cs`, `CampaignWriteGuardTests.cs`.
Test: `HistoryRepositoryTests.cs`, `NoteRepositoryTests.cs`, `CampaignAnnouncementTests.cs`.

**Interfaces — consumes:** task 1. Each repository holds `private readonly CampaignWriter _write = new(dbf, live);`.

- [ ] **Step 1:** add tests if missing: writing to a campaign that was deleted returns null for history and for notes; a refused update and delete
  announce nothing.
- [ ] **Step 2:** `HistoryRepository`: `AddAsync` returns the id for `Saved`, else null; `UpdateAsync` and `DeleteAsync` use `Change.Rows` and return true only for
  `Saved`. Validation stays before the write. The signal is `LiveSignal.Campaign(campaignId, CampaignPart.History)` without an item id, as today.
- [ ] **Step 3:** `NoteRepository`: the same with `CampaignPart.Notes`.
- [ ] **Step 4:** take both off the guard list; 8 files and 19 places stay. Run the three test classes, the guard, `HistoryTabTests` and `CampaignPageTests`.
  One commit per repository: `refactor(campaigns): <repository> uses the shared write steps`.

---

### Task 3: Finish (coordinator)

- [ ] CLAUDE.md rule, `pnpm lint:md`, full suite, build, app rebuild, two-tab browser check (tasks.md 3.1-3.3), review of all diffs.
