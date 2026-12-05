# Design

## Context

`EditionOrder.Prefer` reorders non-Lore hits by edition and leaves Lore hits at their positions. The 2026-12-03
`chat-edition-aware` design left Lore unordered because lore "holds for both" editions. Since then the 2024 Monster
Manual has added edition-specific lore with the same names as the 2014 lore.

## Decisions

1. **Owner pick (2026-12-05): option A.** Order the Lore slots by edition too: the chat's edition first, relevance
   order within each edition. Lore keeps the positions Lore held. Rejected option B, which also moved an exact-name
   stat block ahead of same-named Lore.
2. Other-edition lore stays in the results, below the chat's edition, as it does for other types. No other-edition
   reservation for Lore.
3. Lore with an unknown edition (setting books) counts as the preferred edition, the same rule as non-Lore.

## Risks

- A same-named 2014 Lore can still take the first slot ahead of the 2014 stat block. That is accepted under option A:
  the stat block follows, and the lore offer line links them.
