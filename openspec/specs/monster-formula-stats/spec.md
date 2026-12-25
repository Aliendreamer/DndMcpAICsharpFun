# monster-formula-stats Specification

## Purpose
Hit points and Armor Class printed as a formula are served as printed.

## Requirements

### Requirement: Formula hit points and armor class are served as printed

When a monster's printed Hit Points or Armor Class is a formula, its served text SHALL show that formula as printed,
never only its leading number.

#### Scenario: Steel Defender

- **WHEN** `get_entity` serves `tce.monster.steel-defender`
- **THEN** its text shows "HP 2 + your Intelligence modifier + five times your artificer level" (as printed), not
  "HP 2"
