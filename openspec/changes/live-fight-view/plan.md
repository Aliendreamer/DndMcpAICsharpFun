# Live Fight View Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Players and viewers follow the running fight live, players run their own hero in it, and the DM's secrets stay secret.

**Architecture:** One `TablesActor` routes to a `TableActor` per campaign, which starts a persistent `FightActor` while a
fight runs. The fight actor holds an immutable `FightState`, stores each change in Akka's SQL journal, and syncs the fight
tables in the background. Pages talk only to `FightService`; players get a `PlayerFightView` made by one pure function.

**Tech Stack:** .NET 11, Blazor Server, EF Core/Npgsql, `Akka.Hosting` 1.5.76, `Akka.Persistence.Sql.Hosting` 1.5.73, xunit v3, Testcontainers.

**Spec:** `openspec/changes/live-fight-view/design.md` and `openspec/changes/live-fight-view/specs/`

## Global Constraints

- Work on `main`; one commit per task; stage files by name, never `Config/`, `.claude/` or `git add -A`.
- Code reads and edits go through Serena. Package versions go only in `Directory.Packages.props`. Zero warnings.
- No new SQL functions, no changed row-level security policy, no HTTP or MCP change, no polling.
- No Akka cluster, remoting, sharding or Kafka. One copy of the app.
- Idle stop 30 minutes; snapshot every 100 events; table sync within about 1 second; request timeout 5 seconds.
- Time through the injected `TimeProvider`, except Akka's own timers. No magic strings: enums and constants.
- Never log an event, a command or a view: they hold secrets. Log ids only.
- A write announces `CampaignPart.Combat` after it is stored. Pages never replace text being typed.
- Database tests run on `PostgresFixture` as `dnd_app`; Docker must be running.

## Review Focus

1. Monsters added from a built encounter show their real names before the DM can rename them → they can be added hidden (Task 6).
2. A hero leaves the campaign in the middle of its own turn → the turn moves on, no error (Task 4).
3. A player types a huge or negative amount → refused or clamped, never an overflow or a hit turned into a heal (Task 2).
4. The DM removes a fighter and the app restarts before the sync → the fighter does not come back (Task 4).
5. A Player is made a Viewer with the page open → the buttons go away and a late press is refused (Tasks 5 and 7).

## Files

| File | Responsibility |
| --- | --- |
| `Features/Combat/Live/FightState.cs` | `Fighter`, `FightState`, `FightChanged` (the one stored event), `Apply` |
| `Features/Combat/Live/FightCommands.cs` | Commands, `FightCaller`, `FightRefusal` |
| `Features/Combat/Live/FightRules.cs` | Pure: state + caller + command → change or refusal |
| `Features/Combat/Live/PlayerFightView.cs` | View types and the masking function |
| `Features/Combat/Live/TablesActor.cs`, `TableActor.cs`, `FightActor.cs` | Routing, lifecycle, journal, sync |
| `Features/Combat/Live/FightSerializer.cs` | JSON, manifests `fight-changed-v1` and `fight-state-v1` |
| `Features/Combat/Live/FightService.cs` | The one door for pages |
| `Extensions/AkkaExtensions.cs` | Actor system and persistence registration |
| `CompanionUI/Components/PlayerFightPanel.razor` | Player and viewer panel |

---

### Task 1: Akka runs in the app

**Files:** Create `Extensions/AkkaExtensions.cs`, a migration `AddAkkaSchema`; modify `Directory.Packages.props`,
`DndMcpAICsharpFun.csproj`, the test csproj, `Program.cs`; test `DndMcpAICsharpFun.Tests/Combat/Live/AkkaStartupTests.cs`.

**Produces:** `IServiceCollection AddDndAkka(this IServiceCollection services)`; constants `AkkaExtensions.SystemName = "dnd"`, `PersistenceSchema = "akka"`.

- [ ] **Step 1:** Add the packages (and `Akka.Hosting.TestKit` 1.5.76 to the tests) and build. If the kit clashes with
  xunit v3 4.0.4, drop it and start a real `IHost` in tests. If Akka or its persistence does not run on .NET 11: STOP, report to the owner.
- [ ] **Step 2:** Failing tests: `Persistent_actor_recovers_after_the_host_restarts` (a test actor stores "a", "b" as `dnd_app`;
  a second host with the same database reads both) and `Host_stops_within_ten_seconds`.
- [ ] **Step 3:** Migration, on the owner login: `CREATE SCHEMA IF NOT EXISTS akka; GRANT USAGE, CREATE ON SCHEMA akka TO dnd_app;`.
  `Down` drops the schema with its tables. Akka's `autoInitialize` then makes the tables as `dnd_app`.
- [ ] **Step 4:** `AddDndAkka`: `AddAkka` with `WithSqlPersistence` (PostgreSQL provider, the app login's connection string, schema
  `akka`, auto-initialize on) and Akka logging through `ILoggerFactory` at Warning. Call it in `Program.cs`. Migrations already run before `app.Run`.
- [ ] **Step 5:** Tests pass; `DbRoleGuard` tests still pass; full build has 0 warnings. Commit `feat(fight): Akka.NET with its own schema`.

### Task 2: Fight rules without actors

**Files:** Create `FightState.cs`, `FightCommands.cs`, `FightRules.cs`; modify `CombatantOrder.cs`; test `Tests/Combat/Live/FightRulesTests.cs`.

**Produces:**

```csharp
public sealed record Fighter(long Id, long? HeroId, long? HeroOwnerId, string Name, string? PlayerName, bool Hidden, bool IsPlayer,
    int? InitiativeRoll, int InitiativeModifier, int MaxHp, int CurrentHp, int? Ac, IReadOnlyList<ConditionTimer> Conditions, int AddedOrder);
public sealed record FightState(long CombatId, long CampaignId, string Name, DndVersion Edition, int Round, long? CurrentTurnId,
    bool FirstTurnPassed, bool ShowAll, IReadOnlyList<Fighter> Fighters, IReadOnlySet<long> RemovedIds);
// Results, not intents: null means unchanged. One command stores at most one event.
public sealed record FightTurn(int Round, long? CurrentTurnId, bool FirstTurnPassed);
public sealed record FightChanged(IReadOnlyList<Fighter>? Set, IReadOnlyList<long>? Removed, FightTurn? Turn, bool? ShowAll);
public sealed record FightCaller(long UserId, CampaignRole? Role);
public enum FightRefusal { None, NoFight, NotAllowed, NotYourTurn, Invalid }
public abstract record FightCommand;   // SetInitiative(FighterId, int? Roll), AdjustHp(FighterId, int Delta), SetMaxHp(FighterId, int MaxHp),
    // ToggleCondition(FighterId, Condition), SetConditionRounds(FighterId, Condition, int? Rounds), RemoveFighter(FighterId),
    // MoveFighter(FighterId, bool Up), NextTurn(), EndMyTurn(FighterId, int Round),
    // SetPlayerName(FighterId, string? Name), SetHidden(FighterId, bool Hidden), SetShowAll(bool On)
public static class FightRules {
    public static (FightRefusal Refusal, FightChanged? Change) Decide(FightState state, FightCaller caller, FightCommand command);
    public static FightState Apply(FightState state, FightChanged change);
    public static long? CurrentId(FightState state);   // the tracked fighter, or the top of the order before the first pass
}
```

`CombatantOrder.Sort` and `AreTied` get `Fighter` overloads sharing one comparison with the `Combatant` ones.
`FirstTurnPassed` is also a column (Task 4); for a fight loaded from older rows it is true when round > 1 or a current turn is set.

- [ ] **Step 1:** Port every behavior test of the writes in `CombatRepositoryCombatantTests`, `CombatRepositoryFieldWriteTests` and
  `CombatRepositoryLifecycleTests` (turn wrap, timer ticks, remove on own turn, ties, HP limits, max HP) to `Decide`/`Apply`.
- [ ] **Step 2:** New failing tests: `Player_changes_only_their_own_heros_fighter` (monster, other hero, hero-less fighter →
  `NotAllowed`), `Viewer_and_no_role_change_nothing`, `Player_may_send_only_initiative_hp_and_end_turn`,
  `Player_sets_initiative_while_empty_or_before_the_first_pass` (later and already set → `NotAllowed`),
  `End_my_turn_twice_passes_once` (second → `NotYourTurn`), `End_my_turn_of_an_earlier_round_is_refused`,
  `Huge_amounts_clamp` (`int.MinValue` → 0 HP, `int.MaxValue` → max HP), `Blank_player_name_clears_it`, `Player_name_over_100_characters_is_Invalid`,
  `A_command_that_changes_nothing_returns_no_change`.
- [ ] **Step 3:** Implement; add HP in `long`. All pass. Commit `feat(fight): fight rules as pure functions`.

### Task 3: What players may see

**Files:** Create `PlayerFightView.cs`; test `Tests/Combat/Live/PlayerFightViewTests.cs`.

**Produces:**

```csharp
public enum HealthState { Unhurt, Hurt, Bloodied, Down }
public sealed record PlayerFighter(long Id, string Name, bool IsMine, bool IsPlayer, bool IsCurrent, int? Initiative, int? CurrentHp, int? MaxHp,
    int? Ac, HealthState? State, IReadOnlyList<ConditionTimer> Conditions, bool CanSetInitiative, bool CanChangeHp, bool CanEndTurn);
public sealed record PlayerFightView(string FightName, int Round, bool DmIsActing, IReadOnlyList<PlayerFighter> Fighters);
public static class PlayerFightViews { public static PlayerFightView For(FightState state, FightCaller caller); }
```

- [ ] **Step 1:** Failing tests: `Monster_states` (20/20 Unhurt, 19 and 11 Hurt, 10 Bloodied, 1 Bloodied, 0 Down, max 0 → null state),
  `Monster_numbers_are_null_until_show_all`, `Show_all_keeps_hidden_fighters_and_player_names`, `Hidden_fighter_is_absent_and_its_turn_says_dm_is_acting`,
  `Heroes_and_heroless_players_show_hp`, `Player_name_also_masks_a_player_style_fighter`, `Only_my_fighter_has_actions`, `Viewer_has_no_actions`,
  `No_secret_in_the_serialized_view` (serialize to JSON; assert real name, HP 137, AC 23 and the hidden name are not in it).
- [ ] **Step 2:** Implement, sharing the "may this caller do this" checks with `FightRules`. Pass. Commit `feat(fight): the view players get`.

### Task 4: Actors, journal and background sync

**Files:** Create `TablesActor.cs`, `TableActor.cs`, `FightActor.cs`, `FightSerializer.cs`; migration `FightPlayerFields`; modify `Combat.cs`,
`Combatant.cs`, `AppDbContext.cs`, `CombatRepository.cs`, `CombatService.cs`, `AkkaExtensions.cs`, `LiveWorker.cs`; test
`Tests/Combat/Live/FightActorTests.cs`, `FightRecoveryTests.cs`.

**Consumes:** Tasks 1 to 3. **Produces:**

```csharp
// every message names its campaign; TablesActor routes on it
public interface ITableMessage { long CampaignId { get; } }
public sealed record GetFight(long CampaignId) : ITableMessage;                              // → FightReply
public sealed record ChangeFight(long CampaignId, FightCaller Caller, FightCommand Command) : ITableMessage;   // → FightReply
public sealed record StartFight(long CampaignId, FightCaller Caller, string Name, DndVersion Edition) : ITableMessage; // → FightReply
public sealed record AddParty(long CampaignId, FightCaller Caller) : ITableMessage;          // → FightReply
public sealed record AddMonsters(long CampaignId, FightCaller Caller, IReadOnlyList<MonsterRef> Monsters, bool RollHp, bool Hidden) : ITableMessage;
public sealed record AddFighter(long CampaignId, FightCaller Caller, string Name, int MaxHp, bool IsPlayer, string? PlayerName, bool Hidden) : ITableMessage;
public sealed record EndFight(long CampaignId, FightCaller Caller, IReadOnlyDictionary<long, int> ApprovedHp) : ITableMessage; // → FightEnded
public sealed record CampaignRowsChanged(long CampaignId) : ITableMessage;                   // no reply
public sealed record FightReply(FightRefusal Refusal, FightState? State);
public sealed record FightEnded(FightRefusal Refusal, IReadOnlyList<string> NotSaved);
// CombatRepository
public Task SyncFightAsync(FightState state, IReadOnlyCollection<long> dirtyIds, CancellationToken ct);
public Task<FightState?> LoadFightAsync(long combatId, CancellationToken ct);
public Task<long?> FindActiveIdAsync(long campaignId, CancellationToken ct);
```

Rules the signatures do not show:

- Migration columns: `Combatants.PlayerName` text null (max 100), `Combatants.Hidden` bool default false, `Combats.ShowAllToPlayers` bool default
  false, `Combats.FirstTurnPassed` bool default false (set true for running fights with round > 1 or a current turn).
- `FightActor` is a persistent actor with id `fight-{combatId}`. Order for a change: decide → persist → apply → reply → announce → mark dirty.
- **Sync:** a 500 ms single timer starts with the first dirty change. One transaction updates the dirty fighters, deletes `RemovedIds`, and updates the fight
  row, with `ExecuteUpdate`/`ExecuteDelete` only, inside `EnterSystemMode("fight-sync", quiet: true)`. On failure it stays dirty and retries after 5 seconds.
- **Reconcile:** finish the sync, then compare with the rows: fighters without a row are removed (the turn moves on as in `RemoveFighter`); rows not in
  the state and not in `RemovedIds` are added. It runs after recovery, after every add, and on `CampaignRowsChanged`. After recovery everything is dirty.
- Adding calls `CombatService` in a fresh service scope under `RunAsUser(caller)`, then reconciles. Adds go into the same mailbox, so never interleave.
- Ending: finish the sync (failure → the end fails and the fight goes on), run `CombatService.EndCombatAsync` as the caller, delete journal and snapshots, stop.
- `TableActor` finds the running fight once, then tracks it through start and end. It watches its child and recreates it on the next message. Idle 30
  minutes: it stops its child after a final sync, then itself.
- A journal that cannot be read: log the fight id at Error, delete it, start from the rows.
- `LiveWorker` sends `CampaignRowsChanged` for `Party`, `Members` and `Deleted` before its hub send. `LiveTestHost` gets a no-op version.
- `CombatRepository` keeps its single-field writes for now: the tracker uses them until Task 6, which removes them.

- [ ] **Step 1:** Failing `FightActorTests`: `Changes_from_two_senders_both_count` (hit 5 and heal 3 at once, 20 times), `Rows_follow_within_two_seconds`,
  `Ending_right_after_a_hit_saves_the_hit`, `A_failed_sync_is_retried`, `Adding_the_party_shows_the_heroes_once`, `A_player_cannot_start_add_or_end`,
  `A_hero_that_leaves_on_its_turn_is_gone_and_the_turn_moves_on`, `Reads_do_not_touch_the_fight_tables` (count commands with an interceptor over 50 reads),
  `A_deleted_campaign_answers_NoFight`, `The_change_announces_after_it_is_stored`.
- [ ] **Step 2:** Failing `FightRecoveryTests`: `Restart_keeps_every_confirmed_change` (stop before the sync ran), `A_removed_fighter_stays_removed_after_restart`,
  `A_fight_without_a_journal_loads_from_its_rows`, `An_unreadable_journal_falls_back_to_the_rows`, `The_journal_is_empty_after_the_fight_ends`.
- [ ] **Step 3:** Implement. Have `PostgresFixture.ResetAsync` clear the `akka` tables too. Pass. Commit `feat(fight): table and fight actors`.

### Task 5: FightService, the one door

**Files:** Create `FightService.cs`; modify `ServiceCollectionExtensions.AddCombat`, `Features/Campaigns/CampaignLogPayloads.cs`, `CombatService.cs`; test `Tests/Combat/Live/FightServiceTests.cs`, `CombatLogPayloadTests.cs`.

**Produces** (singleton; user id is always the session user's):

```csharp
public sealed record DmFight(Combat Combat, IReadOnlyList<Combatant> Combatants);   // fresh copies, safe for the page to hold
public Task<DmFight?> GetForDmAsync(long campaignId, long userId);
public Task<PlayerFightView?> GetForPlayerAsync(long campaignId, long userId);
public Task<FightRefusal> SendAsync(long campaignId, long userId, FightCommand command);
public Task<FightRefusal> StartAsync(long campaignId, long userId, string name, DndVersion edition);
public Task<FightRefusal> AddPartyAsync(long campaignId, long userId);
public Task<FightRefusal> AddMonstersAsync(long campaignId, long userId, IReadOnlyList<MonsterRef> monsters, bool rollHp, bool hidden);
public Task<FightRefusal> AddFighterAsync(long campaignId, long userId, string name, int maxHp, bool isPlayer, string? playerName, bool hidden);
public Task<FightEnded> EndAsync(long campaignId, long userId, IReadOnlyDictionary<long, int> approvedHp);
```

- [ ] **Step 1:** Failing tests over `CampaignAccessWorld.Coordinates()`: DM view only for Owner and Co-DM; player view for everyone who can see a live campaign;
  nothing for a stranger on a private one; nothing and no change in an archived one. Also `A_player_made_viewer_is_refused_at_once`, `No_answer_in_five_seconds_throws_TimeoutException`.
- [ ] **Step 2:** Failing log tests: `Ended_fight_log_uses_player_names_without_monster_hp_or_hidden_fighters`, `An_old_log_entry_still_reads`.
  `CombatCombatantLog.CurrentHp` and `MaxHp` become `int?`.
- [ ] **Step 3:** Implement: `CampaignAccess.ForAsync` on every call, then the 5-second ask. Pass. Commit `feat(fight): FightService and a log without secrets`.

### Task 6: The DM's tracker

**Files:** Modify `InitiativeTracker.razor`, `EncounterPanel.razor`, `CampaignTable.razor`, `wwwroot/app.css`; test the existing `FightTrackerRulesTests` and `FightEndReviewChangeTests`, plus bUnit-free rule tests for anything moved out of the page.

- [ ] **Step 1:** Move every running-fight call to `FightService`. `GetHistoryAsync` stays. `_gate`, `_reads`, `_typingNumber` and the end review work as before. Any refusal shows `WriteFailedText`, except `NoFight` (just reload).
- [ ] **Step 2:** Controls: under "⋯" a text field "Name for players" and a button "Hide from players" / "Show to players"; a "Hidden" tag and the player name under the real name
  in the row; in the fight head a checkbox "Show players everything"; in "+ Someone else" the same name field and a "Hidden" checkbox; in the encounter panel a checkbox "Add hidden from players".
- [ ] **Step 3:** Remove from `CombatRepository` the single-field writes nothing calls any more, with the tests Task 2 ported; `StartAsync`, `AddCombatantAsync`,
  `EndAsync`, `DeleteAsync` and the reads stay.
- [ ] **Step 4:** The name field counts as typing for the live gate; add that test. Full suite green. Commit `feat(fight): the DM decides what players see`.

### Task 7: The players' panel

**Files:** Create `PlayerFightPanel.razor`; modify `CampaignTable.razor`, `CampaignDetailModel.cs` (`CampaignTableModel`), `wwwroot/app.css`; test `CampaignDetailPageTests`, `LiveReloadPlanTests`.

- [ ] **Step 1:** Failing tests: tabs are Player `Fight, Dice, Log`, Viewer `Fight, Log`, archived `Log`. `ShowFight` keeps its meaning (the DM tracker); new `ShowPlayerFight` is true for
  anyone else who can see a live campaign. Both follow a role change.
- [ ] **Step 2:** Panel as sketched in `design.md`: round and name, order, "▸" on the current fighter, HP or state, conditions with rounds, and "No fight running." without a fight. On my own fighter: initiative
  field, amount with Hit and Heal, "End my turn". "The DM is acting" when `DmIsActing`. `@key` by fighter id.
- [ ] **Step 3:** Live: reload on `TablePlan.Tracker` through `LiveReloadGate` and `LatestRead`, held while a number is being typed. A refusal shows one plain line and reloads.
- [ ] **Step 4:** The page itself never scrolls; only the fighter list does. No sideways scroll at 390 px. Commit `feat(fight): players follow the fight live`.

### Task 8: Finish

- [ ] **Step 1:** Full suite, `node --test DndMcpAICsharpFun.Tests/Live/Js/`, 0 warnings.
- [ ] **Step 2:** `CLAUDE.md` and `README.md`: the actors, the journal schema, the sync, "running-fight changes go through `FightService` only", and masking in C#. `pnpm lint:md` reports 0 errors.
- [ ] **Step 3:** Rebuild the app container. Live check with DM, two players and a viewer in separate browsers: each scenario in `specs/live-fight-view/spec.md`, a container restart
  mid-fight, and 390 px. Look at the server's responses for a hidden fighter's name. Remove the accounts. Tick `tasks.md`. Commit.
