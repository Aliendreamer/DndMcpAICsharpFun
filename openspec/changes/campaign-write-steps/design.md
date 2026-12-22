# Design

## Context

See proposal.md for why. What the 25 places have in common, and where they differ:

- A refusal by row-level security arrives in three forms: `DbUpdateException` around SQLSTATE 42501 (`SaveChangesAsync`), a bare
  `PostgresException` 42501 (`ExecuteUpdateAsync`, `ExecuteDeleteAsync`, the `SECURITY DEFINER` functions), or no error at
  all and 0 rows, because the policy hid the row (`DbUpdateConcurrencyException` for tracked entities).
- Newer repositories also read a foreign key violation (23503) as "not allowed" and a unique violation (23505) as "name taken".
- `HeroSpellLoadoutRepository.Guard` and `EncounterLibraryRepository.GuardAsync` are private versions of these steps with
  the announcement; `CampaignRepository.GuardedAsync` is one without it.
- `LiveLookup.AfterCommitAsync` already makes sure that a failed lookup for an announcement never fails the save.

## Goals / Non-Goals

**Goals:** one tested implementation; announcing before the commit, or forgetting to announce, is not possible by
accident; two repositories prove it; Maps can use it.

**Non-Goals:** a generic repository base class; hiding queries; moving permission checks (row-level security stays the source of truth);
the fight and dice actors, which have their own rules.

## Decisions

1. **`CampaignWriter`**, a small class in `Features/Campaigns/Writes/` made from the context factory and `ILiveAnnouncer?`.
   A repository creates its own from what it already receives, so no constructor or test set-up changes. *Alternative:* an abstract base
   class with overridden steps (the textbook form); rejected, because one repository has several different writes.
2. **Two methods:**

   ```csharp
   Task<WriteResult<T>> RunAsync<T>(
       Func<AppDbContext, Task<Change<T>>> change, Func<T, IReadOnlyList<LiveSignal>> announce, CancellationToken ct);
   Task<WriteResult<T>> RunInTransactionAsync<T>( /* same parameters */ );
   ```

   The first is for one statement or one `SaveChangesAsync`. The second opens the transaction, uses the execution
   strategy (clearing the change tracker before each try) and commits, so `change` cannot announce too early.
3. **`Change<T>`** is what the change reports: `Done(value)`, `Nothing` (the repository compared and found no
   difference), or `Rows(count, value)`, where 0 rows means refused: the row was hidden, gone or not theirs.
4. **`WriteResult<T>`** is a C# `union`, as `EditionResolution` already is: `Saved(value)`, `NothingToChange`, `Refused`,
   `Conflict(constraint)`. A `switch` over it that forgets a case does not compile, since warnings are errors here.
5. **What maps to what:** 42501, 23503, 0 rows and `DbUpdateConcurrencyException` → `Refused`; 23505 → `Conflict` with
   the constraint's name; everything else is not caught. `LookOnlyException` passes through, so pages show the look-only line.
6. **`announce` is required and runs only after `Saved`.** `LiveSignal` is `Campaign(campaignId, part, itemId)` or
   `Invites(userId)`. A write that tells nobody returns `LiveSignals.None("reason")`. Building the list runs under
   `LiveLookup.AfterCommitAsync`: a failure there is logged and the save stands.
7. **`HistoryRepository` and `NoteRepository` keep their public methods** (`long?` and `bool`), mapping the result
   inside. A new repository, such as the one for Maps, may return `WriteResult` to its page.
8. **Both keep what they announce today** (`CampaignPart.History`, `CampaignPart.Notes`). If the owner decides that a private note
   should tell only its writer, that becomes a change of one line.
9. **Guard test** beside `ClockGuardTests`: only the shared steps and the 8 listed repositories may name SQLSTATE 42501.
   It compares the count per file, so a new file, a higher count or a stale entry fails.

## Risks / Trade-offs

- [Reading 23503 as refused hides a real bug in a new query] → `Refused` carries the constraint's name, so a test or a
  caller can tell it from a refusal by row-level security.
- [`change` runs twice after a lost connection] → `RunInTransactionAsync` says so in its summary, and a test runs a change twice.
- [Two styles side by side until the list is empty] → accepted; the guard test names the old ones.

## Migration Plan

No data. One commit per repository; a revert restores the old code.

## Open Questions

None.
