# Proposal

## Why

The Game table shows too much at once. Every fighter shows all its buttons all the time, so about five fit on a screen, and the Encounter tab repeats the
whole builder in the middle of play. A wrong Hit can't be taken back. The owner looked at two clickable sketches on 2026-12-24 and chose this layout.

## What Changes

- **One line per fighter.** The fighter whose turn it is stays open with its buttons; pressing another one opens that one instead.
- **Undo** for the last Hit or Heal.
- **No Encounter tab on the Game table.** Dice and Log stay. The builder stays on the Scratchpad page.
- **A fight starts from an encounter linked to the campaign.** With no fight running, the Fight area lists the linked encounters that are not defeated,
  each with "Start fight". The party joins by itself.
- **One fight is one encounter.** There is no button to add a second encounter to a running fight. When more monsters come, that is the next encounter,
  and the heroes start it with the hit points they have.
- **An Encounters tab on the campaign page**, for the Owner and Co-DMs. It lists only the encounters added to this campaign, each "Not used" or
  "Defeated".
- **Press a die to add it.** No number boxes, and the Roll button always stays in sight.

Out of scope: the players' fight view, "My hero" on the Game table (`rests-at-the-table`, built after this), treasure and experience, the other pages on a
phone (roadmap 52).

## Capabilities

### New Capabilities

- `campaign-encounters`: the encounters a campaign keeps, their state, and starting a fight from one.

### Modified Capabilities

- `game-table-page`: tools beside the main area, fighter rows, Undo.
- `combat-initiative-tracker`: what the play page hosts.
- `table-dice-box`: how dice are picked.

## Impact

- Database: two columns on `Combats` (the encounter fought, defeated or not).
- Changed: `InitiativeTracker`, `CampaignEncountersPanel`, `CampaignTable`, `CampaignDetail`, `DiceBox` (so the Scratchpad's dice too), `FightService` and
  the fight actors, the end-of-fight review.
- Removed from the Game table: `EncounterPanel` with its "Add to fight" and "Save to log". Ratings already in a log stay there.
- No book data and no chat change, so no GPU run.
