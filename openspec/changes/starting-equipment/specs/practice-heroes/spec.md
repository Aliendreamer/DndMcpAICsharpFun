## MODIFIED Requirements

### Requirement: Level-1 creation

The system SHALL create a level-1 hero from name, edition ("2014" or "2024"), species, background, first class and
ability scores entered by standard array, point buy (27 points, scores 8–15) or manual entry, applying species (2014,
or Tasha's +2/+1 option) or background (2024) increases, and storing base scores separately from totals. The chosen
starting equipment and coins SHALL be saved together with the hero, or nothing is saved.

#### Scenario: Point buy over budget is refused

- **WHEN** the user's point-buy scores cost more than 27 points
- **THEN** the hero is not created and the form says how many points are over

#### Scenario: 2024 background increases

- **WHEN** a 2024 hero picks a background and a +2/+1 split among that background's three abilities
- **THEN** the totals include the increases and the base scores are unchanged

#### Scenario: Equipment that is refused

- **WHEN** the chosen equipment can't be saved
- **THEN** no hero is created and the page says why, with everything typed still there
