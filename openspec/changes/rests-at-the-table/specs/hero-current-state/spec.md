## ADDED Requirements

### Requirement: Exhaustion changes speed and maximum

The hero page SHALL show the speed, and for a 2014 hero the hit point maximum, that the exhaustion leaves. The sheet's own values SHALL NOT change.

#### Scenario: 2014 hero at level 4

- **WHEN** a 2014 hero with 44 hit points and speed 30 reaches exhaustion 4
- **THEN** the page shows a maximum of 22, at most 22 current hit points and speed 15, and says it is exhaustion

#### Scenario: 2024 hero

- **WHEN** a 2024 hero with speed 30 has exhaustion 2
- **THEN** the page shows speed 20 and an unchanged maximum

#### Scenario: During a fight

- **WHEN** a 2014 hero with 44 hit points gets exhaustion 4 while in a running fight
- **THEN** its fighter has a maximum of 22 and at most 22 current hit points

#### Scenario: Long rest at level 4

- **WHEN** a 2014 hero with exhaustion 4 takes a long rest with food and drink
- **THEN** it has exhaustion 3 and all 44 hit points

### Requirement: A hero's exhaustion shows in the fight

A hero's fighter SHALL show the hero's exhaustion level in the fight, and the Owner and Co-DMs SHALL be able to set a level from 0 to 6 there.

#### Scenario: Set in the fight

- **WHEN** the DM picks "Exhaustion" for a hero's fighter and chooses 2
- **THEN** the fight and the hero page both show exhaustion 2
