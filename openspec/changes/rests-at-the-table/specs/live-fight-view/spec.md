## ADDED Requirements

### Requirement: Temporary hit points count in a fight

A hero's fighter SHALL bring the hero's temporary hit points into the fight. Damage SHALL take them first, and the end of the fight SHALL save what is left.
The concentration save SHALL be worked out from the whole damage. A fight that was running before this change SHALL go on.

#### Scenario: Hit with temporary hit points

- **WHEN** a hero with 20 hit points and 5 temporary is hit for 24
- **THEN** it has 1 hit point and none temporary, and a concentration save shows DC 12

#### Scenario: Fight from before

- **WHEN** the app restarts with a fight saved before this change
- **THEN** the fight is there with no temporary hit points

### Requirement: Temporary hit points can be gained in a fight

The Owner and Co-DMs SHALL be able to give temporary hit points to any hero's fighter, and a player to their own. The larger of the old and new number SHALL
count. A fighter without a hero SHALL NOT have any. Players SHALL see them where they see the fighter's hit points.

#### Scenario: Smaller number

- **WHEN** a hero with 8 temporary hit points is given 5
- **THEN** it still has 8

#### Scenario: Undo

- **WHEN** the DM hits a hero with 5 temporary and 20 hit points for 7 and presses Undo
- **THEN** it has 5 temporary and 20 hit points again

### Requirement: Players spend from the Game table

A player SHALL be able to spend and give back spell slots, warlock slots and feature uses of their own hero on the Game table, with or without a running
fight. The Owner and Co-DMs SHALL be able to do so for every hero of the campaign.

#### Scenario: Slot during a fight

- **WHEN** a player spends a level 2 slot during their turn
- **THEN** the hero page shows it as used, and the DM sees it without a reload

#### Scenario: A viewer

- **WHEN** a Viewer opens the Game table
- **THEN** there is nothing to spend, and a request sent as them is refused

### Requirement: The DM rests the party from the Game table

While no fight runs, the Owner and Co-DMs SHALL have "Party rest" on the Game table. During a fight it SHALL NOT be offered, and a request SHALL be refused.

#### Scenario: Fight starts

- **WHEN** a fight starts while the DM has "Party rest" open
- **THEN** it is gone from the Game table and nobody has rested
