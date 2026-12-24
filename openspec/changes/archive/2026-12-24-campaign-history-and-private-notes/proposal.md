# Proposal

## Why

A campaign has no place for the story so far: DMs write recaps into notes with "Everyone" visibility, mixed with
reminders and prep. The owner wants the campaign page redesigned (roadmap 18); part 1 gives the DM a History the whole
table reads, and makes Notes what players and DMs actually use them for: private sticky-note reminders.

## What Changes

- New **History** tab on the campaign page, between Party and Notes: entries with a title, a session date and plain
  text, newest session first, 20 at a time with "Show older". The Owner and Co-DMs add, edit and delete entries
  (delete asks to confirm); everyone who can open the campaign reads them, players, viewers and signed-in readers of a
  public campaign included. Nothing is written in an archived campaign.
- New `CampaignHistoryEntries` table under FORCE RLS; each save announces a live update so open pages show it.
- **BREAKING** Notes become private to their writer: the "Visible to" choice (Private / DMs / Everyone) is removed,
  the Owner, Co-DMs and Players write notes, Viewers (and public-campaign readers) no longer see the Notes tab.
  Existing DMs and Everyone notes become private to their writers; nothing is deleted. The `Visibility` column is
  dropped and the notes RLS becomes writer-only.

Out of scope: Maps (next change), moving old shared notes into History (the DM copies them by hand if wanted).

## Capabilities

### New Capabilities

- `campaign-history`: the DM-written chronicle of a campaign, its entries, who writes and who reads them.

### Modified Capabilities

- `campaign-notes`: notes have no visibility; only the writer lists, edits and deletes them; Viewers write none.
- `campaign-members`: the role matrix and public-campaign reading cover History and drop shared notes; the
  "Notes have a visibility" requirement is removed.
- `live-campaign-updates`: History saves are announced like other campaign parts.

## Impact

- Database: migration adding `CampaignHistoryEntries` (+ RLS policies, FORCE RLS) and dropping `Notes.Visibility`
  with writer-only note policies.
- Code: `Features/Campaigns` (new history repository, `NoteRepository`, `CampaignAccess`/permissions,
  `CampaignPart.History`), `CompanionUI/Pages/Campaigns/CampaignDetail.razor` + `CampaignDetailModel` (new tab, notes
  form without visibility), live reload of the History tab, admin purge (`UserPurgeService`) and campaign delete.
- Tests: repository and RLS tests (Testcontainers, `dnd_app`), bUnit tests of the History tab and Notes tab.
- No HTTP endpoint or MCP tool changes.
