# chat-query-routing Specification

## Purpose
How the app narrows the tools offered to the chat model, and the fallbacks when the model finds nothing by itself.

## Requirements

### Requirement: The chat tool set SHALL be narrowed to the query's tool group when classification is confident

Before the chat LLM turn, the system SHALL classify the user's latest message to a tool group and offer the model only that group's tools plus the always-safe core. This narrowing SHALL apply only when the classifier's confidence meets the configured threshold; the LLM turn, tool execution, and streaming are otherwise unchanged.

#### Scenario: A character-resolution query offers the resolution tools
- **WHEN** the user asks "what's my breath weapon?" (a possessive/character-referential query) and confidence meets the threshold
- **THEN** the offered tool set is the `character-resolution` group's tools plus the always-safe core, not the full ~15-tool suite

#### Scenario: A structured-lookup query offers the entity tools
- **WHEN** the user asks "list all CR-5 flyers" (a set/quantifier query)
- **THEN** the offered tool set is the `structured-lookup` group (`search_entities`, `get_entity`) plus the always-safe core

### Requirement: A confident classification SHALL come from deterministic signals or an embedding backstop

The classifier SHALL first apply high-precision deterministic signals (possessive/character-referential → character-resolution; set/quantifier → structured-lookup; imperative-create → generation), treating a signal hit as maximally confident. When no signal fires, it SHALL embed the query via the existing embedding service and take the argmax cosine against per-group exemplar centroids as the group and confidence.

#### Scenario: A deterministic signal short-circuits the embedding path
- **WHEN** a query contains a character-referential signal (e.g. "my", "for my character")
- **THEN** it routes to `character-resolution` via the signal pass without an embedding call

#### Scenario: The embedding backstop handles a signal-free query
- **WHEN** a query fires no deterministic signal
- **THEN** the query is embedded and routed to the highest-cosine group, with that cosine as the confidence

### Requirement: The router SHALL never strand the model — safe full-set fallback

Every narrowed tool set SHALL include an always-safe core: `search_dnd`, `search_entities`, `get_entity`, `calculate_crafting` and `ask_rules`, the tools the persona names for any question. When confidence is below the threshold, the classification is empty, or a tool is not in the group map, the system SHALL offer the full tool set (the pre-router behavior). The router SHALL only remove redundant tools when confident and SHALL never remove the always-safe core.

#### Scenario: Low confidence falls back to the full tool set
- **WHEN** the classifier's confidence is below the configured threshold
- **THEN** the full tool set is offered (identical to the behavior before this change)

#### Scenario: The always-safe core is always present in a narrowed set
- **WHEN** any group is offered under confidence
- **THEN** the offered set still includes every tool of the always-safe core

#### Scenario: An unmapped tool is always offered
- **WHEN** a registered chat tool is not present in the tool-group map
- **THEN** it is treated as always-offered and is never hidden by narrowing

### Requirement: Each routing decision SHALL be observable

The system SHALL log/meter each routing decision with at least the chosen group, the confidence, the classification path (signal / embedding / fallback), and the offered-vs-total tool counts, so misroutes are auditable and the exemplars and threshold can be tuned from real usage.

#### Scenario: A routing decision is recorded
- **WHEN** the router narrows or falls back for a query
- **THEN** a structured record of `{group, confidence, path, offeredCount, totalCount}` is emitted

### Requirement: An empty reply SHALL be asked again with every tool

When the model's reply has no text, the system SHALL ask once more with the full tool set, and SHALL return a fixed message instead of an empty reply when the second reply is empty too.

#### Scenario: A hidden tool was called

- **WHEN** the first reply is empty because the model called a tool that was not offered
- **THEN** the turn is asked again with every tool and the second reply is returned

#### Scenario: Both replies are empty

- **WHEN** the second reply is empty too
- **THEN** a fixed message asks the user to rephrase

### Requirement: Chat SHALL offer one text search

Chat SHALL offer `search_dnd`, which searches prose and entities together, and SHALL NOT offer the prose-only `search_lore`. `search_lore` SHALL stay available to external MCP clients.

#### Scenario: A lore question in chat

- **WHEN** the chat tools are built
- **THEN** `search_dnd` is offered and `search_lore` is not

### Requirement: A question answered without a tool SHALL be looked up

When the model replies to a question without calling any tool, the chat SHALL run `search_entities` and, when available, `ask_rules` on the question itself, SHALL add their results to the conversation as tool results, and SHALL ask the model again without the first reply. The lookups SHALL be in the turn's tool trace, marked as made by the app. A message that is not a question SHALL NOT be looked up. A failed lookup SHALL NOT fail the turn.

#### Scenario: A rules question answered from memory

- **WHEN** the model answers "what DC is the concentration save?" without a tool call
- **THEN** the chat runs both lookups, asks again with their results and returns the second reply

#### Scenario: The model called a tool itself

- **WHEN** the model's reply comes after a tool call
- **THEN** the reply is returned as it is and the chat makes no lookup

#### Scenario: Not a question

- **WHEN** the user writes "thanks, great session"
- **THEN** the reply is returned as it is and the chat makes no lookup

#### Scenario: A lookup fails

- **WHEN** every lookup throws
- **THEN** the first reply is returned
