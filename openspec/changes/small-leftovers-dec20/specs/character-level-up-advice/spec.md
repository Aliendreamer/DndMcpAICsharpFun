# Spec Delta

## ADDED Requirements

### Requirement: Mystic Arcanum asks for its spell

When a Warlock reaches class level 11, 13, 15 or 17 (2014 and 2024), the level-up SHALL offer one choice of a warlock
spell of level 6, 7, 8 or 9 respectively, from the warlock spell list of that edition, excluding spells the hero already
knows. The pick SHALL be stored with the hero's known spells. The chat/MCP level-up plan SHALL list the same choice.

#### Scenario: Warlock 10 to 11

- **WHEN** a Warlock levels from 10 to 11
- **THEN** the level-up asks for one 6th-level warlock spell for Mystic Arcanum, and the picked spell is saved with the
  hero's known spells

#### Scenario: Plan without a hero

- **WHEN** the level-up plan is asked for a Warlock at level 14 going to 15
- **THEN** the plan lists a Mystic Arcanum choice with 8th-level warlock spells as options
