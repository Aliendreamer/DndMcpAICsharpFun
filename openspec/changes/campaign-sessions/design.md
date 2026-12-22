# Design

## Decisions

1. **`CampaignSessions`**: campaign, number (1, 2, 3 …), title, start, end (empty while open), who started it. At most one open session per campaign,
   enforced by a unique index. The number is given under a lock and never used again.
2. **Links.** History entries, notes and log entries (rolls, fights, encounter entries) get an optional session. An encounter can come back in several
   sessions, so it has a link table. Deleting a session only clears the links; everything else stays.
3. **Who sees what.** The journal reads each source as the user, so each source keeps its own rule:
   - sessions and history: everyone who can open the campaign
   - notes: only their writer, so two people can see different journals of the same session
   - encounters: the Owner and Co-DMs
   - rolls and fights: as in the log, hidden ones only for those who see them there
4. **Who writes.** The Owner and Co-DMs of a live campaign start, end, rename, add and delete sessions. A note is linked by its writer.
5. **Automatic links.** The database sets the open session when a row is added, so no page and no service can forget it. An encounter is linked when
   it is added to the fight.
6. **"Run session"** starts or continues a session only for the Owner and Co-DMs; for everyone else it opens the Game table as today. A session that was
   opened by mistake can be deleted.
7. **A forgotten "End session":** after 12 hours without a change on the Game table, the next "Run session" ends the old session at its last entry and
   starts a new one.
8. **Existing data:** history, notes and log entries from before stay without a session and can be linked by hand.

## Risks

- A long session can hold hundreds of rolls. The journal shows rolls folded in one line per hour and loads them when it is opened.
