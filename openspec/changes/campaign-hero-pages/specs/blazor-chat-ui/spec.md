## ADDED Requirements

### Requirement: A new answer scrolls into view

The chat SHALL bring the start of a new answer into view when it arrives.

#### Scenario: Long answer

- **WHEN** an answer longer than the screen arrives
- **THEN** the chat shows the answer from its first line

### Requirement: The message box fits a phone

At 390 pixels wide the message box SHALL take the full width, with the web search option and buttons on a line below it.

#### Scenario: Typing on a phone

- **WHEN** the chat is open at 390 pixels wide
- **THEN** the message box spans the screen and every button is fully visible
