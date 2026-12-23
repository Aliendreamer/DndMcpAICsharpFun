## ADDED Requirements

### Requirement: Copy a hero into a campaign

The system SHALL let the owner of a hero copy a saved version of it, under a name of 1 to 100 characters, into a live campaign of the same edition
where they are Owner, Co-DM or Player. The copy SHALL be a new hero of the same owner with that version's sheet, full hit points and nothing used up.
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
- **THEN** only live campaigns of the hero's edition where they may bring a hero are offered, without the one the hero is in

#### Scenario: Not the owner

- **WHEN** a DM or another member opens the hero page
- **THEN** there is no copy button, and a copy asked for anyway makes no hero

#### Scenario: The campaign changed meanwhile

- **WHEN** the chosen campaign was archived, or the owner became a Viewer there, before they press Copy
- **THEN** nothing is copied and the page says why
