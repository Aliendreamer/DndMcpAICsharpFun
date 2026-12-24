## ADDED Requirements

### Requirement: Exhaustion counts in rolls

A roll for a hero SHALL include the hero's exhaustion by the rules of the campaign's edition, and the result SHALL name it. Damage rolls SHALL NOT change.

#### Scenario: 2024 hero

- **WHEN** a 2024 hero with exhaustion 2 rolls a saving throw
- **THEN** the total is 4 lower and the result says "Exhaustion 2: -4"

#### Scenario: 2014 hero

- **WHEN** a 2014 hero with exhaustion 1 rolls a skill and then an attack
- **THEN** the skill has disadvantage and the attack does not

#### Scenario: Advantage

- **WHEN** a 2014 hero with exhaustion 3 rolls an attack with advantage
- **THEN** one d20 is rolled and the result says why

#### Scenario: Not a d20 roll

- **WHEN** a hero with exhaustion rolls damage, a free roll or a pool without exactly one d20
- **THEN** exhaustion changes nothing and is not named
