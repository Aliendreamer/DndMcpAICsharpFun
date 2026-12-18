## Why

Only the Owner and Co-DMs can see a running fight. Players at the same table ask "whose turn is it?" and "how many hit
points do I have?", and the DM types every player's initiative and damage. This is part 2 of 3: live pages (done), the
players' live fight view (this change), then rolls that need the DM's OK.

## What Changes

- Players and viewers see the running fight live on the Game table: round, turn order, conditions, heroes' real HP, and
  monsters only as Unhurt, Hurt, Bloodied or Down.
- A player sets their own hero's initiative, hits or heals their own hero, and ends their own turn.
- The DM gets three controls: a name for players, hidden, and "show players everything" (monster HP and AC).
- The log entry written when a fight ends no longer holds monster numbers, real names the DM replaced, or hidden fighters.
- The fight runs through Akka.NET actors: one table actor per campaign, and a fight actor under it only while a fight runs.
  The DM's tracker uses the same actors. The fight actor is the live copy; the fight tables follow in the background, and
  Akka persistence restores the fight after a restart.

Not in this change: rolls the DM approves (part 3), asking a player for a check, players changing conditions or other
fighters, past fights for players, changing log entries already saved, several copies of the app, and Akka clustering
or Kafka.

## Capabilities

### New Capabilities

- `live-fight-view`: what players and viewers see of a running fight, what a player may do in it, and how changes are ordered.

### Modified Capabilities

- `combat-initiative-tracker`: fight rows stay closed to players, who now reach the fight through the masked view.
- `campaign-log-history`: the end-of-fight entry holds only what players may know.
- `game-table-page`: every role has a Fight area.

## Impact

- New packages `Akka.Hosting` and `Akka.Persistence.Sql.Hosting`, and the test kit in the test project (new to this repo;
  the chess project already uses them).
- Two additive migrations: a player name and a hidden flag on fighters, "show everything" and "first turn passed" flags on
  fights. Akka's
  journal and snapshot tables in the same Postgres, in their own schema. No new SQL functions and no change to the row-level security policies.
- `Features/Combat`, the Game table page, the DM tracker, a new player fight panel, `CLAUDE.md` and `README.md`.
- No HTTP endpoints and no MCP tools change.
