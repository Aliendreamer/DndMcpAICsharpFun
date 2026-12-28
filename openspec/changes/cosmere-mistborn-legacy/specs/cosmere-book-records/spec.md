# cosmere-book-records

## ADDED Requirements

### Requirement: A map gives no entry wherever its words stand

Words that belong to a map SHALL give no record and no question, also when the map fills the page, when its names stand in signs, and when an
arrow or a compass is drawn on it. They SHALL be counted in the report. The text before and after a map SHALL stay with its own heading.

#### Scenario: A map between two texts

- **WHEN** a section starts below a map that prints names of places
- **THEN** the section's text and tables belong to the section, not to a name on the map

#### Scenario: A heading beside a map

- **WHEN** a real heading stands on a page with a map
- **THEN** it stays a record with its text

### Requirement: A handout belongs to its title

Text that a book prints as a handout SHALL stand in the record of the handout's title. The line that names the handout's chapter SHALL NOT be
a record or a heading.

#### Scenario: Two letters on one page

- **WHEN** a page prints two letters, each with a title and the line "chapter 1"
- **THEN** there are two records with the letters' titles, each with its own letter

### Requirement: Boxes with one name are told apart by their section

Where a chapter prints several boxes with the same name, each SHALL have the section it stands in as its place.

#### Scenario: The same box twice

- **WHEN** two sections of a chapter each have a box "Time Skip Connection"
- **THEN** each box is a record under its section, and the reader asks nothing about their name
