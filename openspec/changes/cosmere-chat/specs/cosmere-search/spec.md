# cosmere-search

## ADDED Requirements

### Requirement: The Cosmere books have a search of their own

The entries of the Cosmere books SHALL be searchable in a store apart from the D&D search, with the corrections of the admins. The D&D
search SHALL NOT find a Cosmere entry, and the Cosmere search SHALL NOT find a D&D one.

#### Scenario: A corrected entry

- **WHEN** an admin corrects a talent's requirement on the Review page
- **THEN** the chat's next answer about it has the corrected requirement

#### Scenario: A book read before

- **WHEN** an admin chooses "Put into the search" for a book that is already read
- **THEN** its entries can be found, without reading the book again

#### Scenario: A deleted book

- **WHEN** a Cosmere book is deleted
- **THEN** none of its entries can be found

### Requirement: Entries are found by name and by meaning

A search SHALL find an entry that the question names, and entries that fit the question's meaning. Each result SHALL name its book and
the printed page.

#### Scenario: A named talent

- **WHEN** a player asks what a talent does and writes its name
- **THEN** the talent's own entry is among the results

#### Scenario: The same rule in both handbooks

- **WHEN** both handbooks print a rule with the same text
- **THEN** the search gives it once and names both books

#### Scenario: A rule that differs

- **WHEN** the two handbooks print a rule with different texts
- **THEN** both are given, each with its world

#### Scenario: A wrong guess of the model

- **WHEN** the model asks for a kind or a world the entry does not have, leaves out the search words, or lists with a filter nothing fits
- **THEN** the entry that fits the question is still among the results

#### Scenario: Nothing found

- **WHEN** nothing in the Cosmere books fits
- **THEN** the tool says so, and the answer says it was not found

### Requirement: All entries of a kind can be listed

The chat SHALL be able to list all entries of a kind with a filter on their fields, and to say how many there are.

#### Scenario: Which talents need a skill

- **WHEN** a player asks which talents need a skill
- **THEN** the list is complete, or says how many more there are

### Requirement: Answers link to the page

An answer from a Cosmere book SHALL link the pages it used, and the link SHALL open the page's picture beside the chat.

#### Scenario: Opening the page

- **WHEN** a player presses the link under a Cosmere answer
- **THEN** the printed page opens beside the chat

### Requirement: Book text stays out of logs, traces and files

No text of a Cosmere book SHALL be written to a log, a trace or a report file by the search, the chat or the evaluation.

#### Scenario: Traces with text are switched on

- **WHEN** the switch that records prompt text is on and a player asks a Cosmere question
- **THEN** the trace has the tools' names and times, and no text of a book
