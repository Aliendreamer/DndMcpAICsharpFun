# cosmere-book-records

## ADDED Requirements

### Requirement: A stat block is complete

A stat block's record SHALL have a field for every line the block prints, with the numbers as printed. A line the reader does not
know SHALL be a question. A defence that differs from its attributes SHALL stay as printed and be a question until it is approved.

#### Scenario: Immunities

- **WHEN** a stat block prints a line of immunities
- **THEN** the record has them in a field

#### Scenario: A number with a star

- **WHEN** an attribute is printed with a star and the block says what the star means
- **THEN** the record has the number, and names the attribute as one that is reduced

#### Scenario: A defence that does not add up

- **WHEN** a block prints a defence of 16 and its attributes give 14
- **THEN** the record says 16 and asks

### Requirement: The era of a Mistborn entry

An entry marked with an era SHALL have that era as a field, and the mark SHALL NOT be part of its name or text. A mark on a
heading or a part's banner SHALL count for everything under it, and a nearer mark SHALL win. An entry with no mark on it or above it
SHALL have no era.

#### Scenario: A vehicle of the second era

- **WHEN** a table marks a vehicle with "ERA 2"
- **THEN** its record has the clean name and the era 2

#### Scenario: A part of the second era

- **WHEN** the banner of a part says "in ERA 2" and a section under it has no mark of its own
- **THEN** the section's record has the era 2

### Requirement: A record holds only its own words

The words of a picture's caption, of a quote beside the text and of a table that only stands on the same page SHALL NOT be in a rule's
own text. Words that the page does not show SHALL be left out and counted in the report. A cell whose frame spans several rows SHALL
give its value to each of them.

#### Scenario: A caption under a rule

- **WHEN** a picture with a caption stands under a rule's paragraph
- **THEN** the caption is among what stands beside the rule, and not in its text

#### Scenario: One cell for four rows

- **WHEN** a table prints a season once beside four months
- **THEN** each of the four rows has the season

### Requirement: Requirements keep their meaning

A talent's requirement with alternatives SHALL keep them as alternatives. A requirement in plain words SHALL be kept as words.

#### Scenario: One of two skills

- **WHEN** a talent asks for one skill or another
- **THEN** the record says that either is enough

### Requirement: Charts are read as what they say

A chart whose tiles hold sentences SHALL give one record for each tile. A chart of drawings and names only SHALL be left out for a
named reason.

#### Scenario: A metal in a chart over two pages

- **WHEN** a chart over two pages has a tile for a metal with its effect
- **THEN** there is a record named after the metal, under the chart's whole title

### Requirement: World guides stay sections

A section about a place, a people or history SHALL be a rule under the book's headings with all its words. The reader SHALL NOT
decide what kind of thing it is about.

#### Scenario: A city

- **WHEN** a world guide describes a city under its nation
- **THEN** the record has the city's name, its nation as its place, and all its words

### Requirement: Names and index are checked

A name that looks like a piece of a word SHALL be a question. An index entry SHALL be a record with its pages, and a question when the
term is on none of them.

#### Scenario: A cut title

- **WHEN** a record's name is the second half of a title cut by the page's edge
- **THEN** the record asks for a look
