# Design

## Context

- `CampaignEncounters` are copies of a user's `SavedEncounters`, seen by the Owner and Co-DMs. Row-level security lets nobody edit a copy.
- Today a copy is added on the Game table or with "Use in campaign…" on the Scratchpad. Nothing remembers which fight came from which encounter.
- Starting a fight from the page is up to three calls (start, monsters, party), so it can stop half way.
- Sketch the owner approved: private page "Game table sketch", second version.

## Goals / Non-Goals

**Goals:** a fight of 30 goblins is easy to run; a wrong press is easy to take back; the Game table holds only what is used in play.

**Non-Goals:** grouping equal monsters into one line; more than one step of Undo; Undo on the players' view.

## Decisions

1. **The state lives on the fight, not on the encounter.** `Combats` gets `CampaignEncounterId` (null for a fight without one) and `Defeated`. An
   encounter is "Defeated" when an ended fight of it says so, else "Not used". The copies stay unedited and need no new write policy. The foreign key is
   (campaign, encounter), like the session links, and removing an encounter only clears the link.
2. **The DM says whether it was defeated.** The end-of-fight review gets a tick box "Encounter defeated", ticked when every monster is at 0 HP or gone.
   Not ticked (the party fled), the encounter stays "Not used" and can be started again.
3. **A defeated encounter leaves the Fight area** and stays on the campaign page, where "Set to not used" brings it back.
4. **Starting is one step.** `FightService.StartEncounterAsync` sends the encounter's id with "Roll HP" and "Hidden". The server reads the monsters from the
   row as the user, and writes the fight, the monsters and the party in one transaction: all of it or nothing. If another fight is running, it says so and
   adds nothing (today the monsters join that fight).
5. **A fight without an encounter stays possible** ("Start an empty fight", with a name), for the unplanned one. "+ Party" and "+ Someone else" stay in a
   running fight, for a late player or a helper.
6. **Which row is open** is a pure rule: the pressed one, else the current one. "Next turn" goes back to the current one. A row someone is typing in stays
   open when the turn changes elsewhere.
7. **Initiative stays in the line**, editable without opening the row, because the DM types it for every hero at the start. The line also has name,
   conditions, a mark for concentration, the HP bar and HP. The open part has amount, Hit, Heal, AC, concentration, "+ Condition" and "More".
8. **Undo is its own command**, `UndoHp(fighter, HP expected now, HP before, concentration before)`. The fight refuses it when the fighter's HP is no longer the
   expected number, and the page says so, so Undo never wipes out a later hit by someone else. It also gives back a concentration the hit ended. The
   page offers it only to the DM who pressed Hit or Heal, for their last one, until the next one or the end of the fight.
9. **Taking a die back:** picked dice are listed above Roll ("2d6 ✕"); pressing one takes one die off. "Clear" takes all.
10. **The dice box is shared with the Scratchpad**, so both get the new picker.

## Risks / Trade-offs

- A roll of many dice (8d6) needs eight presses. Rolls this large are rare; the owner chose no number boxes.
- 30 monsters in one transaction must finish within the fight's 5 second limit; measured in a test and in the browser.
- A fight already running when the update is installed has no encounter and ends as before.
- The builder's "Save to log" goes away with the tab. The log of a fight that ended is unchanged.
