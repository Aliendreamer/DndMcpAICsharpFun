## REMOVED Requirements

### Requirement: Dice roller component on the campaign page with ephemeral recent rolls

**Reason**: The `DiceRoller` component does not exist any more; the dice box is used in both places.

**Migration**: See "Dice off the table are the same dice box" below and `table-dice-box`.

### Requirement: Tapping a die rolls it

**Reason**: In the dice box a tap adds a die to the roll, and Roll throws them; there is no typed roll.

**Migration**: See `table-dice-box`.

## ADDED Requirements

### Requirement: Dice off the table are the same dice box

Dice rolled off the table, on the hero page's Simulate tab (`hero-simulate`), SHALL use the same dice box as the Game table (`table-dice-box`): dice are picked, then rolled, and
the result shows its breakdown. Their rolls SHALL be kept only in the open page and never in the database or the campaign's log.

#### Scenario: Rolling shows the result

- **WHEN** a player picks dice on the Simulate tab and presses Roll
- **THEN** the result and its breakdown are shown, and the newest roll is first in the list

#### Scenario: Nothing picked

- **WHEN** no die is picked
- **THEN** Roll can't be pressed

#### Scenario: Rolls are not kept

- **WHEN** the player leaves the page after rolling on the Simulate tab
- **THEN** the rolls are gone, and the campaign's log has none of them
