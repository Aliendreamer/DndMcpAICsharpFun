# monster-formula-stats Specification

## Purpose
TBD - created by archiving change small-leftovers-dec05. Update Purpose after archive.

## Requirements

### Requirement: Formula hit points and armor class are served as printed

When a monster's printed Hit Points or Armor Class is a formula, its served text SHALL show that formula as printed,
never only its leading number.

#### Scenario: Steel Defender

- **WHEN** `get_entity` serves `tce.monster.steel-defender`
- **THEN** its text shows "HP 2 + your Intelligence modifier + five times your artificer level" (as printed), not
  "HP 2"
