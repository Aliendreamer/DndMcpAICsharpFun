# mcp-retrieval-tools Specification

## Purpose
TBD - created by archiving change mcp-retrieval-tools. Update Purpose after archive.

## Requirements

### Requirement: search_entities tool performs structured entity search
The server SHALL expose a `search_entities` MCP tool that queries `IEntityRetrievalService` and returns matching entity records. A result whose name occurs in the query as whole words SHALL come before the others, the longest name first; Rule and Lore results only when the query is exactly their name, since questions hold words such as "attack" or "hit points". The first three results SHALL return wide text: up to 3,000 characters for a named result and up to 1,500 for another. Longer text SHALL be cut to a window that holds the best-ranked piece. Every other result SHALL return a snippet of 240 characters. The tool SHALL NOT take SRD filters: no indexed entity carries the flags.

Parameters:

- `query` (string, required) — search text
- `type` (string, optional) — entity type e.g. `"Spell"`, `"Monster"`, `"Class"`, `"Subclass"`
- `keyword` (string, optional) — trait tag keyword e.g. `"Amphibious"`, `"Pack Tactics"`
- `crMax` (double, optional) — maximum challenge rating (for monsters)
- `spellLevel` (int, optional) — spell level filter
- `topK` (int, optional, default 6) — number of results

#### Scenario: Basic entity search returns results

- **WHEN** a client calls `search_entities` with a non-empty `query`
- **THEN** the tool returns up to `topK` entity records with id, name, type, sourceBook, page (when known), edition, text and score

#### Scenario: search_entities with type filter narrows results

- **WHEN** a client calls `search_entities` with `query` and `type="Monster"`
- **THEN** only Monster entities are returned

#### Scenario: search_entities with crMax filter narrows monster results

- **WHEN** a client calls `search_entities` with `type="Monster"` and `crMax=2`
- **THEN** only monsters with CR ≤ 2 are returned

#### Scenario: search_entities with invalid type returns empty gracefully

- **WHEN** a client calls `search_entities` with an unrecognised `type` string
- **THEN** the tool returns an empty result list without throwing

#### Scenario: A named entity comes first with its whole text

- **WHEN** the query is "what are the armor class and hit points of the tarrasque?" and other entities rank above the Tarrasque
- **THEN** the Tarrasque is the first result and its text is not cut at 240 characters

#### Scenario: A long entity is cut around the match

- **WHEN** a named entity's text is longer than 3,000 characters and the best-ranked piece lies deep in it
- **THEN** the returned text holds that piece and is at most 3,000 characters plus ellipses

### Requirement: get_entity tool fetches a single entity by ID
The server SHALL expose a `get_entity` MCP tool that retrieves one entity from `IEntityRetrievalService` by its canonical ID.

Parameters:

- `id` (string, required) — canonical entity ID e.g. `"phb.spell.fireball"`

#### Scenario: get_entity returns the entity for a known ID

- **WHEN** a client calls `get_entity` with a valid entity ID
- **THEN** the tool returns the full entity record

#### Scenario: get_entity returns not-found message for unknown ID

- **WHEN** a client calls `get_entity` with an ID that does not exist
- **THEN** the tool returns a clear "entity not found" message string rather than throwing

### Requirement: search_dnd tool performs fused cross-channel retrieval

The MCP server SHALL expose a `search_dnd` tool that takes a `query` and `topK` and returns a single ranked list combining prose passages (`dnd_blocks`) and structured entities (`dnd_entities`), jointly reranked by the cross-encoder. Each result SHALL include a `source` field (`prose` or `entity`), an identifier, and a snippet/title. The existing `search_lore`, `search_entities`, and `get_entity` tools SHALL remain available and unchanged.

#### Scenario: search_dnd returns a merged ranked list

- **WHEN** `search_dnd` is called with a query and `topK`
- **THEN** it SHALL return up to `topK` results drawn from both prose and entities, ordered by a single reranking over the combined candidates

#### Scenario: Each result identifies its source

- **WHEN** `search_dnd` returns a result sourced from `dnd_entities`
- **THEN** that result SHALL have `source: "entity"` and the entity id

#### Scenario: Existing tools are unaffected

- **WHEN** `search_lore`, `search_entities`, or `get_entity` are called after `search_dnd` is added
- **THEN** they SHALL behave as before

### Requirement: search_lore tool searches prose by query alone
The server SHALL expose a `search_lore` MCP tool that queries `IRagRetrievalService` and returns matching prose blocks.

Parameters:

- `query` (string, required) — natural language question
- `topK` (int, optional, default 5) — number of results

#### Scenario: Basic lore search returns results

- **WHEN** a client calls `search_lore` with a non-empty `query`
- **THEN** the tool returns up to `topK` prose blocks with title, text, sourceBook, category, and score

#### Scenario: No edition or category argument

- **WHEN** a client reads the tool's schema
- **THEN** it has no `version` and no `category` parameter, because every indexed book is 2014 and block categories are coarse

### Requirement: Retrieval results carry the printed page
Every chat-facing retrieval result (`search_entities`, `list_entities`, `get_entity`, `search_dnd`, `search_lore`, and the passages of `ask_rules`, `ask_setting_lore` and `plan_downtime`) SHALL carry the page printed in the book, derived from the stored PDF page and the book's offset in `BookCatalog`. When the offset is not known, or the stored page lies before printed page 1, no page SHALL be given. `search_dnd` results SHALL also name their source book.

#### Scenario: A stored PDF page becomes the printed page

- **WHEN** a result comes from the Player's Handbook and its stored page is 204
- **THEN** its page is 203

#### Scenario: A book without a known offset gives no page

- **WHEN** a result comes from the System Reference Document
- **THEN** it carries no page
