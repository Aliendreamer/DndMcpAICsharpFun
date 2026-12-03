# chat-ask-which-book Specification

## Purpose
TBD - created by archiving change chat-ask-which-book. Update Purpose after archive.

## Requirements

### Requirement: The chat asks which book when versions differ

The chat SHALL reply with a question naming the books, without calling the model, when the player's question names a
specific thing (not a rule or lore section) that is printed in two or more books whose texts differ, and neither the
question nor an earlier player message in the conversation names one of those books. The reply SHALL be "<Name> is in
<Book A> and <Book B>, and the versions differ. Which one do you want?" (more books listed with commas and "and"),
using the books' full names. Two texts differ when their word overlap (token F1) is below 0.9. A name match follows
the named-entity backstop's rules: whole names or multi-word printed names only, rule and lore sections skipped.
Only books of the chat's edition SHALL be offered: versions from the other edition are left out before deciding, so
when the differing versions are only one 2014 copy and one 2024 copy, no question is asked and the chat's edition is
used.

#### Scenario: A monster printed differently in two books

- **WHEN** the player asks "What traits do shadar-kai have?" and the shadar-kai entries of Mordenkainen's Tome of Foes
  and Mordenkainen Presents: Monsters of the Multiverse differ
- **THEN** the reply is "Shadar-kai is in Mordenkainen's Tome of Foes and Mordenkainen Presents: Monsters of the
  Multiverse, and the versions differ. Which one do you want?" and the model is not called

#### Scenario: A word-for-word reprint

- **WHEN** the player asks about Absorb Elements, printed in Elemental Evil Player's Companion and Xanathar's Guide to
  Everything with the same text
- **THEN** the question is answered normally

#### Scenario: The question names a book

- **WHEN** the player asks "What traits do shadar-kai have in Tome of Foes?"
- **THEN** the question is answered normally

#### Scenario: An earlier message named a book

- **WHEN** an earlier player message in the conversation named Monsters of the Multiverse and the player now asks
  about shadar-kai
- **THEN** the question is answered normally

#### Scenario: Only the two editions differ

- **WHEN** the chat's edition is 2014 and the player asks about a spell whose Player's Handbook and Player's Handbook
  2024 texts differ, with no other book printing it
- **THEN** no question is asked and the question is answered from the 2014 edition

### Requirement: The book question is an ordinary turn

The app's book question SHALL be saved in the conversation history like any answer, and the turn's trace SHALL record
that the app asked and which books it named.

#### Scenario: The question appears in history

- **WHEN** the app asks which book
- **THEN** the player's message and the question are both in the conversation history after reload

### Requirement: The chosen book reaches the model

When the previous reply was the app's book question and the player's message names one of the books it listed, the app
SHALL add a system note telling the model to use that book's version of the named thing.

#### Scenario: The player picks a book

- **WHEN** the app asked about shadar-kai and the player answers "Tome of Foes"
- **THEN** the model receives a note to use the Mordenkainen's Tome of Foes version of shadar-kai

### Requirement: Books are recognised by their usual names

A message SHALL count as naming a book when it contains the book's catalog key (as a whole word, e.g. "PHB", "MPMM"),
its full name, or a common short name (e.g. "Player's Handbook", "Monster Manual", "Xanathar's", "Tasha's",
"Tome of Foes", "Monsters of the Multiverse", "Fizban's", "Van Richten's", "Wildemount", "Eberron", "Ravnica",
"Strixhaven", "Sword Coast", "Bigby"), ignoring case and apostrophe style.

#### Scenario: A short name

- **WHEN** the player writes "the xanathars one"
- **THEN** it names Xanathar's Guide to Everything

### Requirement: The eval answers the book question

When an eval turn's reply is the app's book question, the eval SHALL send a second turn, with the first exchange as
history, naming the book of the case's first evidence entry that is among the asked books, and grade that second
reply. When no evidence book is among them, the first reply is graded as is.

#### Scenario: Eval case with evidence in one of the books

- **WHEN** a case's evidence is `mtf.race.shadar-kai` and the app asks Tome of Foes or Monsters of the Multiverse
- **THEN** the eval answers "Mordenkainen's Tome of Foes" and grades the reply to that
