# Campaign History and Private Notes Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development to implement this plan
> task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** a DM-written History tab everyone in the campaign reads, and notes private to their writer.

**Architecture:** one EF migration adds `CampaignHistoryEntries` (FORCE RLS) and turns the `Notes` policies
writer-only before dropping `Notes.Visibility`; a new `HistoryRepository` announces `CampaignPart.History`; the
campaign page gains a History tab and loses the "Visible to" select.

**Tech Stack:** .NET 11, EF Core + Npgsql (Postgres 18, RLS), Blazor Server, xUnit + FluentAssertions, bUnit,
Testcontainers.

**Spec:** `openspec/changes/campaign-history-and-private-notes/` (proposal.md, design.md, specs/*/spec.md)

## Global Constraints

- Work on `main`; stage files by name; commit messages end with
  `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`. Never stage `.claude/loop.md`, `.claude/output-styles`,
  `.claude/launch.json` or `Config/appsettings.Production.json`.
- Edit C#/Razor with Serena tools (`replace_content` literal mode, `replace_symbol_body`, `insert_after_symbol`,
  `create_text_file`); no sed/python on code files.
- `dotnet build`/`dotnet test` need the sandbox off; Docker must be running (Testcontainers). Warnings are errors.
- Title 1–120 characters; body ≤ 20,000 characters; page size 20; History tab sits between Party and Notes.
- Writes to History: Owner or Co-DM of a non-archived campaign only. Reads: anyone `app_campaign_role(...) IS NOT NULL`
  (members and public watchers) or admin.
- Notes: read/write only by the writer while they are Owner, Co-DM or Player; writes also need a live campaign.
  Admins read no notes. Viewers and public watchers see no Notes tab.
- Announce after commit (`ILiveAnnouncer.CampaignChanged`), never before; a refusal (SqlState 42501) returns
  false/null, never throws to the page.
- No magic strings: user-facing texts as `const string` on the page model / rules class.
- A live reload never replaces text being typed (add form or an entry/note being edited).

## Review Focus

- A Player or Viewer posting a History write straight to the repository → refused by RLS (false/null), no announce.
- Two DMs: one edits an entry while the other's save arrives live → the editor's text stays.
- An archived campaign → History shown read-only, no add/edit/delete buttons, repository refuses.
- A purged DM → their History entries stay with a null writer; their notes are deleted.
- A body with blank lines and `<script>` → shown as plain text with its line breaks (`white-space: pre-wrap`, no
  `MarkupString`).

---

### Task 1: Database and private notes backend

**Files:**

- Create: `Domain/CampaignHistoryEntry.cs`, migration `Migrations/<stamp>_CampaignHistoryAndPrivateNotes.cs` (via
  `dotnet ef migrations add CampaignHistoryAndPrivateNotes`), then hand-add the SQL.
- Delete: `Domain/NoteVisibility.cs`; remove `Note.Visibility`.
- Modify: `Infrastructure/Persistence/AppDbContext.cs` (DbSet `CampaignHistoryEntries`, mapping; drop the Visibility
  mapping), `Features/Campaigns/NoteRepository.cs`, `Features/Campaigns/Access/CampaignPermissions.cs`
  (`CanReadNote(CampaignViewer v, RowOwner author)` = author is Self and role Owner/CoDm/Player; `CanWriteNote` unchanged
  rule), `Features/Auth/Admin/UserPurgeService.cs` (a purged user's notes: delete all), every caller and test that
  used `NoteVisibility` (list in the brief's grep), `CompanionUI/Pages/Campaigns/CampaignDetailModel.cs` +
  `CampaignDetail.razor` only as far as needed to compile (drop the select and visibility fields; the real UI work is
  Task 3).

**Interfaces — Produces:**

- `public sealed class CampaignHistoryEntry { long Id; long CampaignId; string Title; DateOnly SessionDate; string Body;
  long? CreatedByUserId; DateTime CreatedAt; DateTime UpdatedAt; }` in namespace `DndMcpAICsharpFun.Domain`.
- `AppDbContext.CampaignHistoryEntries`.
- `NoteRepository.GetByCampaignAsync(long campaignId, long userId)` (own notes only),
  `CreateAsync(long userId, long campaignId, string title, string content)`,
  `UpdateAsync(long id, long campaignId, long userId, string title, string content)`.

- [ ] **Step 1:** Entity + mapping: table `CampaignHistoryEntries`, `Title` max 120, `Body` text, FK `CampaignId` →
  Campaigns cascade, FK `CreatedByUserId` → Users set null, index `(CampaignId, SessionDate DESC, Id DESC)`, CHECK
  constraints `char_length("Title") BETWEEN 1 AND 120` and `char_length("Body") <= 20000`.
- [ ] **Step 2:** Generate the migration, then add SQL after the table is created, in this order:
  1. `ENABLE` + `FORCE ROW LEVEL SECURITY` on `CampaignHistoryEntries`; policies (same `Sys` constant as
     `AddEncounterLibrary`): select `Sys OR app_is_admin() OR app_campaign_role("CampaignId") IS NOT NULL`; insert
     `Sys OR (NOT app_campaign_archived("CampaignId") AND app_campaign_role("CampaignId") IN ('Owner','CoDm') AND
     "CreatedByUserId" = app_user_id())`; update (USING and WITH CHECK) and delete `Sys OR (NOT
     app_campaign_archived("CampaignId") AND app_campaign_role("CampaignId") IN ('Owner','CoDm'))`. Grant
     SELECT/INSERT/UPDATE/DELETE and the sequence to the app role the same way `AddEncounterLibrary` does.
  2. Drop the existing `Notes` policies (names as created by `CampaignRowSecurity`'s `Policies` helper) and create
     writer-only ones: every command `Sys OR ("UserId" = app_user_id() AND app_campaign_role("CampaignId") IN
     ('Owner','CoDm','Player'))`, insert/update/delete also `AND NOT app_campaign_archived("CampaignId")`.
  3. Drop column `Notes.Visibility`.
  Down: re-add `Visibility` as text NOT NULL DEFAULT 'Private', restore the original `Notes` policies exactly as
  `CampaignRowSecurity` wrote them, drop the history table.
- [ ] **Step 3:** `NoteRepository` without visibility (list filter `n.UserId == userId`), drop `DefaultVisibilityFor`;
  `CampaignPermissions.CanReadNote` as above; purge deletes all the purged user's notes.
- [ ] **Step 4:** Update tests: `NoteRepositoryTests` (a Player's note invisible to Owner, Co-DM, other Player, admin;
  Viewer insert refused; archived refused), `RlsPolicyMatrixTests` note oracle (no visibility dimension),
  `CampaignPermissionsTests`, `UserPurgeServiceTests` (all notes of the purged user gone, other users' kept),
  `CampaignAnnouncementTests`, `ClockStampTests`, `CampaignRepositoryTests`. Old migration tests that seed or read
  `Visibility` through the EF model (`CampaignMembersMigrationTests`, `RlsHardeningTests`,
  `RlsNonSuperuserOwnerTests`): use raw SQL for the historical columns or drop the assertion that only checked
  the removed column; keep what they test about their own migration. Add
  `CampaignHistoryAndPrivateNotesMigrationTests`: seed notes with Dms/Everyone visibility at the previous migration,
  migrate, each still exists and a query as another member returns none of them; Down then Up round-trips.
- [ ] **Step 5:** `dotnet build` clean; run `dotnet test --filter "FullyQualifiedName~Note|FullyQualifiedName~Rls|
  FullyQualifiedName~Purge|FullyQualifiedName~CampaignPermissions|FullyQualifiedName~Migration|
  FullyQualifiedName~CampaignAnnouncement|FullyQualifiedName~ClockStamp|FullyQualifiedName~CampaignRepository"` →
  all pass. Commit `feat(campaigns): notes private to their writer; history table`.

### Task 2: History repository and live part

**Files:**

- Create: `Features/Campaigns/HistoryRepository.cs`, `DndMcpAICsharpFun.Tests/Campaign/HistoryRepositoryTests.cs`.
- Modify: `Features/Live/CampaignPart.cs` (append `History`), DI registration next to `NoteRepository`,
  `DndMcpAICsharpFun.Tests/Live/CampaignAnnouncementTests.cs`, `CampaignPermissions.cs`
  (`CanWriteHistory(CampaignViewer v, bool archived)` = Owner/CoDm and not archived; `CanReadHistory` = any role or
  admin).

**Interfaces — Consumes:** `CampaignHistoryEntry`, `AppDbContext.CampaignHistoryEntries` (Task 1).

**Interfaces — Produces:**

- `public sealed record HistoryPage(IReadOnlyList<CampaignHistoryEntry> Entries, bool HasOlder);`
- `public sealed record HistoryCursor(DateOnly SessionDate, long Id);`
- `HistoryRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time, ILiveAnnouncer? live = null)` with
  `const int PageSize = 20`, `const int TitleMax = 120`, `const int BodyMax = 20000`,
  `Task<HistoryPage> ListPageAsync(long campaignId, HistoryCursor? before)` (newest SessionDate first, then Id desc;
  fetch 21 to set HasOlder),
  `Task<long?> AddAsync(long userId, long campaignId, string title, DateOnly sessionDate, string body)`,
  `Task<bool> UpdateAsync(long id, long campaignId, string title, DateOnly sessionDate, string body)`,
  `Task<bool> DeleteAsync(long id, long campaignId)`,
  `static string? Validate(string title, string body)` returning a sentence ("Give the entry a title.", "Keep the
  title to 120 characters.", "Keep the text to 20,000 characters.") or null.
  Add/Update throw nothing on invalid input: they return null/false when `Validate` fails (the page shows the sentence
  first). Refusal 42501 → null/false. Each successful write announces `CampaignPart.History` once, after commit.

- [ ] **Step 1:** Failing tests in `HistoryRepositoryTests` (run as `dnd_app` like `NoteRepositoryTests`): Owner adds
  and lists; Co-DM edits; delete removes; 25 entries → first page 20 with HasOlder, second page 5 without; same-date
  order newest Id first; Player/Viewer add, update, delete refused; public watcher reads a public campaign's entries;
  non-member of a private campaign reads none; archived campaign refuses writes but reads; campaign delete removes
  entries; `Validate` sentences for empty title, 121-character title, 20,001-character body.
- [ ] **Step 2:** Implement; register in DI. `CampaignAnnouncementTests`: add/update/delete announce `History` once;
  a refused write announces nothing.
- [ ] **Step 3:** Run `dotnet test --filter "FullyQualifiedName~History|FullyQualifiedName~CampaignAnnouncement|
  FullyQualifiedName~CampaignPermissions"` → pass. Commit `feat(campaigns): history repository`.

### Task 3: Campaign page — History tab and private Notes tab

**Files:**

- Modify: `CompanionUI/Pages/Campaigns/CampaignDetailModel.cs` (`HistoryTab = "History"`, tab order Party, History,
  Notes, Bastions, Members, Settings & books; Notes only when `CanWriteNotes` or the user is a member with role
  Owner/CoDm/Player — never Viewer, public watcher or admin-only reader; `CanWriteHistory`; texts as consts:
  `AddHistoryText = "+ Add entry"`, `ShowOlderText = "Show older"`, `HistoryEmptyText = "No history yet."`,
  `DeleteHistoryConfirmText = "Delete this entry for good?"`, `NotesHintText = "Only you see your notes."`),
  `CompanionUI/Pages/Campaigns/CampaignDetail.razor`, `wwwroot/app.css`.
- Create: `CompanionUI/Pages/Campaigns/HistoryTab.razor` (its own component: list + add form + edit/delete), so
  `CampaignDetail.razor` only hosts it. Test: `DndMcpAICsharpFun.Tests/Components/HistoryTabTests.cs`; update
  `CampaignPageTests.cs`, `CampaignDetailPageTests.cs`.

**Interfaces — Consumes:** `HistoryRepository` API (Task 2), `NoteRepository` API (Task 1).

- [ ] **Step 1:** Failing bUnit tests: DM sees "+ Add entry", adds an entry (title, date defaulting to today via
  `TimeProvider`, body) and it shows first; body with two lines renders inside an element with class
  `history-body` as text (no HTML injection); Player and Viewer see entries and no add/edit/delete buttons; archived
  campaign shows no buttons; "Show older" appends the next page; delete asks to confirm (reuse the page's existing
  confirm pattern); a live `History` change while the add form has text keeps the text and the list refreshes; a live
  change while an entry is being edited keeps the edit. Notes tab: no "Visible to" select, hint text shown, Viewer
  has no Notes tab, tab order Party, History, Notes.
- [ ] **Step 2:** Implement. `HistoryTab` gets `CampaignId`, `CanWrite`, and a `Reload` trigger from the page's
  `OnLiveAsync` for `CampaignPart.History`; list uses `@key` per entry; body `white-space: pre-wrap`; the tab's list
  scrolls inside its panel (page fits one screen).
- [ ] **Step 3:** Run `dotnet test --filter "FullyQualifiedName~Campaign|FullyQualifiedName~History"` → pass. Commit
  `feat(campaigns): history tab; notes without visibility`.

### Task 4 (coordinator): docs, full suite, live check

- [ ] Update CLAUDE.md (RLS list gains history entries; notes private to their writer; public campaigns show History);
  `pnpm lint:md` 0 errors.
- [ ] Full `dotnet test` green; rebuild the app; as the owner add/edit/delete a History entry and write a note.
- [ ] Tick tasks.md; commit.
