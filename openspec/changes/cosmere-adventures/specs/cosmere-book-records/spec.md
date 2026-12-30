# cosmere-book-records

## ADDED Requirements

### Requirement: Adventures are read as well as the main books

Every word on an adventure's pages SHALL stand in one record or be named in the report. Words printed on a map SHALL give no record of
their own and SHALL be counted in the report. The records of the books read before SHALL stay the same, except for named corrections.

#### Scenario: A map

- **WHEN** a page shows a map with names of places and a scale
- **THEN** none of them is a record, and the report counts them

#### Scenario: An opponent

- **WHEN** an adventure prints an opponent with its values
- **THEN** its record has every printed line in its field, as for the world guides

#### Scenario: A long adventure

- **WHEN** the longest adventure is read
- **THEN** it takes about as long as a main book of the same size
