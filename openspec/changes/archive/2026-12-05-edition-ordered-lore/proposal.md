# Proposal: edition-ordered lore

## Why

In a 2014 chat, `search_entities "basilisk"` returned the 2024 Monster Manual's Basilisk lore first, ahead of the 2014
Basilisk lore and the 2014 stat block. Ranking moves the chat's edition first for every type except Lore, which keeps
its search position. The 2024 lore took the first slot and its wide text, and the model missed the 2014 save DC
(eval case `ref.monster.basilisk-or-medusa`).

## What Changes

- Lore entries of the chat's edition rank ahead of Lore entries of the other edition. Lore still keeps its slots among
  the other results; only the order inside the Lore slots changes.
- Lore with no edition counts as the chat's edition, the same as other entries.

## Impact

- `Features/Retrieval/EditionOrder.cs` (`Prefer`) and its callers in `DndMcpTools`.
- Spec `chat-edition`: the "Lore is not reordered" scenario is replaced.
