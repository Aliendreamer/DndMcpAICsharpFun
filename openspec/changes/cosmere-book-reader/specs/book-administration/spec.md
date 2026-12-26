# book-administration

## ADDED Requirements

### Requirement: A book belongs to a game

Every book SHALL have one game, D&D or Cosmere. An admin SHALL choose it when adding a book, and the list SHALL show it and
filter by it. Books added before this change SHALL be D&D. The D&D edition and the 5etools key SHALL be asked for D&D books only.

#### Scenario: Adding a Cosmere book

- **WHEN** an admin adds a book and chooses Cosmere
- **THEN** the form asks for no edition and no 5etools key, and the list shows the book as Cosmere

#### Scenario: Books from before

- **WHEN** the change goes live
- **THEN** every book there is shows as D&D and works as before

### Requirement: Actions fit the book's game

For a Cosmere book the app SHALL offer only actions that work for it: reading the book, drawing its pages and deleting it. The
server SHALL refuse the others too.

#### Scenario: A D&D action on a Cosmere book

- **WHEN** "Ingest text" is asked for a Cosmere book through the API
- **THEN** it is refused with a message, and nothing is stored

#### Scenario: The report

- **WHEN** reading a Cosmere book ends
- **THEN** the admin sees how many pages, blocks, tables and symbols were read and how many lines need a look
