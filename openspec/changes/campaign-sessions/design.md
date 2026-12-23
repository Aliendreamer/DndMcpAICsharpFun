# Design

## Decisions

1. **`CampaignSessions`**: campaign, title (may be empty), start, end (empty while open), who started it. At most one open session per campaign,
   enforced by a unique index. The number is not stored: it is the session's place in the order of the start times, so a past session added later
   gets its right place.
2. **Links.** History entries, notes and log entries (rolls, fights, encounter entries) get an optional session. An encounter can come back in several
   sessions, so it has a link table. Deleting a session only clears the links; everything else stays.
3. **Who sees what.** The journal reads each source as the user, so each source keeps its own rule:
   - sessions and history: everyone who can open the campaign
   - notes: only their writer, so two people can see different journals of the same session
   - encounters: the Owner and Co-DMs
   - rolls and fights: as in the log, hidden ones only for those who see them there
4. **Who writes.** The Owner and Co-DMs of a live campaign start, end, rename, add and delete sessions. A note is linked by its writer.
5. **Automatic links.** A trigger sets the open session when a history entry, note or log entry is added without one, so no page and no service can
   forget it. A session quiet for 12 hours takes nothing more: a roll made before the next "Run session" stays outside, and does not
   wake the old session up. An encounter is linked when it is added to the fight from the campaign's list. A foreign key over campaign and session keeps a
   row from pointing at another campaign's session.
6. **"Run session"** starts or continues a session only for the Owner and Co-DMs; for everyone else it opens the Game table as today. A session that was
   opened by mistake can be deleted.
7. **A forgotten "End session":** after 12 hours without a log entry, a fight that began or ended, or an encounter added to it, the next "Run session" ends the old session at its last entry and
   starts a new one. Its last entry is the last one before the first quiet of 12 hours:
   what comes after (a fight begun without "Run session", a link made by hand) does not count.
8. **Existing data:** history, notes and log entries from before stay without a session and can be linked by hand.

## Risks

- A long session can hold hundreds of rolls. The journal folds rolls that follow each other into one line ("12 rolls"), which opens on a press.
