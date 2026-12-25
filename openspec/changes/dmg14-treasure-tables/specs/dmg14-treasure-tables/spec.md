## ADDED Requirements

### Requirement: Each DMG 2014 treasure table is a clean, named entry

`books/canonical/dmg14.json` SHALL hold one Lore entry per DMG 2014 treasure table — Individual Treasure and Treasure Hoard for each challenge band (0-4,
5-10, 11-16, 17+), Magic Item Table A, and the Gemstones and Art Objects lists — each named for its table and holding the whole table in reading order. A
table that already reads cleanly SHALL be left unchanged.

#### Scenario: The hoard table by name

- **WHEN** the chat is asked for the treasure hoard of an 11-16 challenge fight
- **THEN** it finds a single entry named "Treasure Hoard: Challenge 11-16" with every row

#### Scenario: No mislabelled id

- **WHEN** the corpus is read for treasure tables
- **THEN** no treasure table is served under an unrelated id such as `gp-pp` or a `-trimmed` rescue

### Requirement: No treasure row is missing

Every row of each DMG 2014 treasure table SHALL be present, checked against the page images and cross-checked against `5etools/loot.json`. The lost Hoard
11-16 row between 07-09 and 11-12 SHALL be restored, and no row SHALL be dropped by a trim rescue.

#### Scenario: The restored row

- **WHEN** the Treasure Hoard 11-16 entry is read
- **THEN** the row between 07-09 and 11-12 is present and matches the page

#### Scenario: Loss guard

- **WHEN** the change is ingested
- **THEN** the keep-all-content and coverage gates pass: no printed line becomes unheld and the book's coverage does not rise
