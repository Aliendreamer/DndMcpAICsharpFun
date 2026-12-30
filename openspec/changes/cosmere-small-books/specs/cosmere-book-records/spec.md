# cosmere-book-records

## ADDED Requirements

### Requirement: Only a magazine's game pages become records

The reader SHALL make records only of the pages of a magazine that are listed as game pages. The report SHALL count what stands on the
other pages. The Library SHALL still show and search every page.

#### Scenario: An interview

- **WHEN** a magazine is read
- **THEN** its interviews give no record, and their words are found by the Library's search

#### Scenario: A new weapon

- **WHEN** a game page prints a weapon with its values
- **THEN** the weapon is a record with those values, like one of a handbook

### Requirement: Small books are read as well as the main ones

Every word on a page that gives records SHALL stand in one record or be named in the report. The records of the four main books SHALL
stay the same when the reader learns a small book, except for named corrections.

#### Scenario: A stat block in a small book

- **WHEN** a small book prints a stat block
- **THEN** its record has every printed line in its field, as for the world guides
