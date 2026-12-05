# Spec Delta

## ADDED Requirements

### Requirement: Lore reaches every entity lookup

The named-entity backstop SHALL fetch an entity with its lore when the question is a lore question, and `search_dnd`
and `search_lore` entity hits SHALL carry the "Lore available" line.

#### Scenario: Lore question without a model lookup

- **WHEN** a player asks "what do doppelgangers want?" and the backstop adds the doppelganger
- **THEN** the added result includes the doppelganger lore text

#### Scenario: Prose search entity hit

- **WHEN** `search_lore` returns the doppelganger entity among its hits
- **THEN** that hit carries "Lore available: Doppelganger (p.82)"
