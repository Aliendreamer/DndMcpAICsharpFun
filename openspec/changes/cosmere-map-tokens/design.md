# Design

## Context

See proposal.md. The try-out keeps places and sizes in two dictionaries of a singleton.

## Goals / Non-Goals

**Goals:** saved places, the same picture for everyone, the faults fixed.

**Non-Goals:** D&D, tokens outside a fight, distances, grids.

## Decisions

- **Storage:** places (map, fighter, x, y) and sizes (map) are new optional parts of `FightState`. No migration, a stored fight
  still reads, and they end with the fight. A table of their own was rejected: nothing reads them apart from the fight.
- **Writing:** a move is a step of `CosmereFightService`, under the fight's row lock, so two moves or a move and a turn can't undo
  each other. A player's move runs in system mode after the service checked the hero is theirs. Announced as `Combat`, as every step.
- **Waiting places:** a fighter not moved yet waits at the edge. Shown fighters take the first places, hidden ones wait in a row
  only the DMs see, so a player and the DM see a shown token in the same place. A fighter that is revealed or joins takes a free
  place; nobody already there moves. A pure function, worked out and saved with the step that changes who is shown.
- **What a player gets:** built from `PlayerFight`, so a hidden fighter has no token, name, place or picture.
- **Size:** per fight and map, so campaigns don't share it.
- **Phone:** a token's touch target is at least 44 px however small it is drawn.

## Risks / Trade-offs

- [A picture in `books/tokens` can come from an adventure, which only admins may read] → a player sees it only for a creature the
  DM put into the fight and did not hide, as with a paper token. **For the owner to confirm.**
- [One map, two movers at once] → the last move wins.
