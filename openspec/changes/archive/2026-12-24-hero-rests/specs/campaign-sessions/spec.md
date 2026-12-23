## ADDED Requirements

### Requirement: Rests are in the journal

A finished rest of a campaign's hero SHALL be an entry in the campaign log and, while a session is open, in that session's journal. A party rest SHALL be
one entry with the heroes' names.

#### Scenario: Party rest in a session

- **WHEN** the DM calls a long rest for four heroes during a session
- **THEN** the journal has one line "Long rest" with the four names

#### Scenario: Practice hero

- **WHEN** a hero without a campaign rests
- **THEN** no entry is made
