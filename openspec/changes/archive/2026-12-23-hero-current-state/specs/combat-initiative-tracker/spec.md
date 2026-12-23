## REMOVED Requirements

### Requirement: DM-approval-gated HP write-back on combat end

**Reason**: the approved hit points go to the hero's current state, not to a new version of the hero.

**Migration**: replaced by "The DM approves the hit points at the end of a fight"; versions already saved stay.

## ADDED Requirements

### Requirement: The DM approves the hit points at the end of a fight

Ending a combat SHALL open a review of each hero's hit points, editable by the DM, and SHALL write nothing until the DM approves. Approval SHALL set the
current hit points of each hero in the fight, SHALL NOT add a `HeroSnapshot`, and SHALL mark the combat `Ended`. Without a hero in the fight, the review
SHALL only ask whether to end it.

#### Scenario: Ending a fight without heroes

- **WHEN** the DM presses "End fight" and no combatant has a `HeroId`
- **THEN** the page SHALL ask "End this fight?" with "End fight" and "Cancel", and show no HP review

#### Scenario: Approving saves the hit points

- **WHEN** the DM approves the end-combat review
- **THEN** each hero in the fight SHALL have the approved hit points, no hero SHALL have a new version, and the combat SHALL be `Ended`

#### Scenario: Cancelling writes nothing and keeps the combat active

- **WHEN** the DM cancels the end-combat review
- **THEN** no hero SHALL be changed and the combat SHALL remain `Active`

#### Scenario: A player combatant without a linked hero does not write back

- **WHEN** the end-combat review is approved and a player combatant has no `HeroId`
- **THEN** nothing SHALL be saved for that combatant

## MODIFIED Requirements

### Requirement: The DM's end-of-fight HP is saved on every hero in the fight

Ending a fight SHALL save the HP the Owner or Co-DM approved onto every hero in it, other players' heroes included. The
save SHALL go through the database function `app_save_fight_hp`, which SHALL refuse callers other than the campaign's
Owner or Co-DM, ended fights, archived campaigns and heroes no longer in the campaign, and SHALL change only the hero's
current hit points. A hero whose HP could not be saved SHALL be named on the page.

#### Scenario: The DM ends a fight with another player's hero in it

- **WHEN** the Owner or a Co-DM approves 3 HP for a player's hero and ends the fight
- **THEN** the hero SHALL have 3 current hit points and be otherwise unchanged

#### Scenario: Others cannot set a hero's fight HP

- **WHEN** a Player, a Viewer or a non-member calls the save for a combatant
- **THEN** it SHALL be refused and nothing SHALL change
