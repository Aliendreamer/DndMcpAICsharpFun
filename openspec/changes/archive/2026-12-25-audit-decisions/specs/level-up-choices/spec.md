## ADDED Requirements

### Requirement: Level 19 of 2024 takes an Epic Boon or another feat

At level 19 a 2024 hero SHALL choose one Epic Boon or any other feat, the ability score increase included. A boon's increase SHALL stop at 30, any other at 20.

#### Scenario: Another feat at 19

- **WHEN** a 2024 Fighter picks Alert at level 19
- **THEN** Alert is on the sheet and no Epic Boon is asked for

#### Scenario: The cap

- **WHEN** a hero with Strength 20 picks an ability score increase in Strength at level 19
- **THEN** Strength stays 20

### Requirement: The app rolls the hit die of a level

For a level above the first the player SHALL choose the fixed hit points or a roll of the hit die made by the app. A face SHALL NOT be typed. A level SHALL be rolled once: choosing the fixed
value and the roll again SHALL give the same face, also after the level was saved. A level with the roll chosen but not made SHALL NOT be saved.

#### Scenario: No second roll

- **WHEN** a Barbarian rolls 2 on the d12, takes the fixed value, and chooses the roll again
- **THEN** the roll is still 2

#### Scenario: Not rolled yet

- **WHEN** the player chooses "Rolled" and presses Next without rolling
- **THEN** nothing is saved and the page asks for the roll
