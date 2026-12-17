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
| **Akka.NET actors (owner picked, 2026-12-17)** | One change at a time per fight, no database read per page, a home for part 3 | New library; hiding depends on C# and its tests |

## Decisions

Owner's decisions are marked (owner). The rest are Claude's calls, open to correction.

1. **Actors (owner).** A `TableActor` per campaign starts when the Game table is first used. It starts one `FightActor`
   child when a fight is running and stops it when the fight ends. Both stop after 30 idle minutes and come back on the
   next request. The table actor holds no roles: the app reads roles fresh on every call, so a removed member loses
   access at once.
2. **The actor is the live copy while a fight runs (owner).** Pages read the fight from the actor's memory, never from the
   fight tables. Each change is stored as one event in Akka's journal (`Akka.Persistence.Sql`, same Postgres, own schema),
   then applied and answered. A snapshot every 100 events keeps recovery short; journal and snapshots of a fight are
   deleted once its end is saved. No Akka cluster or remoting.
   **Background sync (owner).** HP, initiative, conditions, turn, round, order, removals and the three new fields are
   written to `Combats` and `Combatants` in batches, at most about a second later, and retried until they succeed. Three
   rare actions write the tables directly: starting a fight and adding fighters (the tables hand out the ids), and ending
   it, which first finishes the sync because the HP save reads those rows.
   **Restart (owner).** The fight comes back from the journal and the sync continues. A fight with no journal, such as one
   already running when this ships, is loaded from the tables once.
3. **One door.** Pages call a `FightService`. It checks the caller's role with `CampaignAccess` in the page's own session,
   then asks the actor, with the caller's id and role in the message. Nothing else talks to the actors. The DM tracker
   moves to it for the running fight; the list of past fights stays on the repository.
4. **Database user.** Starting, adding and ending run as the DM (`RunAsUser`), so row-level security checks them again. The
   background sync runs in quiet system mode, which is what that mode is for. A change during the fight is therefore
   guarded by the C# role check alone. The journal tables have no row-level security: only the actors read them.
5. **Changes from outside.** Database functions take a hero out of a fight when it leaves the campaign. `LiveWorker` tells
   the table actor about `Party`, `Members` and `Deleted` before it tells the pages; the fight actor then removes fighters
   whose hero is gone, or stops if the campaign or fight is gone. The sync only updates or deletes rows, so it never brings
   a removed fighter back. Removed fighters are remembered in the state, so a restart does not bring them back either. The fight actor announces `Combat` itself, after the journal has the event.
6. **Masking is one pure function** from fight and viewer to a separate `PlayerFightView` type that has no field for a
   hidden value. Monster HP and AC are nullable and filled only with "show everything" on.
7. **States:** Unhurt at full HP, Hurt above half, Bloodied at half or less, Down at 0. A monster without a maximum HP
   shows no state.
8. **Names (owner):** the stat block's name unless the DM set a name for players. The field is also in the add step. Monsters
   from a built encounter can be added hidden, so their real names never show before the DM renames them. Players also
   see the fight's own name: a fight started by a hidden encounter is named "New fight" (a shown one keeps the theme),
   and the start field says players see the name.
   "Show everything" changes neither names nor hidden fighters.
9. **Hidden fighter's turn:** players see "The DM is acting". The turn list gives no position and no count.
10. **Player actions (owner).** Only on a fighter linked to a hero the caller owns, in the running fight, by a caller with
    the Player role. A Player's hit and heal are amounts added to the saved HP, as for the DM. Initiative can be set while
    it is empty or the first turn has not been passed; afterwards the DM changes it. "End my turn" names the fighter and
    the round, and does nothing if that turn is over.
11. **Viewers**, including people watching a public campaign, see what players see, without buttons.
12. **Player-style fighters without a hero** show real HP like heroes. Only the DM changes them.
13. **Failure.** A request that gets no answer in 5 seconds says "No answer yet. Check the fight before trying again."
    and reads the fight again, because the change may have gone through. Every changing message carries one deadline
    (the moment the caller gives up, from `TimeProvider`); the table and fight actors drop an expired one before deciding
    or writing, and again when it leaves a queue or stash, so a retry never counts twice. Reads and internal messages do not
    expire.
14. **A journal that fails to recover.** Only events that cannot be deserialized (unknown version, broken payload) send the
    fight back to its rows and clear the journal. Any other failure (connection, timeout, open circuit breaker) keeps the
    journal, answers the waiting request with a failure and recovers again on the next message. A final sync that fails
    loses nothing: the journal still holds the change.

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
- [The fight tables lag behind by about a second] → nothing else reads a running fight from them; ending waits for the sync.
- [The database is down for a moment] → a change that the journal cannot store is refused with an error, not half applied.
- [Event classes change in a later version] → fights are short-lived; events are plain versioned records, and a fight whose
  journal holds unreadable data falls back to the tables.
- [The app's login may not create tables] → a migration on the owner login makes the `akka` schema and lets the app's login
  create tables in that schema only.
- [Akka and its SQL persistence with .NET 11 and xunit v3 4.0.4] → `Akka.Hosting` 1.5.76 targets net6.0/netstandard2.0 and its test kit is built
  for xunit v3 3.2.2. Task 1.1 proves both before anything else; without the kit, tests start a real actor system.
- [Load] → one change costs one small journal insert, and rapid changes share one table write. Open pages cost no fight
  reads; each still reads its role.

## Migration Plan

Two additive migrations with defaults (Akka's schema, the fight fields): no name for players, not hidden, show everything off. A running fight keeps working.

## Open Questions

None.
