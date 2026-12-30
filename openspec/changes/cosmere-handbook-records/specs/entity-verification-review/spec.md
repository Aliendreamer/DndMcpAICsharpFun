# entity-verification-review

## ADDED Requirements

### Requirement: Cosmere records are reviewed beside their page

An admin SHALL be able to choose the game on the Review page. For Cosmere it SHALL list the records, those with a question first,
and show a record's fields next to the picture of its page with the record's place marked. The admin SHALL be able to correct a
field or approve the record, each with a reason.

#### Scenario: Answering a question

- **WHEN** an admin opens a record whose tree and text disagree
- **THEN** they see the question, the fields and the page, and can approve what the text says

#### Scenario: A record over two pages

- **WHEN** a record begins on one page and ends on the next
- **THEN** both pages can be opened

#### Scenario: Not an admin

- **WHEN** a user who is no admin opens the Review page
- **THEN** they are refused, as today
