# full-chain-eval

## ADDED Requirements

### Requirement: An eval question belongs to a system

Every eval set SHALL have one system, and its questions SHALL run through the chat with that system. The existing sets SHALL be D&D.

#### Scenario: The Cosmere set

- **WHEN** an admin starts the Cosmere set
- **THEN** its 40 questions run with the Cosmere persona part and the Cosmere tools

#### Scenario: Why a question failed

- **WHEN** a Cosmere question fails
- **THEN** the page says whether the search did not give the facts or the model did not use them

### Requirement: Cosmere results stay in the database

A run of the Cosmere set SHALL NOT write a report file, and its questions SHALL be read from their encrypted file.

#### Scenario: After a run

- **WHEN** a run of the Cosmere set ends
- **THEN** its results are on Admin > Eval, and no new file is in the project
