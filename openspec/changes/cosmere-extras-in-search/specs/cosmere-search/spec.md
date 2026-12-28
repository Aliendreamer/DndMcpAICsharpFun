# cosmere-search

## ADDED Requirements

### Requirement: Heroes and summaries are found and shown whole

The search and the list SHALL know the kinds `hero` and `summary`. A hero or a summary that the question names SHALL be shown up to the length
that an opponent has.

#### Scenario: Which ready-made heroes are there

- **WHEN** someone asks for the list of heroes
- **THEN** all twelve are listed, also for someone who is no admin

#### Scenario: A summary is for admins

- **WHEN** someone who is no admin asks for a chapter's summary
- **THEN** nothing of the GM tools is given or named

### Requirement: Every short version stands behind the Handbook

An entry of the Starter Rules or of the GM Rules Overview whose kind and name the Handbook has too SHALL be given from the Handbook only.

#### Scenario: The same heading in both

- **WHEN** the overview and the Handbook both have a rule with one name
- **THEN** the answer comes from the Handbook, and the overview's entries that only it has are still found

### Requirement: A group without an entry of its own comes with its members

When a question names a group that has no entry, the entries whose own text says that their subject is one of it, or a member of it, SHALL come
along. They SHALL take no place of the main entries.

#### Scenario: Who is in it

- **WHEN** three persons' entries each say "is one of" the group that is asked for
- **THEN** all three are given
