# cosmere-book-reader

## ADDED Requirements

### Requirement: The book's game picks the reader

The book extractor SHALL read a book with the reader of its game and with no other. A job for a game without a reader SHALL be
refused with a message. The D&D reader's results SHALL NOT change.

#### Scenario: A Cosmere book

- **WHEN** a book of the game Cosmere is read
- **THEN** the Cosmere reader reads it, and no D&D rule is applied to it

#### Scenario: An unknown game

- **WHEN** a job names a game that has no reader
- **THEN** the job is refused and nothing is read

#### Scenario: D&D books stay the same

- **WHEN** a D&D book is read before and after this change
- **THEN** both results are the same

### Requirement: Clean text in reading order

The Cosmere reader SHALL use the PDF's text, without OCR and without a language model. It SHALL give the text of a two-column
page in the order a person reads it, keep a sidebar as a block of its own, and join words split at a line's end and titles split
into letters. Page numbers, the running foot, artists' names and the shop's order line SHALL NOT be in the text.

#### Scenario: Two columns

- **WHEN** a paragraph runs from the foot of the left column to the top of the right one
- **THEN** it is one paragraph, without the running foot in between

#### Scenario: A sidebar

- **WHEN** a sidebar stands between two paragraphs of a column
- **THEN** the paragraphs follow each other and the sidebar is a block of its own

#### Scenario: The shop's order line

- **WHEN** a copy has the buyer's order line on its pages
- **THEN** that line is in no text, report or log

### Requirement: Action symbols become words

The reader SHALL turn each action symbol into words, whether it is a character or a drawing. A small drawing in a line of text
that the reader does not know SHALL be named in the report with its page and SHALL NOT be guessed.

#### Scenario: A drawn symbol

- **WHEN** a talent's activation is a drawn arrow for one action
- **THEN** the text says "Activation: [1 action]"

#### Scenario: An unknown symbol

- **WHEN** a line has a drawing with a shape the reader doesn't know
- **THEN** the report names the page, and the text marks the place

### Requirement: Tables keep their cells

The reader SHALL keep a table as rows and columns with its title, with or without a frame, and the words in a cell SHALL keep
their spaces. A table it can't read for certain SHALL be kept as text and named in the report.

#### Scenario: A weapons table

- **WHEN** a table row says "Axe", "1d6 keen", "Melee"
- **THEN** the row has these three cells, spelled like that

### Requirement: Each block says where it stands

Every block SHALL carry its headings from the chapter down, its page and its position on the page.

#### Scenario: Back to the page

- **WHEN** a block is read from the result
- **THEN** it names the page a person can open to compare it

### Requirement: Nothing is left out silently

After a run every printed line SHALL be in a block, or left out for a named reason. The report SHALL count both, and list each
other line with its page.

#### Scenario: A line nobody placed

- **WHEN** a line is in no block and has no reason to be left out
- **THEN** the report lists its page, and the run is marked "needs a look"

### Requirement: Only the book proves the book

The Cosmere reader SHALL take every word and number from the book itself, and SHALL NOT fill in or correct anything from another
source. It SHALL check that each line of the table of contents stands on the page it names. A failed check SHALL be shown as a
question with its page, and SHALL NOT change the text.

#### Scenario: A chapter that isn't on its page

- **WHEN** the table of contents names a heading that the reader didn't find on that page
- **THEN** the report asks for a look at that page, and the text stays as printed

#### Scenario: The book has a slip of its own

- **WHEN** a name is spelled in two ways in the book
- **THEN** both stay as printed, and nothing is corrected by the reader

### Requirement: Cosmere text stays out of D&D's search

The result SHALL be stored apart from the D&D entries, and nothing of a Cosmere book SHALL enter the D&D search or chat.

#### Scenario: A question about D&D

- **WHEN** a Cosmere book has been read and a user asks the chat a D&D question
- **THEN** no text of the Cosmere book can be found
