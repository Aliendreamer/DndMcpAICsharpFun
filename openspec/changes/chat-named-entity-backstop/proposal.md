# Proposal

## Why

The chat model rewrites the player's question into its own search, and that rewrite sometimes misses the very
entry the player named. In the ministral-3-text reference run, "Devour Intellect" became an `ask_rules` question about
a *spell*, "Lamordia" a `search_dnd` query that returned Barovia, and "Hexblade's Curse" a `search_entities` query for
"Hexblade Warlock" that returned the base Warlock class. Searching the player's own words puts Intellect Devourer,
Lamordia and The Hexblade first. qwen3 has had the same kind of miss, so the fix belongs in the app, not the model.

## What Changes

- After each tool round, the chat checks whether the player's last message names a D&D entry (the app's existing name
  lookup) and whether any tool result so far already holds that entry.
- When the named entry is missing, the chat fetches it itself and adds it to the tool results the model reads, as an
  app-made lookup, at most once per turn and with its text capped at the whole-entry size the chat already uses.
- Questions that name nothing, and turns whose tool results already hold the named entry, are unchanged.
- Works the same for every chat model.

## Capabilities

### New Capabilities

- `chat-named-entity-backstop`: the chat makes sure the entry a player's question names reaches the model's tool results
  when the model's own search missed it.

### Modified Capabilities

(none)

## Impact

- Chat client pipeline (`Extensions/ChatExtensions.cs`, `Features/Chat/`): one new step next to the existing closing-message step.
- Uses the existing name lookup (`NamedEntityLookup`) and the existing `get_entity` tool; no new endpoints, no data changes.
- Adds at most one entry (≤ 14,000 characters) to a turn's model input, only when the named entry was missing.
