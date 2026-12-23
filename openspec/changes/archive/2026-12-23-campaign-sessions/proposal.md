# Proposal

## Why

"Run session" only opens the Game table. Nothing says which sessions a campaign had, and what happened in one is spread over the history, the
notes, the encounters and the log. The DM and the players want a journal: what happened when.

## What Changes

- **A Sessions tab** on the campaign page, between Party and History: every session of the campaign, newest first, with number, date and title.
- **A session's journal**: opening a session lists, in the order they happened, its history entries, notes, encounters, fights and rolls, each with a
  link to the original.
- **Running a session**: "Run session" starts a session for the Owner or a Co-DM, or continues the open one. "End session" on the Game table closes it.
- What is written or happens while a session is open belongs to it by itself. The writer can also link an entry to another session later.
- A past session can be added by hand with its date.
- History, Notes and the encounter list stay where they are. The journal only links to them.

Out of scope: planning future sessions, attendance, a summary written by the chat model, changes to the fight area.

## Capabilities

### New Capabilities

- `campaign-sessions`: a campaign's sessions and the journal of each.

## Impact

- New: table `CampaignSessions`, a link table for encounters, a session column on history entries, notes and log entries, all under row-level security;
  the Sessions tab; a `Sessions` part in the live updates.
- Changed: the campaign page, the Game table's header, the history and note forms, the log and roll services.
- Built after `map-library`; the two do not depend on each other.
