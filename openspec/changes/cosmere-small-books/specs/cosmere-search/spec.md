# cosmere-search

## ADDED Requirements

### Requirement: A short book does not repeat its full one

Where a short version of a book and the full book both have an entry of the same kind and name, the search and the lists SHALL give the
full book's entry only. An entry that only the short book has SHALL be found.

#### Scenario: A rule in both

- **WHEN** a player asks about a rule that the Starter Rules and the Stormlight Handbook both explain
- **THEN** the answer comes from the Handbook, and the rule is not given twice

#### Scenario: Only the short book is there

- **WHEN** the Starter Rules are in the app and the Stormlight Handbook is not
- **THEN** the Starter Rules answer
