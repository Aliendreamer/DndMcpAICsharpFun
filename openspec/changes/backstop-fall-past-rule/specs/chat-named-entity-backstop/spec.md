## MODIFIED Requirements

### Requirement: Only specific named things are added

The chat SHALL add only entries for specific named things (monsters, spells, classes, subclasses, feats, items, races,
backgrounds, places and other typed entries); it SHALL NOT add general rule or lore sections (entries of type Rule or
Lore), which the rules and lore tools already cover. A question names an entry only by the entry's whole name or by a
name of two or more words that the entry prints; a single word that merely heads a paragraph inside an entry SHALL NOT
count. Rule and lore matches are skipped, and the strongest remaining named match is the one added.

#### Scenario: The question mentions a rule by name

- **WHEN** the player asks "How many Hit Dice do they get back after one long rest?", the model's results lack the
  Long Rest rule section and no specific named thing matches the question
- **THEN** nothing is added

#### Scenario: A rule is the strongest match and a class only mentions it

- **WHEN** the player asks about "two-weapon fighting", the Two-Weapon Fighting rule is the strongest match and the
  Fighter class text also prints "Two-Weapon Fighting"
- **THEN** the rule is skipped and the Fighter entry is added when missing

#### Scenario: A sentence's first word matches a heading inside an item

- **WHEN** the player asks "What happens on a death saving throw when the d20 shows a 1?" and an item's text has a
  paragraph headed "What."
- **THEN** that item is not added

#### Scenario: A multi-word name printed inside a monster's text

- **WHEN** the player asks "After a failed save against Devour Intellect, which dice are rolled?"
- **THEN** the Intellect Devourer entry, whose text prints "Devour Intellect", is still added when missing
