# Design

## Context

See proposal.md. Play is one JSON column (`CosmereHeroStates.Play`), changed inside `CosmereHeroRepository.PlayAsync`, which locks the
heroes it changes. The hero-place functions look only at D&D `Combats`.

## Goals / Non-Goals

**Goals:** the fixes of the proposal, with the database as the judge where it already is.

**Non-Goals:** locking a hero during a Cosmere fight; an actor for Cosmere fights.

## Decisions

- **Helper busy:** only active heroes' open rests count.
- **Injury twice:** the press carries the newest injury the page showed (a count can stay the same when a healed one makes room);
  the effect is refused once one is set.
- **Helper race:** a campaign's short rest rolls are held one at a time by an advisory lock (7009), and both checks run inside it.
  Locking the helper's row was the first idea: a player may not lock another player's hero.
- **Leaving a campaign:** a trigger on `Heroes` drops the open short rest, removes injuries healed by the old campaign's day and takes
  the day from the rest. Turning them into "days left" was the alternative: it needs a second shape for an injury, so it is not built.
- **Fight:** a new migration adds `app_campaign_fighting` (either game) and swaps it into the six functions that asked about `Combats`,
  by replacing that one check in their stored text; it fails if a function has no such check. Copying the six was the alternative.
  Applied migrations are not edited.
- **Values that save on their own:** the controls are disabled while a save runs, so nothing typed is dropped.
- **Late joiner:** the existing late-hero call also adds to a running Cosmere fight, through a small class that needs only the database.
  `CosmereFightService` can't be used there: it needs `AttendanceRepository`, which needs this call (a DI cycle). It writes in system
  mode, after the join was already checked.

## Risks / Trade-offs

- [A moved hero's injury never heals by days] → the player or DM removes it; the help page says so.
- [The fight is full when someone joins late] → the join stands, and the DM sees who is missing, as in D&D.
