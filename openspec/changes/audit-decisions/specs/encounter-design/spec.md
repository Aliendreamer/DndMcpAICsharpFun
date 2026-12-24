## ADDED Requirements

### Requirement: The builder spends a 2024 budget without going over

For 2024 the builder SHALL add monsters as long as the total stays within the target budget, and SHALL NOT go over it. A saved 2024 encounter SHALL be listed with the rating the
builder gives it now.

#### Scenario: Build toward High

- **WHEN** the builder is asked for a High encounter and fitting monsters exist
- **THEN** the total is above the Moderate budget and not above the High budget

#### Scenario: An encounter saved before

- **WHEN** a 2024 encounter saved with the old rating is listed
- **THEN** its rating is the one the builder shows for the same party and monsters

## MODIFIED Requirements

### Requirement: Deterministic encounter math for both editions

The system SHALL provide a pure, table-driven `EncounterMath` that computes encounter difficulty for
both the 2014 and 2024 rulesets, selected by an edition parameter, using a shared CR→XP table. For
2014 it SHALL sum per-character Easy/Medium/Hard/Deadly XP thresholds over the party and apply an
encounter multiplier determined by the number of monsters, then classify `sum(monsterXP) ×
multiplier` against the thresholds. For 2024 it SHALL sum per-character Low/Moderate/High XP budgets
over the party and rate the raw `sum(monsterXP)`, with NO multiplier, by the smallest budget that covers it: a budget is a
maximum. Above the High budget the rating SHALL stay High and SHALL say by how much XP it is over. The
math SHALL be a pure function of its inputs with no I/O.

#### Scenario: CR maps to the standard XP value

- **WHEN** a monster's challenge rating is looked up
- **THEN** it SHALL map to the standard D&D XP value for that CR (e.g. CR 1 → 200 XP, CR 5 → 1,800 XP)

#### Scenario: 2014 applies the count-based multiplier

- **WHEN** difficulty is computed for the 2014 edition with more than one monster
- **THEN** the summed monster XP SHALL be multiplied by the encounter multiplier for that monster count before it is compared to the party thresholds

#### Scenario: 2024 applies no multiplier

- **WHEN** difficulty is computed for the 2024 edition
- **THEN** the raw summed monster XP SHALL be compared to the party budgets with no multiplier applied

#### Scenario: Party-size multiplier shift (2014)

- **WHEN** the 2014 party has fewer than 3 or 6-or-more characters
- **THEN** the effective multiplier SHALL shift one step up (fewer than 3) or one step down (6 or more) from the by-count multiplier along 0.5, 1, 1.5, 2, 2.5, 3, 4, 5, so a large party against a single monster gets 0.5 and a small party against fifteen or more gets 5

#### Scenario: A 2024 budget is a maximum

- **WHEN** four level 3 characters (Low 600, Moderate 900, High 1,600 XP) face 601, 900, 901 or 1,700 XP
- **THEN** the ratings are Moderate, Moderate, High, and High with 100 XP over the budget
