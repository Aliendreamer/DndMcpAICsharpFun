# Cosmere dice, rests and injuries

## ADDED Requirements

### Requirement: Only the server rolls

A Cosmere roll SHALL be made by the server for someone who may play in the campaign, and for a hero only by its owner or the campaign's
Owner and Co-DMs. Its result SHALL be one entry of the campaign's log.

#### Scenario: A watcher rolls

- **WHEN** a Viewer or a stranger asks for a roll, on the page or past it
- **THEN** nothing is rolled and nothing is written

#### Scenario: Someone else's hero

- **WHEN** a player rolls for a hero that is not theirs
- **THEN** it is refused

### Requirement: A test is counted by the book

The total SHALL be the kept d20, the skill's modifier, the typed bonus and the bonus of a kept Complication, less the hero's exhaustion, and
never below 0. The modifier and the exhaustion SHALL be read by the server at the moment of the roll.

#### Scenario: A Complication on the plot die

- **WHEN** the plot die shows a Complication
- **THEN** its number is added to the total, and the entry says there is a Complication to spend

#### Scenario: A natural 20 and an Opportunity on the plot die

- **WHEN** both happen on one test
- **THEN** there are two Opportunities, and each is spent on its own

### Requirement: The right person chooses the face

A die with an advantage or a disadvantage SHALL be rolled twice. With an advantage the roller or a DM SHALL choose which face stays, with a
disadvantage only a DM. While a choice is open the roll SHALL show no total.

#### Scenario: A player chooses on a disadvantage

- **WHEN** a player who is no DM chooses the face of a die with a disadvantage
- **THEN** it is refused

### Requirement: The stakes are raised by a DM for the table

While the Owner or a Co-DM has raised the stakes, every test of the table SHALL have the plot die.

#### Scenario: A player's page is older

- **WHEN** a player's page does not know yet that the stakes are raised
- **THEN** the test has the plot die all the same

### Requirement: An Opportunity or a Complication is spent once

What the book lets one do SHALL be shown in its words. Where it changes focus, the app SHALL change it within the hero's limits together
with marking it as spent. A Complication SHALL be spent only by a DM.

#### Scenario: Two presses

- **WHEN** the same Opportunity is spent twice
- **THEN** the hero's focus changes once

### Requirement: A rest gives what the book says, once

A short rest SHALL roll the hero's recovery die once and give its result to health and focus as the player splits it. A long rest SHALL give
back all health and focus, lower the gathered exhaustion by 1 and end the injuries that last until one.

#### Scenario: A second try for a better number

- **WHEN** a player has rolled and leaves the page without finishing
- **THEN** the same number is there when they come back

#### Scenario: Helping others

- **WHEN** a hero helps at a rest
- **THEN** the others add its modifier to their roll, and it recovers nothing itself

### Requirement: An injury counts until it heals

An injury roll SHALL add the deflect value of worn armor and take off the book's penalty for each injury the hero has. Whether an injury has
healed SHALL follow from the campaign's day.

#### Scenario: The day is set back

- **WHEN** an injury has healed and the DM corrects the day to before that
- **THEN** the hero has the injury again

#### Scenario: The worst result

- **WHEN** the injury roll gives death
- **THEN** the app says so and a DM marks the hero dead; the app does not do it by itself

### Requirement: Nothing is guessed

A condition, a talent or a rule the app can't count SHALL be shown in the book's words, and the texts SHALL come from the records or the
rules list, never from code.

#### Scenario: A condition the app can't judge

- **WHEN** a hero has a condition that matters only in some tests
- **THEN** the roll is made without it and its words stand beside the dice
