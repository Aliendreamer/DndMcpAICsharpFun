# game-table-page Specification

## Purpose
TBD - created by archiving change game-table-scratchpad. Update Purpose after archive.

## Requirements

### Requirement: The fight is first on the Game table

The Game table SHALL show its main area in two tabs, Fight and Map, with Fight open first. In the Fight tab the round and "Next turn" (for the DM) SHALL
always be in view. It SHALL show the tools the role has (dice, encounter, log) one at a time in tabs beside the main area. At 820 px or narrower there SHALL
be one row of tabs, Fight first and Map second, for players and viewers too. When no fight is running, players and viewers SHALL be told so.
Changing tabs SHALL NOT lose typed text, recent rolls or a built encounter.

#### Scenario: Desktop

- **WHEN** the owner opens a Game table with a running fight on a 1280 px screen
- **THEN** the fighters and "Next turn" are visible without scrolling the page, next to the dice

#### Scenario: Phone

- **WHEN** the same page is opened at 390 px
- **THEN** the Fight tab is open and the page has no sideways scroll

#### Scenario: A player's phone

- **WHEN** a player opens the Game table at 390 px during a fight
- **THEN** the Fight tab is open with the players' view and the page has no sideways scroll

### Requirement: Fighter rows are quick to use

Each fighter row SHALL show initiative, name, HP, armor class when known and active conditions, with an amount and
Hit and Heal buttons. Less used actions SHALL sit behind a "⋯" button.

#### Scenario: Hit

- **WHEN** the amount is 5 and Hit is pressed on a fighter with 18 HP
- **THEN** the fighter has 13 HP

### Requirement: The Map tab shows the map on the table

The Map tab SHALL show everyone who can open the Game table the map that is on the table, fitted to the area, with a choice to see it in full size. When
there is none it SHALL say so. The Owner and Co-DMs SHALL be able to change the map there. A new map SHALL mark the Map tab and SHALL NOT switch the
tab anyone has open.

#### Scenario: The DM changes the map

- **WHEN** the DM ticks "On table" on another map while a player has the Map tab open
- **THEN** the player sees the new map within two seconds without a reload

#### Scenario: A player is typing in the fight

- **WHEN** the DM puts a map on the table while a player types an initiative in the Fight tab
- **THEN** the typed number stays, the Fight tab stays open and the Map tab is marked
