# Design

## Context

- `CampaignSessions` has at most one open session per campaign. One that was quiet for 12 hours counts as forgotten (`SessionRepository.QuietTime`).
- `CombatService.StartEncounterAsync` and `DraftPartyAsync` take all heroes of the campaign, read as the DM.
- `LiveConnections` already knows each open connection, its user and the campaigns it listens to. It is in memory, for one copy of the app.
- An admin's "View as" connection carries the viewed user's id and is marked with `View`.

## Goals / Non-Goals

**Goals:** the DM sees at a glance who is playing; a fight has the right heroes without any clicks; a lost connection never takes a hero out.

**Non-Goals:** experience and treasure; pictures as avatars; showing who is online outside the campaign.

## Decisions

1. **Joined and online are two things.** Joined is saved with the session and decides who plays. Online is read from `LiveConnections`, never saved, and
   only colours the dot. Closing the browser changes the colour and nothing else.
2. **Two tables.** `CampaignSessionPlayers` (session, user, state, time) and `CampaignSessionHeroes` (session, hero). The state is an enum: `Joined`,
   `NotToday` (the player said so), `Left` (joined a session elsewhere), `TakenOut` (the DM said so). No row means "not answered yet". A hero is in the
   session when it has a row and its owner is `Joined`. Rows stay after the session ends, so roadmap 50 can ask who took part.
3. **Who may write.** Only through `SECURITY DEFINER` functions that check the caller, because joining also changes the user's own row in another campaign:
   a player joins, says "Not today" and picks their own heroes; the Owner and Co-DMs take out or put in anyone who plays. A player the DM took out can't
   join again by themself: only the DM puts them back.
4. **Who may read.** The campaign's members and admins, the same people who see the member list. Someone watching a public campaign sees no avatars.
5. **One campaign at a time.** Joining sets the user's `Joined` rows in open sessions of other campaigns to `Left`, in the same transaction, under a lock
   per user. This also holds for a DM who runs a session elsewhere.
6. **The DM joins by running the session**, also when a Co-DM continues an open one. A DM's own heroes in the campaign join with them, since nobody else
   would put them in; the DM can take them out.
7. **Nobody is asked about a forgotten session.** The question and the fight use the session only while it is open and not quiet for 12 hours. A new
   function answers this for every member with yes or no, without the time of the last entry.
8. **The fight asks the server.** With a session, `StartEncounterAsync` reads the heroes in it as it starts; without one it takes all heroes, as today.
   Who joins a moment later is added by decision 9. The start list shows the names that will join, and says so when there are none; the DM may still start.
9. **A late hero is added by the server.** After the join is saved, the app tells the campaign's `TableActor` to add the heroes who just came in, and
   only those, so a hero the DM removed from the fight does not come back when someone else joins. It is an internal message like `FollowHeroMaxHp`: no page can send it. Adding skips heroes already in the fight. If it fails, the join stands and the DM
   has "+ Party".
10. **Nobody is taken out of a running fight.** Leaving, being taken out or going offline leaves the fighter where it is; the DM removes it by hand.
11. **The grey dot waits.** A page reload closes one connection and opens another, so the app tells the pages that someone went only when they still have
    no connection after 5 seconds. A connection that breaks without closing is noticed within about half a minute.
12. **A "View as" connection is never online** and can't join: it may only look.
13. **Live messages** use a new `CampaignPart.Attendance` for both, with ids only. Each page reads the list again as its own user.
14. **Avatars** are a circle with the first letter of the user name, in a colour made from the user's id, with the name as text for screen readers. The
    dot also has a text ("joined", "offline"), not only a colour. The line is one row; on a phone it scrolls sideways by itself.

## Risks / Trade-offs

- Forgetting to press "Join" keeps a hero out of the first fight. The start list shows who will join, and joining late adds the hero at once.
- After a restart of the app everyone is grey until their page connects again, usually within seconds. Nobody loses their place.
- A player with two campaigns running at the same hour can be in one only. This is what the owner asked for.

## Migration

New tables only. A session open while the update is installed has nobody in it: the DM presses "Run session" again and the players are asked. A fight
already running is not changed.
