## MODIFIED Requirements

### Requirement: Heroes can be exported and imported as JSON

The heroes page SHALL let a user download any hero they own as a versioned JSON file and import such a file as a new practice hero of their own, rejecting invalid files with a plain message.
The file SHALL carry the hero's current state. A file without one SHALL be accepted.

#### Scenario: Export then import round-trips the sheet

- **WHEN** a user exports a hero and imports the file
- **THEN** a new practice hero with the same name, edition, sheet and current state appears in their list, labelled "Imported"

#### Scenario: A file from before

- **WHEN** a file without a current state is imported
- **THEN** the hero has the file's current hit points and nothing else spent

#### Scenario: A bad file is refused

- **WHEN** the file has edition "2016" or a Strength of 45
- **THEN** no hero is created and the page names the problem

#### Scenario: The file cannot choose the owner

- **WHEN** the file carries a userId, heroId or campaignId
- **THEN** they are ignored and the hero is the importer's practice hero
