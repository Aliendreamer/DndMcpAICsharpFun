# campaign-members Specification

## MODIFIED Requirements

### Requirement: Players bring their own heroes and Bastions

A Player, Co-DM or Owner SHALL be able to move their own Bastion into a campaign of the same edition that uses Bastions, and their own practice hero into a
campaign of the same edition when their place for a hero is free there (see `active-hero`). It SHALL stay owned by them. When they leave, are removed or become a
Viewer, their heroes and Bastions SHALL return to them, leave any running combat, and lose links from other members'
Bastions. When the Owner deletes the campaign, every other member's heroes and Bastions SHALL return to
them the same way.

#### Scenario: A removed player keeps their hero
- **WHEN** the Owner removes a Player whose hero is in the campaign
- **THEN** the hero becomes that player's practice hero again

#### Scenario: Deleting a campaign returns the members' heroes
- **WHEN** the Owner deletes a campaign in which a Player has a hero and a Bastion
- **THEN** the Player's hero becomes their practice hero again and their Bastion becomes unassigned, while the Owner's
  own heroes are deleted with the campaign

#### Scenario: A dead hero goes home
- **WHEN** a Player with one active and one dead hero leaves the campaign
- **THEN** both are practice heroes of that player again
