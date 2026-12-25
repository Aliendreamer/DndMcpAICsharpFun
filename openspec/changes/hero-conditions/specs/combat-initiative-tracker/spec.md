## MODIFIED Requirements

### Requirement: The DM's end-of-fight HP is saved on every hero in the fight

Ending a fight SHALL save the HP the Owner or Co-DM approved onto every hero in it, other players' heroes included. The
save SHALL go through the database function `app_save_fight_hp`, which SHALL refuse callers other than the campaign's
Owner or Co-DM, ended fights, archived campaigns and heroes no longer in the campaign, and SHALL change only the hero's
current hit points and temporary hit points, and SHALL mark a hero saved with 0 hit points dead (see `active-hero`)
unless it is stable (see `death-saves`). A hero whose HP could not be saved SHALL be named on the page.

#### Scenario: The DM ends a fight with another player's hero in it

- **WHEN** the Owner or a Co-DM approves 3 HP for a player's hero and ends the fight
- **THEN** the hero SHALL have 3 current hit points and be otherwise unchanged

#### Scenario: Others cannot set a hero's fight HP

- **WHEN** a Player, a Viewer or a non-member calls the save for a combatant
- **THEN** it SHALL be refused and nothing SHALL change

#### Scenario: A hero ends the fight at 0

- **WHEN** the DM approves 0 HP for a player's hero and ends the fight
- **THEN** the hero SHALL be dead, and its player can add a new hero

#### Scenario: A stable hero ends the fight at 0

- **WHEN** the DM approves 0 HP for a hero with three death save successes
- **THEN** the hero SHALL be alive with 0 current hit points

### Requirement: The DM approves the hit points at the end of a fight

Ending a combat SHALL open a review of each hero's hit points, editable by the DM, and SHALL write nothing until the DM approves. Approval SHALL set the
current hit points of each hero in the fight, SHALL NOT add a `HeroSnapshot`, and SHALL mark the combat `Ended`. The review SHALL say of
each hero at 0 hit points that it will be marked dead, or that it is stable and stays alive, and SHALL follow the number the DM types. Without a hero in the fight, the review
SHALL only ask whether to end it. It SHALL offer the conditions left on each hero to keep or clear (see `hero-conditions`).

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

#### Scenario: The party won with one hero down

- **WHEN** the review shows a hero at 0 hit points and the DM types 1
- **THEN** the note that the hero will be marked dead goes away, and after the approval the hero is alive with 1 hit point
