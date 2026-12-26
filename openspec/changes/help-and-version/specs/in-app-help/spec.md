# in-app-help

## ADDED Requirements

### Requirement: A help page by task

The app SHALL have a Help page in the menu for every signed-in user that explains its features by task and says which role
may do what. The part about administration SHALL be shown to admins only.

#### Scenario: A player looks up the dice

- **WHEN** a player opens Help and picks the part about the Game table
- **THEN** the page goes to that part, which says how to roll and who may allow a reroll

### Requirement: The running version is visible

Every page SHALL show the version of the running app, with the commit it was built from when that is known.

#### Scenario: After an update

- **WHEN** a new version goes live and a page is loaded
- **THEN** the bottom of the page shows the new version
