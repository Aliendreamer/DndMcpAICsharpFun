# Spec Delta

## ADDED Requirements

### Requirement: Library follows registered and removed books at once

The Library's book list SHALL reflect a book registration, a book deletion or the end of a book job on the next load
of the Library page, without waiting for any cache to expire.

#### Scenario: New book appears

- **WHEN** an admin registers a catalog book's PDF
- **THEN** the next Library load lists that book

#### Scenario: Deleted book disappears

- **WHEN** an admin deletes a book
- **THEN** the next Library load no longer lists it
