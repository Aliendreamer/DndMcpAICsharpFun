## ADDED Requirements

### Requirement: Lost and failed work is shown on the book

A book whose work was still waiting when the app stopped SHALL show after the start that the work was lost and has to be started again. A search update that fails after a review SHALL be shown on
its book, naming the entry.

#### Scenario: Restart with work waiting

- **WHEN** the app restarts while "Ingest text" of a book waits
- **THEN** the book shows that it failed because of the restart, and nothing starts by itself

#### Scenario: The search update fails

- **WHEN** an entry is approved while Ollama is down
- **THEN** the book shows the failed update with the entry's name
