# Live fight view

## Context

- `Combats` and `Combatants` can be read only by the Owner, Co-DMs and admins (row-level security, and `CombatRepository`
  in C#). Row-level security hides rows, not columns, so it cannot show a monster without its HP.
- `InitiativeTracker.razor` calls `CombatRepository` and `CombatService` directly. Writes change single fields.
- Every fight write already announces `CampaignPart.Combat` (ids only) to all open pages of the campaign. Players' pages
  ignore it because they have no fight panel.
- A hero that leaves the campaign is taken out of the fight by a database function, outside `CombatRepository`. Those
  paths announce `Party` or `Members`.
- `DbSessionContext` keeps the database user in an `AsyncLocal`. It does not travel with an actor message.
- The log entry of an ended fight is readable by every member and holds real names and monster HP.

## Goals / Non-Goals

**Goals:** everyone at the table sees the same fight within about a second; a player never receives a number, name or
fighter the DM keeps secret; two people acting at once never lose a change; no polling.

**Non-goals:** see the proposal.

**Failure even if it works:** an ambush or a monster's identity given away.

## Approaches

| Approach | For | Against |
| --- | --- | --- |
| SQL functions that mask and write | The database itself keeps the secret | Rules in SQL, turn logic written twice. Rejected by the owner |
| A second table with what players see | Simple reads | Every fight write must keep two copies in step |
| In-memory fight object with a lock | No new library | Our own lifecycle, ordering and failure handling |
| **Akka.NET actors (owner picked, 2026-12-17)** | One change at a time per fight, one database read for all viewers, a home for part 3 | New library; hiding depends on C# and its tests |

## Decisions

Owner's decisions are marked (owner). The rest are Claude's calls, open to correction.

1. **Actors (owner).** A `TableActor` per campaign starts when the Game table is first used. It starts one `FightActor`
   child when a fight is running and stops it when the fight ends. Both stop after 30 idle minutes and come back on the
   next request. The table actor holds no roles: the app reads roles fresh on every call, so a removed member loses
   access at once.
2. **Postgres stays the truth.** The fight actor saves through `CombatRepository`, then answers. It keeps the loaded fight
   in memory only to serve reads, and drops it after each write, on any error, and on a relevant announcement. A crash or
   restart loses nothing that was answered as saved. No Akka persistence, cluster or remoting.
3. **One door.** Pages call a `FightService`. It checks the caller's role with `CampaignAccess` in the page's own session,
   then asks the actor, with the caller's id and role in the message. Nothing else talks to the actors. The DM tracker
   moves to it for the running fight; the list of past fights stays on the repository.
4. **Database user.** For a DM's write the actor opens `RunAsUser(caller)`, so row-level security checks it again. Loading
   the fight, and a player's three writes, use quiet system mode, because players have no rights on the tables. This
   widens system mode from background work to these named actions; `CLAUDE.md` will say so.
5. **Changes from outside.** `LiveWorker` tells the table actor to drop its copy before it sends a `Combat`, `Party`,
   `Members`, `Settings` or `Deleted` message to the pages, so a page that reloads reads the new state.
6. **Masking is one pure function** from fight and viewer to a separate `PlayerFightView` type that has no field for a
   hidden value. Monster HP and AC are nullable and filled only with "show everything" on.
7. **States:** Unhurt at full HP, Hurt above half, Bloodied at half or less, Down at 0. A monster without a maximum HP
   shows no state.
8. **Names (owner):** the stat block's name unless the DM set a name for players. The field is also in the add step.
   "Show everything" changes neither names nor hidden fighters.
9. **Hidden fighter's turn:** players see "The DM is acting". The turn list gives no position and no count.
10. **Player actions (owner).** Only on a fighter linked to a hero the caller owns, in the running fight, by a caller with
    the Player role. A Player's hit and heal are amounts added to the saved HP, as for the DM. Initiative can be set while
    it is empty or the first turn has not been passed; afterwards the DM changes it. "End my turn" names the fighter and
    the round, and does nothing if that turn is over.
11. **Viewers**, including people watching a public campaign, see what players see, without buttons.
12. **Player-style fighters without a hero** show real HP like heroes. Only the DM changes them.
13. **Failure.** A request that gets no answer in 5 seconds shows the tracker's normal error line and reads the fight
    again, because the save may have gone through.

```text
Round 3                       Goblin ambush
  Mira (you)      18   HP 24/31   [amount] [Hit] [Heal]
> Cloaked figure  15   Bloodied   Prone (2 rounds)
  Thorn           12   HP 9/40
                                  [End my turn]  (on your turn only)
```

## Risks / Trade-offs

- [Hiding depends on C#, not the database] → a separate view type, one masking function, tests for every role, and the
  tables stay closed to players.
- [System mode in a user's action] → only inside the fight actor, only for the running fight, after the ownership check.
- [Actor state goes stale] → decision 5, with a test for a hero leaving during a fight.
- [Akka with .NET 11 and xunit v3 4.0.4] → `Akka.Hosting` 1.5.76 targets net6.0/netstandard2.0 and its test kit is built
  for xunit v3 3.2.2. Task 1.1 proves both before anything else; without the kit, tests start a real actor system.
- [Load] → one change costs one read of the fight, at most two, however many pages are open. Each page also reads its role.

## Migration Plan

One additive migration with defaults: no name for players, not hidden, show everything off. A running fight keeps working.

## Open Questions

None.
