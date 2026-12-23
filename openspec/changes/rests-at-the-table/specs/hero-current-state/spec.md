## ADDED Requirements

### Requirement: Exhaustion changes speed and maximum

The hero page SHALL show the speed, and for a 2014 hero the hit point maximum, that the exhaustion leaves. The sheet's own values SHALL NOT change.

#### Scenario: 2014 hero at level 4

- **WHEN** a 2014 hero with 44 hit points and speed 30 reaches exhaustion 4
- **THEN** the page shows a maximum of 22, at most 22 current hit points and speed 15, and says it is exhaustion

#### Scenario: 2024 hero

- **WHEN** a 2024 hero with speed 30 has exhaustion 2
- **THEN** the page shows speed 20 and an unchanged maximum
