# cosmere-book-records

## ADDED Requirements

### Requirement: The whole rulebook becomes records

Reading a Cosmere rulebook SHALL give records with a kind, a name, their place in the book, their page and their words. Every block
of the reading SHALL belong to one record or be left out for a named reason. Any other block SHALL be listed with its page.

#### Scenario: A talent

- **WHEN** the book prints a talent with a prerequisite and an activation
- **THEN** its record has the name, the tree, the prerequisites, the activation, the flavour text and the rules text

#### Scenario: A section without fields

- **WHEN** a section explains how conversations work
- **THEN** it is a rule with all its words

#### Scenario: Text that no record took

- **WHEN** a block fits no record and no reason to leave it out
- **THEN** the report names its page, and the run is marked "needs a look"

### Requirement: Same names stay apart

Records SHALL be told apart by their place as well as their name. Something the book prints again as a summary SHALL NOT become a
second record.

#### Scenario: One name in nine orders

- **WHEN** nine orders each have a talent "Invested"
- **THEN** there are nine records, each in its order

#### Scenario: A surge that two orders use

- **WHEN** the trees of two orders print the same surge talent
- **THEN** there is one record of it, in its surge

### Requirement: Records come from fixed rules

Records SHALL be made without a language model. The same reading SHALL give the same records on every run. A field the rules can't
read SHALL stay empty and be a question; it SHALL NOT be guessed.

#### Scenario: Running it twice

- **WHEN** the same book is read twice with the same corrections
- **THEN** both files are the same

#### Scenario: A field that can't be read

- **WHEN** a weapon's row has no readable damage
- **THEN** its damage is empty, and the record asks for a look at its page

### Requirement: The book checks its own records

After each run the app SHALL compare what the book says in two places: tree and talent, named and existing records, glossary pages,
defences and attributes. A difference SHALL be a question on the record with its page, and SHALL NOT change the record.

#### Scenario: Two symbols for one talent

- **WHEN** a tree prints another activation symbol than the talent's own text
- **THEN** the record keeps the talent's text and asks, naming both pages

### Requirement: Corrections survive a new run

A correction or approval SHALL be kept apart from the records and applied after every run. When the place now reads differently, the
record SHALL ask again and the correction SHALL stay. One whose record no longer exists SHALL be listed, not dropped. A run that
fails SHALL replace nothing.

#### Scenario: Reading again after a correction

- **WHEN** an admin corrected a price and the book is read again
- **THEN** the corrected price is there

#### Scenario: The reader now reads something else

- **WHEN** a corrected field is read differently than when it was corrected
- **THEN** the correction is still used, and the record asks for a look

### Requirement: Records stay out of D&D

Nothing of a Cosmere record SHALL enter the D&D search, the chat or the D&D entries.

#### Scenario: A D&D question

- **WHEN** a user asks the chat about a D&D rule
- **THEN** no Cosmere record can be in the answer
