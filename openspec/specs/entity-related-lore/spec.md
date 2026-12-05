# entity-related-lore Specification

## Purpose
Link every non-Lore entity to the Lore entries of its own book that describe it, and serve that lore only when a caller
asks for it, so entity lookups stay short while lore questions get the book's own text.

## Requirements

### Requirement: Entities list their related lore

Each non-Lore entity in a canonical book SHALL carry `relatedLore`, the ids of Lore entities from the same book that
describe it, linked by evidence in this order:

1. an exact (normalised) name match;
2. a family match (the Lore entry names the entity's family, such as "Black Dragon" for an Adult Black Dragon);
3. Lore entries that directly follow a linked entry, on the same or next page, up to the next non-Lore entity.

A link from any other source SHALL NOT be made. Declined Lore entities SHALL never be linked. An entity with no link SHALL
carry an empty list. Entity text and search embeddings SHALL NOT change.

#### Scenario: Exact name

- **WHEN** mm14 holds `mm14.monster.doppelganger` and `mm14.lore.doppelganger`
- **THEN** the doppelganger's `relatedLore` includes `mm14.lore.doppelganger`

#### Scenario: Family

- **WHEN** a Lore entry "Black Dragon" precedes the black dragon stat blocks in the same book
- **THEN** each black dragon stat block (wyrmling to ancient) lists it

#### Scenario: Other book

- **WHEN** a Lore entry with the same name exists only in another book
- **THEN** it is not linked

### Requirement: Lore links are reviewable and correctable

A link supported only by page position SHALL be flagged for review. An admin override of the `relatedLore` field SHALL
replace the computed list for that entity, and it SHALL survive later re-linking.

#### Scenario: Override wins

- **WHEN** an override sets an entity's `relatedLore` to `[]`
- **THEN** after apply-overrides the entity has no lore links, even though the linker found one

### Requirement: Lore is offered, not sent

An entity returned by `get_entity` or by an entity search SHALL include one line naming its available lore (names, no
text) when `relatedLore` is not empty. Lore text SHALL be returned only when the caller asks for it.

#### Scenario: Plain lookup

- **WHEN** `get_entity` is called for the doppelganger without `includeLore`
- **THEN** the result is the stat block plus a "Lore available: Doppelganger" line, with no lore text

### Requirement: Lore on request

`get_entity` SHALL accept an optional `includeLore`. When it is true, the result SHALL append the text of each linked Lore
entry, each with its name and page. The pieces SHALL come in book order, within the tool's existing text budget. This
SHALL hold for chat and MCP callers alike.

#### Scenario: Asked for lore

- **WHEN** `get_entity` is called for the doppelganger with `includeLore: true`
- **THEN** the result includes the doppelganger lore text and its page (83)

#### Scenario: No lore

- **WHEN** `includeLore: true` is passed for an entity with an empty `relatedLore`
- **THEN** the result is the plain entity, with no error

### Requirement: The chat asks for lore on lore questions

The chat SHALL be instructed to request lore (`includeLore`) for questions about an entity's behaviour, history, ecology,
society or "what is it like".

#### Scenario: Lore question

- **WHEN** a player asks "what do doppelgangers want?"
- **THEN** the tool call fetches the doppelganger with `includeLore: true`, and the answer's source points at the lore page

### Requirement: Lore reaches every entity lookup

The named-entity backstop SHALL fetch an entity with its lore when the question is a lore question, and `search_dnd`
entity hits SHALL carry the "Lore available" line.

#### Scenario: Lore question without a model lookup

- **WHEN** a player asks "what do doppelgangers want?" and the backstop adds the doppelganger
- **THEN** the added result includes the doppelganger lore text

#### Scenario: Prose search entity hit

- **WHEN** `search_dnd` returns the doppelganger entity among its hits
- **THEN** that hit carries "Lore available: Doppelganger (p.82)"
