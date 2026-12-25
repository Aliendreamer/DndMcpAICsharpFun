# class-feature-lookup Specification

## Purpose
Finding a class feature by its name and giving the model the right section of a long class entry.

## Requirements

### Requirement: A feature heading is recognised in every printed form

A name SHALL count as a heading inside an entry's text when, ignoring case and treating runs of spaces, line breaks
and punctuation inside the name as one space, it starts a line (optionally after "Level <number>:") and is followed by
a line break and a capitalised word, by ". " or ": " and a capitalised word, or by a capitalised word with the line
break lost. A mention inside a sentence SHALL NOT count.

#### Scenario: The 2014 form

- **WHEN** the Monk text holds "Flurry of Blows⏎Immediately after you take the Attack action…"
- **THEN** "Flurry of Blows" is a heading of the Monk entry

#### Scenario: The 2024 inline form

- **WHEN** the 2024 Monk text holds "Flurry of Blows. You can expend 1 Focus Point…"
- **THEN** "Flurry of Blows" is a heading of that entry

#### Scenario: The 2024 level form

- **WHEN** the 2024 Paladin text holds "Level 6: Aura of Protection⏎You radiate a protective…"
- **THEN** "Aura of Protection" is a heading of that entry

#### Scenario: A mention

- **WHEN** a subclass text holds "Your Flurry of Blows, Patient Defense, and Step of the Wind gain…"
- **THEN** "Flurry of Blows" is not a heading of that subclass

### Requirement: A feature's section can be read on its own

`get_entity` SHALL accept an optional `section` (a feature name). When the entry heads that name, it SHALL return the
entry's id, name, book, page and edition with only the section: from the heading through the text before the next
heading of any feature, at most 1,500 characters. When the entry does not head that name, it SHALL return the whole
entry as without `section`.

#### Scenario: Flurry of Blows from the 2014 Monk

- **WHEN** `get_entity` is called with id `phb14.class.monk` and section "Flurry of Blows"
- **THEN** the text returned starts with the Flurry of Blows heading, holds "spend 1 ki point to make two unarmed
  strikes", and does not hold the Patient Defense rule

#### Scenario: An unknown section

- **WHEN** the section name is not a heading of the entry
- **THEN** the whole entry is returned

### Requirement: The backstop adds the heading entry's section

When the player's question names a feature, the named-entity backstop SHALL rank entries that head it above entries
that only mention it (in every heading form), and when the entry it adds was matched by a feature heading rather
than by its own name, it SHALL add only that feature's section.

#### Scenario: Flurry of Blows in a 2014 chat

- **WHEN** the player asks "What does Flurry of Blows cost a monk?", the chat's edition is 2014 and the model's results
  hold no Monk entry
- **THEN** the backstop adds the Flurry of Blows section of `phb14.class.monk`, not Way of the Open Hand

#### Scenario: A whole named entry

- **WHEN** the question names a monster by its own name
- **THEN** the whole entry is added as before

### Requirement: Entity search shows the feature the query names

When `search_entities` returns a Class or Subclass entry that heads a feature the query names (two to five words of
the query), that result's text SHALL be the feature's section and the result SHALL rank first among results. When the
model passed a `type` and no result is named by the query or heads a feature it names, the search SHALL run again
without the type and use that result when it holds such an entry.

#### Scenario: Searching Flurry of Blows among classes

- **WHEN** the model searches "Flurry of Blows" with type Class in a 2014 chat
- **THEN** the first result is the 2014 Monk and its text is the Flurry of Blows section

#### Scenario: A wrong type guess

- **WHEN** the model searches "Aura of Protection" with type Spell
- **THEN** the results come from the search without the type and the Paladin entry, with its Aura of Protection
  section, is first

### Requirement: The chat edition's counterpart replaces an other-edition hit

When `search_entities` runs with an edition and a returned non-Lore result belongs to the other edition while an entry
of the same type and name exists in the given edition and is not among the results, that entry SHALL be fetched and
placed ahead of the other-edition result, keeping the result count.

#### Scenario: The 2024 Sorcerer in a 2014 chat

- **WHEN** a 2014-edition search returns `phb24.class.sorcerer` but not `phb14.class.sorcerer`
- **THEN** `phb14.class.sorcerer` is in the results ahead of `phb24.class.sorcerer`

### Requirement: A long class shows the part the question asks about

When a Class or Subclass entry is added to the results by id (a counterpart or a feature lookup) and heads no feature the query names, its text SHALL be the
piece of the entry with the highest score, where each distinct query word the piece matches (a query word of four or
more letters matches a text word it begins, ignoring case) adds 1 divided by the number of the entry's pieces that
match it, so rare words outweigh common ones; when another piece matches a query word the best piece lacks, the best
of those is appended (at most two pieces). This applies only when the best piece matches at least two distinct query
words; otherwise the text is unchanged. A hit the vector search returned keeps its text.

#### Scenario: Quicken and twin

- **WHEN** the query is "What does a sorcerer pay to quicken a spell, and what does it cost to twin a 3rd-level
  spell?" and the 2014 Sorcerer is added as the counterpart of the 2024 one
- **THEN** its text is the piece holding "Quickened Spell" and "Twinned Spell"

### Requirement: 2024 class tables reach the model as named level lines

A 2024 Class entry's printed level table (rows "1 +2 …" through "20 +6 …", titled "<Class> Features") SHALL be
replaced in the text the model reads by named lines built from the 5etools class data, as 2014 tables already are
("Level 11: proficiency bonus +4; features: …; Sneak Attack 6d6").

#### Scenario: The 2024 Rogue

- **WHEN** the model reads `phb24.class.rogue`
- **THEN** its text holds "Level 11:" with the Sneak Attack dice for level 11 and no longer holds the bare row
  "11 +4 Reliable Talent"
