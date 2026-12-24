## ADDED Requirements

### Requirement: The same file is registered once

Registering a PDF whose content is that of a registered book SHALL be refused, naming that book, also under another file name.

#### Scenario: Uploaded again

- **WHEN** an admin uploads a registered book's PDF under another name
- **THEN** nothing is registered and the message names the book on file
