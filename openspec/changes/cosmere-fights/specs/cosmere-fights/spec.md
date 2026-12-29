# Cosmere fights

## ADDED Requirements

### Requirement: A fight is rated by the book

The app SHALL add up the threat of a fight's adversaries by the book's table for the tiers of the adversaries and the party, and SHALL name
the book's nearest difficulty. What can't be counted SHALL be named, never guessed.

#### Scenario: An adversary of a higher tier

- **WHEN** a rival is one tier above the party
- **THEN** it counts as the table's row for that step says

#### Scenario: A stat block without a tier

- **WHEN** a picked stat block has no tier or no such role
- **THEN** it adds nothing to the total, and the page names it as not counted

### Requirement: The DMs prepare fights

The Owner and the Co-DMs of a live Cosmere campaign SHALL be able to keep fights with a name and their adversaries, change them and delete
them. Nobody else SHALL see that they exist.

#### Scenario: A player looks for them

- **WHEN** a player or a watcher asks for a campaign's prepared fights, on the page or past it
- **THEN** there is nothing

#### Scenario: A D&D campaign

- **WHEN** such a fight is saved for a D&D campaign
- **THEN** the database refuses it

### Requirement: Adversaries of adventures stay with the admins

An adversary printed in an adventure SHALL be found, and its text shown, only to those who may see the adventure.

#### Scenario: A DM who is no admin searches

- **WHEN** such a DM searches for the name of an adventure's adversary
- **THEN** it is not found

### Requirement: Rounds have fast and slow turns

A round SHALL go through fast heroes, fast enemies, slow heroes and slow enemies. A turn SHALL give the actions the book gives it and a new
reaction. A boss SHALL have a turn in both enemy phases.

#### Scenario: A hero who acted fast

- **WHEN** the slow heroes' phase comes
- **THEN** that hero is shown as having acted

#### Scenario: A surprised fighter

- **WHEN** a fight starts with someone surprised
- **THEN** they have no reaction until their first turn, and are not surprised after it

### Requirement: The server counts an attack

An attack SHALL be rolled by the server, compared with the defense the attack names, and its damage lessened by deflect where the book says
so. A miss SHALL do nothing unless its attacker spends focus for a graze.

#### Scenario: A graze

- **WHEN** an attack misses and its attacker spends 1 focus to graze
- **THEN** the damage is the dice without the modifier, less deflect

#### Scenario: Two people press at once

- **WHEN** the same damage is given twice
- **THEN** the target loses it once

### Requirement: Players never see the enemies' numbers

What a player or a watcher gets of a fight SHALL hold no health, focus, defense or deflect of an adversary, and no hidden one.

#### Scenario: A hidden enemy

- **WHEN** a DM has hidden an enemy
- **THEN** no name, count or line of the log tells the players of it

### Requirement: A fight survives a restart

A running fight SHALL be as it was left after the app starts again.

#### Scenario: A restart in the middle of a round

- **WHEN** the app restarts while a fight runs
- **THEN** the phase, who has acted and every number are the same

### Requirement: Conversations and endeavors are the DMs'

The DMs SHALL be able to count the focus an NPC spends to resist, and the successes and failures toward a goal. Players SHALL not see
either.

#### Scenario: A goal is reached

- **WHEN** the successes reach the number the DM set
- **THEN** the DM's page says so, and nothing is told to the players
