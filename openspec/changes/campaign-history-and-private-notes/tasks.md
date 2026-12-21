# Tasks

## 1. Database

- [ ] 1.1 `CampaignHistoryEntry` entity + `AppDbContext` mapping (CHECK title 1-120, body ≤ 20,000, FK cascade on
  campaign, set-null on `CreatedByUserId`, index `(CampaignId, SessionDate DESC, Id DESC)`); remove `Note.Visibility`
  and the `NoteVisibility` enum. Verify: `dotnet build` clean.
- [ ] 1.2 Migration `CampaignHistoryAndPrivateNotes`: table, FORCE RLS and History policies (design 2), Notes policies
  replaced writer-only before dropping `Visibility` (design 3), Down restores the column as `Private` and the old
  policies. Verify: RLS tests in 2.3 and 3.2 run on `dnd_app` against the migrated Testcontainer.

## 2. History

- [ ] 2.1 `HistoryRepository` (`Features/Campaigns`): `ListPageAsync` (keyset on SessionDate, Id; 20), `AddAsync`,
  `UpdateAsync`, `DeleteAsync`, validation errors as plain sentences, refusal (42501) as "not allowed", announce
  `CampaignPart.History` after commit. Verify: repository tests (add, edit, delete, page of 20 + older, too-long title).
- [ ] 2.2 `CampaignPart.History` and its live reload wiring (`LiveUpdates` → campaign page). Verify: a test that a
  save announces `History` once, after the commit.
- [ ] 2.3 RLS tests on `dnd_app`: Owner and Co-DM write; Player, Viewer and public watcher read but cannot write;
  non-member of a private campaign reads nothing; archived campaign refuses writes; campaign delete removes entries;
  purging the writer keeps the entry with a null writer. Verify: tests pass.

## 3. Private notes

- [ ] 3.1 `NoteRepository` without visibility (list only the reader's own notes; create/update take title and content);
  `CampaignAccess` / `CampaignDetailModel` hide Notes for a Viewer or public watcher. Verify: repository tests.
- [ ] 3.2 RLS tests on `dnd_app`: a Player's note is invisible to the Owner, a Co-DM and another Player; a Viewer
  insert is refused; an admin reads no notes; existing DMs/Everyone notes survive the migration and are listed only
  to their writers. Verify: tests pass.

## 4. Campaign page

- [ ] 4.1 History tab in `CampaignDetail.razor` (order Party, History, Notes, …): list newest first with "Show older",
  body in `pre-wrap`, "+ Add entry" form (title, date defaulting to today, body), Edit and Delete with confirm, all
  only for Owner/Co-DM of a live campaign; live reload keeps an open edit or unsaved form text; the list scrolls inside,
  the page fits one screen. Verify: bUnit tests (DM adds and edits, player and viewer see no buttons, Show older,
  delete confirm, live reload does not wipe the form).
- [ ] 4.2 Notes tab without the "Visible to" select; hidden for a Viewer. Verify: bUnit tests (no select, viewer has
  no tab, a player sees only their own note).
- [ ] 4.3 Rebuild the app, open a campaign as the owner: add, edit and delete a History entry, write a note; check
  the page fits one screen. Verify: app healthy, screenshots or the owner's look.

## 5. Docs

- [ ] 5.1 CLAUDE.md persistence paragraph: History rows in the RLS list, notes private to their writer; markdownlint
  0 errors. Verify: `pnpm lint:md`.
- [ ] 5.2 Full test suite green. Verify: `dotnet test` summary.

## Workflow follow-up

- Commit, `openspec archive campaign-history-and-private-notes -y`, skill-optimizer pass, then roadmap 18 part 2
  (Maps) brainstorm.
