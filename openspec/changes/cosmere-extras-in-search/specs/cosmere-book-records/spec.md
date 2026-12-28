# cosmere-book-records

## ADDED Requirements

### Requirement: A ready-made hero is one record

The two pages of a hero's sheet SHALL give one record of the kind `hero`, named as the sheet names it, with every value, talent, weapon and text
that is printed. A value SHALL be taken from its own box. An empty box SHALL give nothing.

#### Scenario: Two heroes in one file

- **WHEN** a file has the sheets of two heroes, two pages each
- **THEN** there are two records, each with its own values, equipment and backstory

#### Scenario: A value that does not add up

- **WHEN** a skill's printed modifier is not its attribute plus its filled circles
- **THEN** the record keeps the printed numbers and asks

### Requirement: A chapter summary is one record

A summary page SHALL give one record of the kind `summary`, named by its chapter and title, with the text in reading order. A label drawn
inside a sentence SHALL stay at its place, in square brackets.

#### Scenario: A label inside a sentence

- **WHEN** a sentence has a coloured label between its words
- **THEN** the sentence stays whole, with the label's words in brackets, and no record is named after the label

### Requirement: Pages that repeat a book give no records

Of a file that mostly repeats a book, only the listed pages SHALL give records. The report SHALL count what the other pages hold.

#### Scenario: An opponent printed again

- **WHEN** a page that is not listed prints an opponent of the adventure
- **THEN** the file has no record of it
