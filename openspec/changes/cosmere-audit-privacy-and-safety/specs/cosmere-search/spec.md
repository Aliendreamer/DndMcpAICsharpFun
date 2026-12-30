# Spec Delta

## ADDED Requirements

### Requirement: A passing failure doesn't empty a book

A book whose records could not be loaded for a reason other than a broken file SHALL be loaded again at the next question.

#### Scenario: The database is away for a moment

- **WHEN** loading a book fails on the database and the next question comes after it is back
- **THEN** the book's records are found again, without a restart or a new reading
