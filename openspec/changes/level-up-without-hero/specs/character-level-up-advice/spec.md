# Spec Delta

## ADDED Requirements

### Requirement: Level-up advice without a saved hero

`plan_level_up` SHALL plan from a class name and a current level when no hero snapshot is given, using the same
grounded data as a hero plan. The HP gain SHALL be shown without a Constitution modifier and SHALL say so. Multiclass
dips SHALL NOT be offered without a hero, and the result SHALL say why.

#### Scenario: Level 4 fighter without a hero

- **WHEN** `plan_level_up` is called with `className` "Fighter" and `currentLevel` 4 in a 2014 chat
- **THEN** it returns the level 5 fighter plan (Extra Attack, proficiency bonus +3) with a note that the HP gain
  excludes the Constitution modifier

#### Scenario: Missing class or level

- **WHEN** `plan_level_up` is called with neither a hero nor both `className` and `currentLevel`
- **THEN** it returns a message naming the missing arguments

#### Scenario: Dips without a hero

- **WHEN** `considerDip` is true without a hero
- **THEN** no dip candidates are returned and a note says multiclass options need the hero's ability scores
