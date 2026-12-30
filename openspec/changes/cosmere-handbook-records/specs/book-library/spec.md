# book-library

## ADDED Requirements

### Requirement: Cosmere books are in the Library

The Library SHALL list each Cosmere book that has its PDF in a group of its own, and open it in the same reader as a D&D book: the
printed pages as pictures, turning, zooming and the remembered position. The contents SHALL come from the book's own headings, and
the search from its records' names. Every signed-in user SHALL be able to read it, and nobody else.

#### Scenario: Reading a page

- **WHEN** a signed-in user opens the Stormlight Handbook at a page
- **THEN** they see the picture of the printed page

#### Scenario: Finding a talent's page

- **WHEN** a user searches the open book for a talent's name
- **THEN** the reader offers it with its page and opens that page

#### Scenario: A book that was only added

- **WHEN** a Cosmere book was added but not read yet
- **THEN** its pages can be read, and it has no contents and no names to search
