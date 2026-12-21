# Design

## Context

See proposal.md for why. Today notes carry `Visibility` (Private / DMs / Everyone) and the `Notes` RLS policies
(migration `CampaignRowSecurity`) read it: an author reads their own, DMs notes go to Owner/Co-DM, Everyone notes to
every role including public watchers (`app_campaign_role` returns `Viewer` for them), and admins read every non-private
note. `NoteRepository` filters the same way in C#, the campaign page shows a "Visible to" select, and saves announce
`CampaignPart.Notes`. Campaign-scoped tables follow one pattern: FORCE RLS, `app_is_system() OR app_is_definer()` for
system work, `app_campaign_role(...)`, `app_campaign_archived(...)`, and an announce after commit.

## Goals / Non-Goals

**Goals:** the History as a new campaign part with database-enforced rights; notes private to their writer at the
database, not only in C#; one migration that changes both without losing a note.

**Non-Goals:** rich text or Markdown in History (plain text, line breaks kept); attachments or images (Maps is the next
change); history search, tags or links to log entries; moving old shared notes into the History.

## Decisions

1. **Table `CampaignHistoryEntries`**: `Id`, `CampaignId` (FK, cascade delete), `Title` (≤120), `SessionDate` (`date`),
   `Body` (`text`, ≤20,000, checked in C# and by a CHECK constraint), `CreatedByUserId` (nullable FK, set null when the
   user is purged, so the story survives the writer), `CreatedAt`, `UpdatedAt`. Index `(CampaignId, SessionDate DESC,
   Id DESC)` for the paged list. *Alternative:* reuse `Notes` with a kind column; rejected because the rights differ
   completely (DM-written, table-read) and a shared table would keep the visibility logic the owner wants gone.
2. **RLS for History**: SELECT `Sys OR app_is_admin() OR app_campaign_role(CampaignId) IS NOT NULL` (members and
   public watchers); INSERT/UPDATE/DELETE `Sys OR (NOT app_campaign_archived(CampaignId) AND
   app_campaign_role(CampaignId) IN ('Owner','CoDm'))`, INSERT also `CreatedByUserId = app_user_id()`.
3. **RLS for Notes becomes writer-only**: SELECT/INSERT/UPDATE/DELETE `Sys OR ("UserId" = app_user_id() AND
   app_campaign_role(CampaignId) IN ('Owner','CoDm','Player'))`, writes also `NOT app_campaign_archived(CampaignId)`.
   Admins no longer read notes (they are private reminders); a Viewer or public watcher matches no row. Then
   `Visibility` is dropped. The policies are replaced in the same migration, before the column drop, since the old
   policies reference it.
4. **Paging**: `HistoryRepository.ListPageAsync(campaignId, before, 20)` with keyset paging on `(SessionDate, Id)`:
   "Show older" appends the next page. *Alternative:* offset paging like the encounter library; keyset is stable while
   another DM adds entries live.
5. **Live**: new `CampaignPart.History`, announced after each commit; the History tab reloads its loaded pages on it and
   never replaces an entry being edited or the add form's text (`EditNotice`, `@key` per entry), per the live rule.
   Notes keep `CampaignPart.Notes`; the reload now only returns the reader's own notes.
6. **UI**: tab order Party, History, Notes, Bastions, Members, Settings & books. `CampaignDetailModel.Tabs` hides Notes
   for a Viewer or a non-member. History shows an "+ Add entry" form (title, date, body) and Edit/Delete per entry only
   when `CampaignAccess` says the user is Owner/Co-DM of a live campaign. Body rendered with `white-space: pre-wrap`
   (no HTML). The tab's list scrolls inside, the page fits one screen.
7. **Purge and delete**: campaign delete cascades the entries; `UserPurgeService` keeps entries and the FK sets
   `CreatedByUserId` null; a purged user's notes go as today.

## Risks / Trade-offs

- [A DM loses sight of notes they could read before (a Co-DM's DMs notes, players' Everyone notes)] → owner decision;
  the change list in the release note says so, and nothing is deleted.
- [Dropping `Visibility` is one-way] → the migration's Down re-adds the column with `Private` for every row and
  restores the old policies, so rolling back never widens who sees a note.
- [Long bodies make the History heavy] → 20 entries per page, 20,000 characters each, list scrolls inside.

## Migration Plan

One EF migration `CampaignHistoryAndPrivateNotes`: create the table and index, enable and force RLS, create its
policies; drop and recreate the `Notes` policies as writer-only; drop `Notes.Visibility`. Applied at startup as usual.
Rollback: Down reverses it (column back as `Private`, old policies back, table dropped).
