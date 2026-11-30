# Spec Delta

## Purpose

Make sure the D&D entry that a player's chat question names reaches the chat model's tool results, even when the
model's own search wording missed it.

## ADDED Requirements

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
