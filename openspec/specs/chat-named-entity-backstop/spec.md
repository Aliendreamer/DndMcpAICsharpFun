# chat-named-entity-backstop Specification

## Purpose
Make sure the D&D entry that a player's chat question names reaches the chat model's tool results, even when the
model's own search wording missed it.

## Requirements

### Requirement: Named entry reaches the tool results

The chat SHALL add the entry that the player's last message names to the tool results the model reads, when the
model's tool calls in that turn returned results and none of them holds that entry.

#### Scenario: The model's search missed the named entry

- **WHEN** the player asks "After a failed save against Devour Intellect, which dice are rolled?" and the model's
  tool call returns only general saving-throw rules
- **THEN** the model's next request also carries the Intellect Devourer entry as an app-made lookup result

#### Scenario: The named entry is already in the results

- **WHEN** the player's question names Lamordia and a tool result in that turn already holds the Lamordia entry
- **THEN** nothing is added

#### Scenario: The question names nothing

- **WHEN** the player asks "Do I get death saving throws?" and the name lookup finds no named entry
- **THEN** nothing is added

#### Scenario: The model answers without calling a tool

- **WHEN** the model's request carries no tool results
- **THEN** nothing is added

### Requirement: One added entry per request, of bounded size

Each model request SHALL carry at most one added named entry, the entry SHALL be fetched at most once per player turn,
and the added entry's text SHALL NOT exceed the chat's whole-entry text limit (14,000 characters by default).

#### Scenario: Several tool rounds in one turn

- **WHEN** the model makes a second round of tool calls in the same turn and its results still miss the named entry
- **THEN** the second request carries the entry once, reusing the first fetch

#### Scenario: A very long entry

- **WHEN** the named entry's text is longer than the whole-entry limit
- **THEN** the added text is cut at the limit

### Requirement: A failed lookup never breaks the turn

If the name lookup or the entry fetch fails, the chat SHALL continue the turn with the model's own tool results
unchanged.

#### Scenario: Entry fetch fails

- **WHEN** fetching the named entry throws an error
- **THEN** the model's request goes ahead without the added entry and the error is logged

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

### Requirement: The added entry is visible in the turn's trace

The turn's tool trace SHALL include the added lookup as an app-made call with its result, so the eval and logs grade
and show it like any other tool result.

#### Scenario: Eval grades an answer built from the added entry

- **WHEN** the chat added the Lamordia entry and the model answered "Viktra Mordenheim"
- **THEN** the turn's trace lists an app-made get_entity call whose result holds the Lamordia entry
