## ADDED Requirements

### Requirement: Recommended spells are on the class's list

The system SHALL offer only spells the chosen class can learn, ordered by the concept search. When none of the
concept's hits are on the class's list, it SHALL offer the class's spells of that level.

#### Scenario: Concept hit from another class

- **WHEN** the concept search for a Bard build returns Chaos Bolt, a Sorcerer spell
- **THEN** Chaos Bolt is not offered
