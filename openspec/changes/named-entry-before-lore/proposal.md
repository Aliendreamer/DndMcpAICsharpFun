# Proposal: named entry before same-named lore

## Why

After `edition-ordered-lore`, `search_entities "basilisk"` in a 2014 chat returns the 2014 Basilisk lore first (with
the wide text) and the 2014 Basilisk stat block third with a 248-character snippet, so the model still misses the
Petrifying Gaze save DC (eval `ref.monster.basilisk-or-medusa`). Owner picked option B (2026-12-05): the entry the
query names comes before Lore of the same name. Lore stays one call away through the "Lore available" line.

## What Changes

- In `search_entities`, a non-Lore result whose name equals the query (normalised) moves ahead of every Lore result
  with that same name, and carries its full entry text (the named-result budget) instead of the snippet it had.

## Impact

- `Features/Mcp/DndMcpTools.cs` (`search_entities`), tests in `DndMcpToolsTests`.
