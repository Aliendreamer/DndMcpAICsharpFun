# Spec Delta

## ADDED Requirements

### Requirement: A dead hero's rest keeps no helper busy

A helper SHALL be busy while the hero it helps is alive, and a hero that dies SHALL lose its open short rest.

#### Scenario: The resting hero dies

- **WHEN** a hero with an open short rest is marked dead
- **THEN** its helper can roll a short rest

### Requirement: A helper does not also rest

The app MUST NOT let one hero both help an open short rest and roll its own, also when both are pressed at once.

#### Scenario: Two presses at once

- **WHEN** one player rolls a rest with a helper while the helper's player rolls a rest
- **THEN** one of the two is refused

### Requirement: An injury is rolled once per press that was meant

A roll of an injury or of its effect MUST be refused when the hero changed since the page showed it.

#### Scenario: Player and DM both press

- **WHEN** both pages show a hero without the new injury and both press "Roll an injury"
- **THEN** the hero gets one injury, and the second press says the hero changed

#### Scenario: An effect is already chosen

- **WHEN** a second page chooses an effect for an injury that has one
- **THEN** the first effect stays

### Requirement: Leaving a campaign leaves its calendar behind

A hero who leaves a campaign SHALL lose its open short rest and its healed injuries, and its other injuries SHALL no longer heal by days.

#### Scenario: A move to a younger campaign

- **WHEN** a hero with a 5-day injury from day 40 moves to a campaign on day 1
- **THEN** the injury stays until someone removes it, not 44 days

### Requirement: A value that saves on its own is never dropped

A tick or typed number that saves on its own SHALL be saved or SHALL show that it was not.

#### Scenario: Both needed numbers of a scene

- **WHEN** a DM changes the needed successes and at once the needed failures
- **THEN** both are saved
