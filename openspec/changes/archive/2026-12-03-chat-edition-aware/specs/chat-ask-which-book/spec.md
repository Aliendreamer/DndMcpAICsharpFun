## MODIFIED Requirements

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
