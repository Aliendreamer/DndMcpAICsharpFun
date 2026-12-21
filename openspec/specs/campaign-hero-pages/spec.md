# campaign-hero-pages Specification

## Purpose
TBD - created by archiving change campaign-hero-pages. Update Purpose after archive.

## Requirements

### Requirement: The campaign page puts the party first

The campaign page SHALL show the campaign's name, setting, rules year and a "Run session" link at the top, followed by
tabs for Party, Notes, Members and Settings & books, each shown and enabled by the caller's role: Members for the
Owner (edits) and Co-DMs (read), Settings & books for the Owner only, and no write action for a Viewer or in an archived
campaign, which shows the banner "Archived — its DM's account was removed." The Party tab SHALL be open when the page
loads. A warning that no rulebooks are selected SHALL be visible on every tab.

#### Scenario: Opening a campaign

- **WHEN** the owner opens a campaign
- **THEN** its heroes and "Run session" are shown, and the book list is not

#### Scenario: Changing settings

- **WHEN** the owner opens Settings & books and changes the setting, edition or a book
- **THEN** the change is saved as before and the header shows the new setting and rules year

### Requirement: The hero page puts the character sheet first

The hero page SHALL show the hero's name and class line at the top, followed by tabs for Sheet, Level up, Build review
and History. The Sheet tab SHALL be open when the page loads. While the sheet is being edited the tabs SHALL be hidden
and the save and cancel buttons SHALL stay in view.

#### Scenario: Opening a hero

- **WHEN** the owner opens a hero
- **THEN** the character sheet is shown, without the level-up planner above it

#### Scenario: Opening an older version

- **WHEN** the owner picks an older version in History
- **THEN** the Sheet tab opens with that version, a notice and a way back to the current one

#### Scenario: Saving a changed sheet

- **WHEN** the owner saves the sheet after making a level-up plan or build review
- **THEN** the older plan and review are no longer shown

### Requirement: Campaigns and heroes are listed as cards

The Campaigns and Heroes pages SHALL list entries as cards that open with the mouse or the keyboard. A hero card SHALL
show the hero's name, class line, hit points, armor class and campaign, and SHALL say so when the hero has no class yet.

#### Scenario: Hero without a class

- **WHEN** a hero was just created and has no class
- **THEN** the card shows "No class yet" instead of an empty line

#### Scenario: Keyboard

- **WHEN** a player moves to a card with the Tab key and presses Enter
- **THEN** that campaign or hero opens

### Requirement: Campaign and hero pages fit the screen

These pages SHALL fit screens 1280 and 390 pixels wide without sideways scrolling, and the window SHALL NOT scroll.

#### Scenario: Phone

- **WHEN** a campaign or hero is opened at 390 pixels wide
- **THEN** cards stack in one column and nothing runs off the side

### Requirement: Heroes have spell loadouts

The hero page SHALL let the hero's owner keep up to 10 named loadouts of the hero's own spells and make one active, and SHALL mark the active loadout's spells as prepared for everyone who can see the hero.

#### Scenario: Switching the active loadout

- **WHEN** the owner activates "Court day"
- **THEN** its spells are marked prepared, the previous loadout is no longer active, and no snapshot is created

#### Scenario: Only the owner changes loadouts

- **WHEN** the campaign's DM views a player's hero
- **THEN** the DM sees the loadouts and prepared marks but no controls, and a write by the DM is refused by the database

#### Scenario: Spells must be the hero's own

- **WHEN** a loadout is saved with a spell the hero does not know
- **THEN** the save is refused with a message naming the spell

#### Scenario: A spell that left the sheet

- **WHEN** a spell in the active loadout is no longer in the hero's spells
- **THEN** it is shown struck through and not marked prepared
