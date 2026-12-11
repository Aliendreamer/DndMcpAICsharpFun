# game-table-page Specification

## Purpose
TBD - created by archiving change game-table-scratchpad. Update Purpose after archive.

## Requirements

### Requirement: The fight is first on the Game table

The Game table SHALL show the fight as its main area, with the round and "Next turn" always in view, and SHALL show
dice, encounter and log one at a time in tabs beside it. At 820 px or narrower, Fight SHALL be the first of four tabs.
Changing tabs SHALL NOT lose typed text, recent rolls or a built encounter.

#### Scenario: Desktop

- **WHEN** the owner opens a Game table with a running fight on a 1280 px screen
- **THEN** the fighters and "Next turn" are visible without scrolling the page, next to the dice

#### Scenario: Phone

- **WHEN** the same page is opened at 390 px
- **THEN** the Fight tab is open and the page has no sideways scroll

### Requirement: Fighter rows are quick to use

Each fighter row SHALL show initiative, name, HP, armor class when known and active conditions, with an amount and
Hit and Heal buttons. Less used actions SHALL sit behind a "⋯" button.

#### Scenario: Hit

- **WHEN** the amount is 5 and Hit is pressed on a fighter with 18 HP
- **THEN** the fighter has 13 HP
