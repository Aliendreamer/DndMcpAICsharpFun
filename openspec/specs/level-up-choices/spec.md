# level-up-choices Specification

## Purpose
What a new level asks the player to pick, which answers are refused, and what each pick does to the hero, with the same
guarantees for every kind of choice.

## Requirements

### Requirement: Every kind of choice is asked, checked and applied

For every kind of choice a level can ask for, an answer made of offered options SHALL be accepted and SHALL change the hero's sheet. The
same checks SHALL be tested for every kind, and a kind without them SHALL fail the tests.

#### Scenario: Battle Master maneuvers

- **WHEN** a Fighter reaches level 3 and picks Battle Master, and the book data gives three maneuvers at that level
- **THEN** the level asks for three maneuvers and the three picked are on the sheet

#### Scenario: A new kind without its checks

- **WHEN** a kind of choice is added that offers options it then refuses, or accepts a pick it does not apply
- **THEN** the shared test fails and names the kind

### Requirement: What the hero already has cannot be picked again

An option the hero already has SHALL be shown as taken and refused as a new pick, for every kind of choice, unless the
books say it can be taken more than once. The same option twice in one answer SHALL be refused.

#### Scenario: Fighting style taken twice

- **WHEN** a hero with the Defense fighting style is asked for another fighting style and answers Defense
- **THEN** the answer is refused and says it is already on the hero

#### Scenario: A repeatable feat

- **WHEN** a hero takes a feat the books mark as repeatable for the second time
- **THEN** it is accepted

#### Scenario: The same spell twice

- **WHEN** an answer names one spell twice
- **THEN** it is refused

### Requirement: The number of picks is checked

A choice from a list SHALL be refused unless the answer has exactly the number of picks the level gives.

#### Scenario: One maneuver too few

- **WHEN** a level gives three maneuvers and the answer names two
- **THEN** it is refused and says how many are needed

### Requirement: A pick that cannot be counted is reported

When a subclass feature gives picks but the book data has no number for them, the level-up SHALL say so by name. It
SHALL NOT ask with a guessed number, and SHALL still let the level be taken.

#### Scenario: No maneuver count on file

- **WHEN** a Fighter takes Battle Master at level 3 and the data has no maneuver count
- **THEN** the level-up says the number of maneuvers for Battle Master is not on file, and the level can be saved

#### Scenario: A feature that only sounds like it

- **WHEN** a Swashbuckler gains Elegant Maneuver or a Cavalier gains Warding Maneuver
- **THEN** the level asks for no maneuvers

### Requirement: Choices of one level build on each other

Choices SHALL be asked and applied in a fixed order in which a later one can depend on an earlier one of the same level.

#### Scenario: Expertise in a skill picked now

- **WHEN** a new Rogue picks Stealth as a class skill and as Expertise in the same level
- **THEN** both are on the sheet

#### Scenario: Expertise without the skill

- **WHEN** the Rogue picks Expertise in a skill they did not pick and do not have
- **THEN** that pick is refused with the reason

#### Scenario: Spells of a subclass picked now

- **WHEN** a Fighter picks Eldritch Knight at level 3
- **THEN** the same level asks for that subclass's cantrips and spells

### Requirement: Saved heroes stay as they are

Changing how choices are organised SHALL NOT change a saved hero: replaying a stored level history SHALL give the same
sheet as before. A stored answer that is not due at its level SHALL be reported and not applied.

#### Scenario: Replaying an existing hero

- **WHEN** a hero saved before this change is opened and recomputed
- **THEN** every value on the sheet is the same

#### Scenario: A stored answer nobody asks for

- **WHEN** a stored level holds an answer to a choice its class does not give at that level
- **THEN** it is listed as not applied, with the reason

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
