## MODIFIED Requirements

### Requirement: The hero page puts the character sheet first

The hero page SHALL show the hero's name and class line at the top, followed by tabs for Sheet, Level up, Build review,
Simulate (only for the hero's owner) and History. The Sheet tab SHALL be open when the page loads. While the sheet is being edited the tabs SHALL be hidden
and the save and cancel buttons SHALL stay in view.

#### Scenario: Opening a hero

- **WHEN** the owner opens a hero
- **THEN** the character sheet is shown, without the level-up planner above it

#### Scenario: Opening an older version

- **WHEN** the owner picks an older version in History
- **THEN** the Sheet tab opens with that version, a notice and a way back to the current one

#### Scenario: Saving a changed sheet

- **WHEN** the owner saves the sheet after making a level-up plan or build review
- **THEN** the older plan and review are no longer shown
