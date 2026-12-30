# A campaign can be a Cosmere campaign

## Why

The app knows all the Cosmere books and answers from them, but nobody can play Cosmere in it: every campaign is a D&D campaign. The owner,
2026-12-28: "we want to have running campaign for cosmere, with its heroes, builds etc, then we will merge". This is the first of four
parts (roadmap 68): A1 the campaign, A2 heroes and builds, A3 dice, rests and injuries, A4 fights. `cosmere` goes into `main` after them.

## What Changes

- **Two entries in the menu:** "D&D Campaigns" (today's page with a new name) and "Cosmere Campaigns". A campaign made on one of the
  pages belongs to that game for good. Owner, 2026-12-28: "rename the campaigns to dnd Campaigns, and add Cosmere campaigns and we build
  from there".
- **A Cosmere campaign has a world** (Stormlight or Mistborn today, others later), for Mistborn its era, and its books: those of its world
  are offered first, and the DM may tick books of another world.
- **Everything around the game works as it does today:** members and invites, sessions, history, notes, maps, the log, who is online,
  public campaigns, archiving.
- **What is D&D only is not there:** encounters, Bastions, Encumbrance, the edition, D&D heroes, D&D dice and fights. The database refuses
  them too, not only the page.
- **The chat knows it:** the D&D tools refuse such a campaign with a plain sentence.
- **Invites are on the page of their game**, and each menu entry counts its own.

## Capabilities

### New Capabilities

- `campaign-game`: the game of a campaign, what it brings, and what it keeps out.

## Non-goals

- Cosmere heroes, talents and level-up (A2). Until then the Party tab of a Cosmere campaign says that heroes can't be added yet.
- The plot die, tests, rests and injuries (A3); fights, conversations and endeavors (A4).
- Turning a D&D campaign into a Cosmere one, or back.
- Adventures for the DM of a Cosmere campaign: only admins see them for now, as the owner decided.

## Impact

- **Database:** new columns on `Campaigns`; the edition becomes empty for a Cosmere campaign; the functions that place heroes and the
  tables of D&D things check the game. Every campaign that exists becomes a D&D campaign and loses nothing.
- **App:** the Campaigns page, the campaign page, the Game table, the repository, the D&D tools' check of a campaign, the help page.
- **D&D campaigns:** nothing changes for them.
