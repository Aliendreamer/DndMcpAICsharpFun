# Design

## Context

`Heroes` has no status. The party is read in about ten places through `HeroRepository.GetByCampaignAsync`, with `AttendanceRepository.HeroIdsAsync` on top
during a session. A player may write their own `Heroes` row under row-level security, so a rule kept only in C# would not hold.

## Decisions

1. **One status with three values**, `HeroStanding`: `Active`, `Former`, `Dead`. A practice hero is always `Active`. A unique index on (campaign, user) for
   active heroes keeps the rule, also when two requests arrive at once.
2. **The database guards the status.** A trigger refuses a direct change of the status or of the campaign by the app's login; checked `SECURITY DEFINER`
   functions do them: bring a hero, ask, answer, cancel, mark dead, mark alive. Each checks the caller's role and an archived campaign; those that change who plays also check
   for a running fight.
   They take one lock per campaign, the same one that starting a fight takes, so a change and a fight can't cross.
3. **A free place** = no active hero, and the last active one did not leave by its player's own hand. Taking the active hero out, or deleting it, therefore
   needs the DM's yes for the next one. Without this, "take out, then add" would go around the DM. The membership row keeps that mark.
4. **A request is a row** (`HeroRequests`, at most one per person and campaign): the hero, when, and open or refused. The DM reads name, class and level
   through a function, because a practice hero is readable by its owner only. Allowing makes the change in the same transaction.
5. **"The party" is one question.** A new `HeroRepository.GetPartyAsync` returns active heroes; `HeroIdsAsync` leaves out the others. Fight, rests, rolls,
   auras, encounter building and session preparation use it. Only the campaign page and the bastions keep reading all heroes. A guard test lists who may.
6. **Attendance rows stay** when a hero dies or is replaced, so the session's record keeps who took part. A new hero gets its row at once if the old one was in
   the open session.
7. **Dead.** `app_save_fight_hp` sets it in the same statement as the 0 hit points. While dead, a hero's hit points, slots and rests can't be changed. Alive
   again: at least 1 hit point (Raise Dead says 1), and exhaustion 6 becomes 5, because level 6 would mean dead again. It becomes active if the place is free,
   otherwise former.
8. **0 hit points outside a fight, and exhaustion 6, do not mark a hero dead.** The player can set both, and dead is the DM's decision.
9. **Several heroes for one person** in the code of attendance (arrays of ids) stays; only the page stops offering a choice.

10. **Dead in a running fight.** The fight actor holds the hit points, so in a fight both marks go through `FightService`: the actor journals 0 or 1 hit points and
    the mark on the fighter, and the hero's status is written in the same step as the `Combatants` row. A heal on a dead fighter is refused by `FightRules`.
    Players see "Dead" on a hero's fighter. The end of the fight saves what the marks and hit points say.

## Risks

- A place that still reads all heroes would bring a dead one into play → decision 5 with its guard test.
- A DM ends a fight quickly and a hero lying at 0 is marked dead although the party won → the review names the hero and says so, the hit points can be raised
  there, and "Mark alive" takes it back.
- The status changes while a page is open → announced as `CampaignPart.Party` and `Attendance` after the commit, like other changes.
