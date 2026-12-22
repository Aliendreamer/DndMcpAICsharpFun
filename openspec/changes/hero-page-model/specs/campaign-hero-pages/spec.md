## ADDED Requirements

### Requirement: The hero page offers only what the reader may do

The hero page SHALL show editing, level-up, old sheets, the build review, delete, move and the build link only to readers
whose role allows them, by the same rule when the page opens and when a role changes while it is open.

#### Scenario: Edit address without the right

- **WHEN** a Viewer opens a hero's address with `?edit=true`
- **THEN** the sheet is shown read-only and the editor does not open

#### Scenario: Another player's old sheets

- **WHEN** a Player opens another member's hero
- **THEN** no old sheet is offered to open

#### Scenario: Role changed while the page is open

- **WHEN** a Co-DM looking at the Owner's hero is made a Viewer
- **THEN** the edit and level-up controls disappear without a reload

### Requirement: A late answer never replaces a newer one

When the reader has moved on to another hero, spell or version, an answer for the earlier one SHALL be dropped.

#### Scenario: Two spells opened quickly

- **WHEN** the reader opens Fireball and then Shield, and Fireball's text arrives last
- **THEN** the popup shows Shield with Shield's text

#### Scenario: Two heroes opened quickly

- **WHEN** the reader goes from one hero to another before the first has loaded
- **THEN** only the second hero is shown

#### Scenario: The hero changed during a build review

- **WHEN** a new version of the hero is saved while its build review runs
- **THEN** the result is dropped and the page asks to review again

### Requirement: Leaving a campaign keeps unsaved hero edits

When a hero leaves its campaign while its owner has unsaved edits or a level plan open, the page SHALL keep them and
SHALL let the owner save them to the hero, which is then a practice hero.

#### Scenario: Removed from the campaign while editing

- **WHEN** the owner is editing a hero and the campaign's Owner removes them
- **THEN** the typed values stay, and saving leads to the practice hero's page

### Requirement: The hero page works when a side part fails

When the Bastion links, the list of campaigns to move to, the spell lists or the equipment list cannot be read, the hero page SHALL still show the sheet.

#### Scenario: Bastion links not available

- **WHEN** reading the hero's Bastion links fails
- **THEN** the sheet is shown without them and the failure is logged
