# practice-heroes Specification

## MODIFIED Requirements

### Requirement: Copy a hero into a campaign

The system SHALL let the owner of a hero copy a saved version of it, under a name of 1 to 100 characters, into a live campaign of the same edition
where they are Owner, Co-DM or Player and their place for a hero is free (see `active-hero`). The copy SHALL be a new hero of the same owner with that version's sheet, full hit points and nothing used up.
The original hero SHALL NOT change.

#### Scenario: Copy the newest version

- **WHEN** the owner of a wounded campaign hero copies it to another campaign and changes only the campaign
- **THEN** a hero of the same name appears in that campaign with full hit points, all slots and no exhaustion, the page opens it, and the original keeps
  its campaign, hit points and history

#### Scenario: Copy an older version

- **WHEN** the owner picks a version saved at level 3 of a level 5 hero
- **THEN** the copy is level 3 and its history has one version, "Copied"

#### Scenario: Only suitable campaigns

- **WHEN** the owner opens the form
- **THEN** only live campaigns of the hero's edition where they may bring a hero are offered, without the one the hero is in; those where
  the owner already has an active hero are shown with that reason and can't be chosen

#### Scenario: Not the owner

- **WHEN** a DM or another member opens the hero page
- **THEN** there is no copy button, and a copy asked for anyway makes no hero

#### Scenario: The campaign changed meanwhile

- **WHEN** the chosen campaign was archived, or the owner became a Viewer there, before they press Copy
- **THEN** nothing is copied and the page says why

### Requirement: Heroes without a campaign

The system SHALL let a signed-in user create a hero that belongs to no campaign (a practice hero), list it in a
"Practice" group on the Heroes page, and move it into a campaign of the same edition in which the user is the Owner, a
Co-DM or a Player and has a free place for a hero (see `active-hero`). The hero SHALL stay owned by the user after the move. A practice hero SHALL be visible only to its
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
- **THEN** only the 2014 campaigns where the user is Owner, Co-DM or Player and has a free place are offered, and after the move the hero
  appears under that campaign and is still owned by the user
