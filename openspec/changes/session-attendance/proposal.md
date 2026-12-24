# Proposal

## Why

The app does not know who is playing tonight. Nobody sees who is at the table, and a fight takes every hero of the campaign, also those whose player
could not come. The owner asked for this as the next step before the Game table is finished (2026-12-24, roadmap 53).

## What Changes

- **Joining a session.** While a session is open, each player is asked "Join" or "Not today" when they open the campaign, and picks which of their heroes
  play. The button stays for those who said "Not today".
- **Who is at the table.** The Game table shows an avatar for each player and the DMs, with the hero's name. The green dot means "joined today"; it turns
  grey while the person has no page of the campaign open.
- **One campaign at a time.** Joining a session in one campaign leaves the session in another.
- **Not in this session.** The DM marks a player or one hero as not in the session, or puts them in, also a player without a device.
- **Fights take the heroes in the session.** Starting an encounter adds them by themselves. Who joins during a fight is added at once.
- **Party rest** starts with the heroes in the session ticked.

Out of scope: experience and treasure (roadmap 50 will ask the same question), uploaded pictures as avatars, a list of who played in the session's journal,
chat between players.

## Capabilities

### New Capabilities

- `session-attendance`: who joined a session, with which heroes, who is online, and what follows from it.

### Modified Capabilities

- `campaign-encounters`: which heroes a new fight takes.
- `combat-initiative-tracker`: "+ Party" adds the heroes in the session; a late hero joins by itself.
- `hero-rests`: which heroes are ticked in the party rest.

## Impact

- Database: two new tables with row-level security, functions that check the caller, a trigger for heroes and members who go.
- Changed: `SessionRepository`, `CombatService` and the fight actors, `LiveHub` and `LiveConnections`, `CampaignTable`, `CampaignDetail`,
  `EncounterStartList`, `PartyRestCard`.
- No HTTP endpoint, no book data and no chat change, so no GPU run.
