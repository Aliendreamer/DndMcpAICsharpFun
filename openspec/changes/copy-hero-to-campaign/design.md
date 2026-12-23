# Design

## Context

Moving a practice hero in (`MoveToCampaignAsync`) already has the rules for the target: live, same edition, Owner, Co-DM or Player. A new hero's state
row comes from a trigger on the first version and takes its hit points from that version's sheet.

## Decisions

1. **The source is a saved version, not the current state.** The sheet of the version is copied with its level choices, items and spells. Its hit
   points are set to the maximum before it is stored, so the trigger makes a fresh state.
2. **Only the hero's owner copies**, also out of an archived campaign and as a Viewer: reading their own hero is enough, the target decides the rest.
3. **Same rules for the target as a move**, and only campaigns of the hero's edition are offered. The campaign the hero is in is not offered.
4. **The name is prefilled and may stay the same.** Names are not unique. 1 to 100 characters, as in an import.
5. **The followed build is kept.** History, spell loadouts, Bastion links, auras and rolls stay with the original.
6. The first version of the copy is labelled "Copied".
7. After the copy the page opens the new hero.

## Risks

- The copied sheet may hold items the new campaign's DM doesn't want: the DM sees the hero on the Party tab like any other hero that is brought in.
