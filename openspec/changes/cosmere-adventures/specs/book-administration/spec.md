# book-administration

## ADDED Requirements

### Requirement: The admin says whether a Cosmere book is an adventure

An admin who adds a Cosmere book SHALL say whether it is an adventure. The app SHALL refuse the book without an answer. A D&D book takes no
answer. The Books tab SHALL show which books are adventures.

#### Scenario: No answer

- **WHEN** an admin adds a Cosmere book and does not say whether it is an adventure
- **THEN** the book is refused and the message says what is missing

#### Scenario: The books already there

- **WHEN** the app starts with books from before
- **THEN** none of them is an adventure
