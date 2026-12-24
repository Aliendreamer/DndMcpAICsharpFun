# game-table-page Specification

## Purpose
TBD - created by archiving change game-table-scratchpad. Update Purpose after archive.

## Requirements

### Requirement: The fight is first on the Game table

The Game table SHALL show its main area in two tabs, Fight and Map, with Fight open first. In the Fight tab the round and "Next turn" (for the DM) SHALL
always be in view. It SHALL show the tools the role has (dice, log) one at a time in tabs beside the main area, and SHALL NOT hold an encounter builder. At
820 px or narrower there SHALL be one row of tabs, Fight first and Map second, for players and viewers too. When no fight is running, players and viewers
SHALL be told so. Changing tabs SHALL NOT lose typed text, picked dice or recent rolls.

#### Scenario: Desktop

- **WHEN** the owner opens a Game table with a running fight on a 1280 px screen
- **THEN** the fighters and "Next turn" are visible without scrolling the page, next to the dice

#### Scenario: Phone

- **WHEN** the same page is opened at 390 px
- **THEN** the Fight tab is open and the page has no sideways scroll

#### Scenario: A player's phone

- **WHEN** a player opens the Game table at 390 px during a fight
- **THEN** the Fight tab is open with the players' view and the page has no sideways scroll

#### Scenario: The DM's tools

- **WHEN** the DM opens the Game table
- **THEN** the tools beside the main area are Dice and Log

### Requirement: Fighter rows are quick to use

For the DM each fighter SHALL be one line with initiative, name, active conditions, a mark when concentrating, and HP. One fighter at a time SHALL be open
below its line with an amount, Hit, Heal, armor class when known, concentration, "+ Condition" and the less used actions behind "More". The open one SHALL be the
one pressed last, else the one whose turn it is; "Next turn" SHALL open the new current fighter. A row being typed in SHALL NOT close because of a change
made elsewhere. Initiative SHALL be editable in the line without opening it.

#### Scenario: Hit

- **WHEN** the amount is 5 and Hit is pressed on a fighter with 18 HP
- **THEN** the fighter has 13 HP

#### Scenario: Hitting a monster on a hero's turn

- **WHEN** it is a hero's turn and the DM presses Goblin 2
- **THEN** Goblin 2 is open with Hit and Heal, the hero is one line and still marked as current

#### Scenario: Thirty goblins

- **WHEN** a fight has 30 goblins and the turn passes to one further down
- **THEN** only the list scrolls, the current goblin is in view and open, and the page itself does not scroll

#### Scenario: Typing while the turn changes

- **WHEN** a DM types an amount for Goblin 2 and a Co-DM presses "Next turn"
- **THEN** Goblin 2 stays open and the typed amount stays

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

### Requirement: The last Hit or Heal can be undone

After a Hit or Heal the page SHALL show the DM who pressed it what changed, with "Undo", until their next Hit or Heal or the end of the fight. Undo SHALL
put back the HP the fighter had, and the concentration the hit ended. When the fighter's HP changed again meanwhile, Undo SHALL change nothing and say so.

#### Scenario: The wrong monster

- **WHEN** the DM hits the Ogre (41 HP) for 7 and presses Undo
- **THEN** the Ogre has 41 HP again, for players too

#### Scenario: A hit to 0 HP

- **WHEN** a hit takes a concentrating fighter to 0 HP and is undone
- **THEN** the fighter has its HP and its concentration back

#### Scenario: Someone else changed it

- **WHEN** a Co-DM hits the same fighter before Undo is pressed
- **THEN** nothing changes and the page says why
