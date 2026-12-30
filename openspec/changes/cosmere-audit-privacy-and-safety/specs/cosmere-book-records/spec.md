# Spec Delta

## ADDED Requirements

### Requirement: A failure never writes book words into a log

A failed reading, review load or review save of a Cosmere book SHALL log the book and the kind of the failure, and MUST NOT log the
failure's text or a record's id.

#### Scenario: A review save fails

- **WHEN** saving a correction of a record fails
- **THEN** the log names the book and the kind of error, and nothing made from the book's words

#### Scenario: The reader fails on a line of the book

- **WHEN** a reading stops on an error whose message quotes the text
- **THEN** neither the app's log nor the book's last message holds that text

### Requirement: A magazine is added only under a title the app knows

The app SHALL refuse to add a Chasmfiend magazine under a title that would leave its adventure pages open, and SHALL name the titles it
accepts.

#### Scenario: A title with an extra word

- **WHEN** an admin adds the second magazine as "Chasmfiend Magazine Issue 2"
- **THEN** the book is not added, and the message names the accepted titles
