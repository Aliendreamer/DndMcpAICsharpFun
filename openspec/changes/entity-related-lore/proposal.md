# Proposal

## Why

A monster's lore (what it wants, how it lives, its history) sits in separate Lore entries, such as `mm14.lore.doppelganger`
next to `mm14.monster.doppelganger`. Nothing links the two, so looking up an entity shows only its stat block. A lore
question is answered only when search happens to find the lore entry. The owner wants each entity's lore to come with it,
for every entity type, but returned only when it is asked for, so ordinary lookups stay short and fast.

## What Changes

- A per-book linker writes `relatedLore` (a list of Lore entity ids from the same book) onto each non-Lore entity in
  `books/canonical/<slug>.json`. Links come from evidence:
  - an exact name match
  - a family name ("Black Dragon" → the black dragon stat blocks)
  - Lore sub-sections that directly follow a matched entry
  Links found from the page alone are flagged for review. Admins can correct a link with the usual overrides
  (`relatedLore` becomes an overridable field).
- `relatedLore` reaches the entity index as payload only. Entity text and embeddings do not change, so no book is
  re-embedded.
- `get_entity` and entity search results carry one short line naming the lore that is available, without the lore text.
- `get_entity` gains an optional `includeLore` argument that appends the linked lore text, each piece with its page.
- The chat persona tells the model to ask for lore (`includeLore`) on behaviour, history, ecology or "what is X like"
  questions.
- MCP callers get the same through the shared tool list. The chat tool snapshot changes on purpose (new argument).
- No UI change. Lore results carry their page, so the existing source chips and book-page reader already open them.

## Capabilities

### New Capabilities

- `entity-related-lore`: linking entities to their own book's Lore entries, and serving that lore on request.

### Modified Capabilities

<!-- none: get_entity's new optional argument and result line are owned by the new capability -->

## Impact

- Code:
  - `Domain/Entities/EntityEnvelope.cs` (new optional `RelatedLore`)
  - `Features/Ingestion/Programmatic/OverrideMerger.cs` (link step and `relatedLore` override root)
  - a new linker under `Features/Ingestion/Programmatic/`
  - the Qdrant entity payload (`Infrastructure/Qdrant/EntityPayloadFields.cs` and the entity ingestion and retrieval
    mapping)
  - `Features/Mcp/DndMcpTools.cs` (`get_entity`, search result lines)
  - the persona `Config/personas/companion.md` (git-crypt; the edit is made on disk)
- Canonical schema regenerates (`Schemas/canonical/*.schema.json`).
- Data: every `books/canonical/*.json` gains `relatedLore` after apply-overrides. A payload sync per book pushes it to
  Qdrant.
- Tests: the chat tool snapshot changes on purpose.
- Docs: no HTTP route changes are expected. If the payload sync becomes an admin route, the `.http` file and Insomnia
  collection are updated with it.
