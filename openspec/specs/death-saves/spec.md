# death-saves Specification

## Purpose
Death saves of a hero at 0 hit points in a fight: who rolls, how they are counted and corrected, and what stable means.

## Requirements

### Requirement: A hero at 0 hit points makes death saves

In a fight, a hero at 0 hit points that is not stable SHALL be able to make one death save on each of its turns, rolled by the server for its player or a DM.
10 or higher SHALL be a success, lower a failure, a 1 two failures. A 20 SHALL give 1 hit point.

#### Scenario: A success

- **WHEN** it is the turn of a hero at 0 hit points and its player rolls 14
- **THEN** everyone at the table sees the roll and one success

#### Scenario: A natural 20

- **WHEN** a hero with two failures rolls a 20
- **THEN** it has 1 hit point and no successes or failures

#### Scenario: Pressed twice

- **WHEN** the player and the DM both press "Death save" in the same turn
- **THEN** one save is rolled and the second press is refused

#### Scenario: Another player

- **WHEN** a player presses for a hero that is not theirs
- **THEN** it is refused

#### Scenario: Exhaustion and spells

- **WHEN** a 2024 hero with exhaustion 1 and Bless makes a death save
- **THEN** 2 is taken off, a d4 is added, and the result names both

### Requirement: Damage and healing change death saves

Damage to a hero at 0 hit points SHALL add one failure and end being stable. Any healing SHALL reset both counts. Damage left over after reaching 0 that is at
least the maximum SHALL kill at once. The Owner and Co-DMs SHALL be able to correct the counts.

#### Scenario: Hit at 0

- **WHEN** a stable hero at 0 hit points takes damage
- **THEN** it is no longer stable and has one failure

#### Scenario: Massive damage

- **WHEN** a hero with 6 of 12 hit points takes 18 damage
- **THEN** it has three failures

#### Scenario: Undo

- **WHEN** the DM takes back the hit that gave a failure
- **THEN** the counts are as before the hit

#### Scenario: A critical hit

- **WHEN** a hero at 0 is hit by a critical hit and the DM presses "+1 failure"
- **THEN** it has two failures

### Requirement: Three successes or three failures decide

A hero with three successes SHALL be stable and make no more death saves. A hero with three failures SHALL get no turn, and SHALL be marked
dead when the fight ends unless it is healed before.

#### Scenario: Stable at the end

- **WHEN** a fight ends with a stable hero at 0 hit points
- **THEN** the hero is alive with 0 hit points

#### Scenario: Three failures

- **WHEN** a hero gets its third failure
- **THEN** its turn is skipped, and the end review says that it will be marked dead

#### Scenario: Restart in between

- **WHEN** the app restarts while a hero has one success and two failures
- **THEN** the fight comes back with the same counts
