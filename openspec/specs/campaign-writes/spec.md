# campaign-writes Specification

## Purpose
What every write to campaign data guarantees: a refused write changes nothing and is reported as refused, and open pages
are told about a saved change once, after it is stored.

## Requirements

### Requirement: A refused write changes nothing and tells nobody

When the database refuses a write, or the row is not visible to the user, the write SHALL change nothing, SHALL be
reported as refused and not as an error, and SHALL NOT be announced to open pages.

#### Scenario: A player tries to write history

- **WHEN** a Player saves a history entry
- **THEN** nothing is stored, the page is told it was refused, and no open page reloads

#### Scenario: A row deleted meanwhile

- **WHEN** a DM saves an edit to a history entry that another DM has just deleted
- **THEN** the edit is reported as refused and nothing is announced

### Requirement: Nothing to change is not a refusal

A write that finds nothing different from what is stored SHALL be reported as such, apart from a refusal, and SHALL NOT
be announced.

#### Scenario: Saving without a change

- **WHEN** a user saves something they may change without having changed it
- **THEN** no "not allowed" message is shown and no open page reloads

### Requirement: A conflict names its cause

A write that breaks a uniqueness rule SHALL be reported as a conflict that says which rule, apart from a refusal.

#### Scenario: Name already in use

- **WHEN** a write is stopped because the name is already used
- **THEN** the page can say so instead of "not allowed"

### Requirement: Open pages are told once, after the save is stored

A saved campaign change SHALL be announced once and only after it is committed. A failure while preparing or sending the
announcement SHALL NOT undo or fail the save.

#### Scenario: Announced after the commit

- **WHEN** a DM adds a history entry
- **THEN** a page that reloads on the announcement already finds the entry

#### Scenario: The announcement fails

- **WHEN** the announcement cannot be prepared
- **THEN** the entry stays saved, the user sees a success, and the failure is logged

### Requirement: New campaign writes use the shared steps

A new write to campaign data SHALL go through the shared steps and SHALL state whom it tells, or that it tells nobody
and why. A test SHALL fail when a repository handles refusals by hand and is not on its list, and the list SHALL only
get shorter.

#### Scenario: A new repository with its own handling

- **WHEN** a repository is added that catches a database refusal itself
- **THEN** the test fails and names the file
