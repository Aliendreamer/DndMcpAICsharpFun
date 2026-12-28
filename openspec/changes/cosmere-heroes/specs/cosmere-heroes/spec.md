# Cosmere heroes

## ADDED Requirements

### Requirement: Heroes of both games stand on one page

The Heroes page SHALL keep its one address and show D&D heroes and Cosmere heroes apart. A hero SHALL belong to one game for good, and only
to campaigns of that game.

#### Scenario: A hero for the wrong game

- **WHEN** a Cosmere hero is moved to a D&D campaign, on the page or past it
- **THEN** it is refused, and by the database too

### Requirement: A hero is made by the steps of the book

Making a hero SHALL offer only what the campaign's world, era and books allow, SHALL show what is left to choose, and SHALL refuse a hero
with more points, ranks or talents than its level gives.

#### Scenario: Too many skill ranks

- **WHEN** a player spends one skill rank more than the level gives, or raises a skill above the highest rank of the level
- **THEN** the hero is not saved and the page names what is too much

#### Scenario: From a ready-made hero

- **WHEN** a player picks a ready-made hero of the campaign's books
- **THEN** a hero of the player's own is made with its choices, and the original stays as it is

### Requirement: Numbers are worked out from the books

What follows from attributes, skills, talents and level SHALL be worked out and not typed. A number the app can't work out SHALL be named as
unknown and never guessed.

#### Scenario: The books' own heroes

- **WHEN** the app works out the numbers of the ready-made heroes from their choices
- **THEN** they are the printed ones

### Requirement: A closed talent says what is missing

Every talent SHALL be shown as taken, free to take or closed. A closed one SHALL name each condition that is missing. A condition the app
can't judge SHALL be shown in the book's words and need the player's tick that the GM agrees.

#### Scenario: A skill is too low

- **WHEN** a talent needs a rank the hero doesn't have
- **THEN** it is closed, and the skill and the rank it needs are named

### Requirement: A build plan shows the way

A player SHALL be able to mark talents they want later. The app SHALL say at which level each can be had at the earliest and what must come
before, and SHALL say so when the marked ones don't fit together.

#### Scenario: Two talents that exclude each other

- **WHEN** a player marks two talents of which the book allows only one
- **THEN** the plan names both and changes nothing by itself

### Requirement: Level-up follows the level table

A level-up SHALL give what the row of the new level gives, one level at a time, and SHALL save one new version of the sheet with everything
chosen, or nothing.

#### Scenario: Saved in between

- **WHEN** the sheet was changed by someone else while the wizard was open
- **THEN** the level is not saved and the page says why

### Requirement: Cosmere heroes play in their campaign

The rules about one active hero, requests, death, attendance, corrections, gifts and secret items SHALL hold for Cosmere heroes as they do
for D&D ones.

#### Scenario: A second hero

- **WHEN** a player with an active hero wants to play another one in the same campaign
- **THEN** the Owner or a Co-DM is asked, as in a D&D campaign
