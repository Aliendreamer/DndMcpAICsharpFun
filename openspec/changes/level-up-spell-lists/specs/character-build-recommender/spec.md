## ADDED Requirements

### Requirement: Recommended spells are on the class's list

The system SHALL offer only spells the chosen class can learn, ordered by the concept search. When none of the
concept's hits are on the class's list, it SHALL offer the class's spells of that level. The spell levels offered
SHALL be those the class can learn at the target level, or level 1 when no target level is given.

#### Scenario: Paladin at level 5

- **WHEN** a build is asked for a 2014 Paladin of level 5
- **THEN** level-1 and level-2 Paladin spells are offered, and no level-3 spells

#### Scenario: Concept hit from another class

- **WHEN** the concept search for a Bard build returns Chaos Bolt, a Sorcerer spell
- **THEN** Chaos Bolt is not offered
