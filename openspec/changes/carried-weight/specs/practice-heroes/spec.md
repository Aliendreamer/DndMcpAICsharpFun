## MODIFIED Requirements

### Requirement: Heroes can be exported and imported as JSON

The heroes page SHALL let a user download any hero they own as a versioned JSON file and import such a file as a new practice hero of their own, rejecting invalid files with a plain message.
The file SHALL carry the hero's current state with its coins, and each piece of equipment with its quantity, "not carried" mark and typed weight. A file without a current state, or with
equipment as plain names, SHALL be accepted.

#### Scenario: Export then import round-trips the sheet

- **WHEN** a user exports a hero and imports the file
- **THEN** a new practice hero with the same name, edition, sheet and current state appears in their list, labelled "Imported"

#### Scenario: A file from before

- **WHEN** a file without a current state is imported
- **THEN** the hero has the file's current hit points and nothing else spent

#### Scenario: A bad file is refused

- **WHEN** the file has edition "2016" or a Strength of 45
- **THEN** no hero is created and the page names the problem

#### Scenario: The file cannot choose the owner

- **WHEN** the file carries a userId, heroId or campaignId
- **THEN** they are ignored and the hero is the importer's practice hero

#### Scenario: A file with plain names

- **WHEN** a file whose equipment is a list of names is imported
- **THEN** the hero has each item with its number, carried, and no coins

### Requirement: Copy a hero into a campaign

The system SHALL let the owner of a hero copy a saved version of it, under a name of 1 to 100 characters, into a live campaign of the same edition
where they are Owner, Co-DM or Player and their place for a hero is free (see `active-hero`). The copy SHALL be a new hero of the same owner with that version's sheet, full hit points, nothing used up and the coins the
original has now.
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
