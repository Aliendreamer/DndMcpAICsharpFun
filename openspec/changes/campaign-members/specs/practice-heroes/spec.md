## MODIFIED Requirements

### Requirement: Heroes without a campaign

The system SHALL let a signed-in user create a hero that belongs to no campaign (a practice hero), list it in a
"Practice" group on the Heroes page, and move it into a campaign of the same edition in which the user is the Owner, a
Co-DM or a Player. The hero SHALL stay owned by the user after the move. A practice hero SHALL be visible only to its
owner. A hero in an archived campaign SHALL NOT be moved out or deleted.

#### Scenario: Create and list a practice hero

- **WHEN** a user creates a hero without choosing a campaign
- **THEN** the hero is saved with no campaign and appears under "Practice" on the Heroes page, visible only to its owner

#### Scenario: Delete a hero

- **WHEN** the user deletes a practice or campaign hero they own and confirms
- **THEN** the hero and its snapshots are removed, its campaign is unchanged, and another user's hero can never be
  deleted

#### Scenario: Move to a campaign

- **WHEN** the user moves a 2014 practice hero to a campaign
- **THEN** only the 2014 campaigns where the user is Owner, Co-DM or Player are offered, and after the move the hero
  appears under that campaign and is still owned by the user
