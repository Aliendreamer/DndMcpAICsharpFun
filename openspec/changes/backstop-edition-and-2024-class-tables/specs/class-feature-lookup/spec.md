## ADDED Requirements

### Requirement: 2024 class tables reach the model as named level lines

A 2024 Class entry's printed level table (rows "1 +2 …" through "20 +6 …", titled "<Class> Features") SHALL be
replaced in the text the model reads by named lines built from the 5etools class data, as 2014 tables already are
("Level 11: proficiency bonus +4; features: …; Sneak Attack 6d6").

#### Scenario: The 2024 Rogue

- **WHEN** the model reads `phb24.class.rogue`
- **THEN** its text holds "Level 11:" with the Sneak Attack dice for level 11 and no longer holds the bare row
  "11 +4 Reliable Talent"
