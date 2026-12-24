# Spec Delta

## MODIFIED Requirements

### Requirement: The picker composes a roll and says what it is for

The Owner, Co-DMs and Players SHALL have a picker with one button per die size d4, d6, d8, d10, d12, d20 and d100. Each press SHALL add one die of that
size, at most 100 dice in one roll, and the button SHALL show how many are picked. The picked dice SHALL be listed next to Roll, where a press takes one off,
and "Clear" SHALL take all off. The picker SHALL offer advantage or disadvantage when the roll has exactly one d20, a "For" choice and a Roll button that
names the picked dice and stays in view while the rest of the pane scrolls. Sizes MAY be mixed in one roll. Viewers SHALL NOT have a picker and SHALL NOT
be able to roll. A roll with no dice SHALL NOT be possible.

#### Scenario: Mixed dice

- **WHEN** a player presses d20 once, d6 twice and d8 once and presses Roll
- **THEN** one roll is made with those four dice and is shown as such in the box and the history

#### Scenario: One too many

- **WHEN** three d6 are picked and the d6 next to Roll is pressed
- **THEN** two d6 are picked

#### Scenario: Roll stays in view

- **WHEN** the history is long, at 1280 px and at 390 px
- **THEN** the Roll button is visible in the open Dice pane without scrolling it

#### Scenario: A viewer

- **WHEN** a viewer opens the Game table
- **THEN** they see the box and the history and no picker, and a roll they try to send is refused
