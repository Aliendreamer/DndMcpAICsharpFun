# dmg14-treasure-tables Specification

## Purpose
The treasure tables of the 2014 Dungeon Master's Guide are held as entries under their own names, with every row of the book, so the chat finds the right table.

## Requirements

### Requirement: Each magic item table is held once

Every Magic Item Table (A to I) of the 2014 Dungeon Master's Guide SHALL be held by one live entry that is named for it. No row SHALL be lost when repeated text
is removed.

#### Scenario: Table A by name

- **WHEN** the entry "Magic Item Table A" is read
- **THEN** it holds the introduction and Table A, and no row of Tables B to I

#### Scenario: Nothing is lost

- **WHEN** the repeated text of Tables B to I is removed
- **THEN** every row of those tables is still held by the entry of its own table

### Requirement: The hoard tables have no gap

The rows of each Treasure Hoard entry SHALL cover the rolls 1 to 100. A printed row that leaves a gap SHALL be corrected with the reason noted.

#### Scenario: A roll of 10

- **WHEN** the Treasure Hoard 11-16 entry is read
- **THEN** a row covers 10 to 12
