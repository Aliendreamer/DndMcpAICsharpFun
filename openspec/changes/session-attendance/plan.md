# Session attendance: implementation plan

**Goal:** the app knows who joined tonight's session and with which heroes, shows them at the Game table, and fights take those heroes.

**Spec:** `proposal.md`, `design.md`, `specs/` in this folder. The spec decides; this plan names the files.

## Global constraints

- `net11.0`, warnings are errors, no magic strings (enums), new `.cs` files without a final newline.
- Database text is written only by `SECURITY DEFINER` functions; `dnd_app` gets `SELECT` on the two tables and `EXECUTE` on the functions.
- Every change is announced after its commit through `CampaignWriter`; buttons that save use `UiAction`; reloads start only from the component callback.
- Never log names. Pages fit one screen; at 390 px nothing scrolls sideways except the avatar line itself.
- Tests: one per rule at the lowest place that has it; tables of values as one test; no tests for wording or CSS; never wait for a fixed time.
- Run only the affected test classes. The coordinator runs the full suite, rebuilds the app and commits.

## Review focus

- A public watcher has the role `Viewer` in `app_campaign_role`: they must not read who plays.
- A player asks for a hero that is not theirs, or in another campaign: refused, nothing written.
- Two tabs of one user: closing one keeps the dot green.
- A join while a fight starts: the hero is in the fight exactly once.
- A hero the DM removed from the fight does not return when another player joins.

## Task 1: Attendance in the database and its repository

**Files:** `Domain/SessionAttendance.cs` (entities `CampaignSessionPlayer`, `CampaignSessionHero`, enum `AttendanceState { Joined, NotToday, Left, TakenOut }`),
`Infrastructure/Persistence/AppDbContext.cs`, a migration `SessionAttendance`, `Features/Campaigns/Sessions/AttendanceRepository.cs`,
`Features/Campaigns/Sessions/SessionRepository.cs` (`RunAsync`), `Features/Live/CampaignPart.cs` (`Attendance`), the service registration next to
`SessionRepository`. Tests: `DndMcpAICsharpFun.Tests/Campaign/AttendanceRepositoryTests.cs`.

**Tables:** `CampaignSessionPlayers` (`SessionId`, `UserId` key; `CampaignId`; `State` as text, 16; `UpdatedAt`) and `CampaignSessionHeroes` (`SessionId`,
`HeroId` key; `CampaignId`; `AddedAt`). Foreign keys (`CampaignId`, `SessionId`) to `CampaignSessions` like `CampaignSessionEncounters`, all cascading.
Forced row-level security; reading needs system mode, admin, the campaign's owner or an accepted row in `CampaignMembers`.

**Functions:**

- `app_session_taking(cid)`: the id of the open session that is not forgotten (`app_session_activity`, 12 hours), or null; only for who may see the
  campaign.
- `app_session_answer(cid, sid, joins, heroes bigint[])`, `app_session_set_player(cid, sid, uid, is_in)`, `app_session_set_hero(cid, sid, hid, is_in)`:
  return text parsed to `AttendanceResult { Saved, SessionGone, TakenOut, NotAllowed }`. Not in an archived campaign.
- Joining takes `pg_advisory_xact_lock(7006, user)` and sets the user's `Joined` rows in open sessions of other campaigns to `Left`. The function returns
  or records which campaigns changed, so that each of them is announced.
- `set_player` in: `Joined`, with the heroes chosen before, or all their heroes of the campaign when none was. `set_hero` in: puts the owner in too,
  with that hero.
- Triggers: a hero that changes campaign or owner leaves `CampaignSessionHeroes`; a member who goes or becomes a Viewer leaves both.

**Interfaces produced:**

```csharp
public sealed record AttendingHero(long HeroId, string Name, bool InSession);
public sealed record AttendingPerson(long UserId, string Name, CampaignRole Role, AttendanceState? State, IReadOnlyList<AttendingHero> Heroes);
public sealed record Attendance(SessionView Session, IReadOnlyList<AttendingPerson> People);

public sealed class AttendanceRepository
{
    Task<Attendance?> ReadAsync(long campaignId, CancellationToken ct);            // null: no session that takes anyone, or not allowed
    Task<AttendanceResult> JoinAsync(long campaignId, long sessionId, IReadOnlyCollection<long> heroIds, CancellationToken ct);
    Task<AttendanceResult> NotTodayAsync(long campaignId, long sessionId, CancellationToken ct);
    Task<AttendanceResult> SetPlayerAsync(long campaignId, long sessionId, long userId, bool inSession, CancellationToken ct);
    Task<AttendanceResult> SetHeroAsync(long campaignId, long sessionId, long heroId, bool inSession, CancellationToken ct);
    Task<IReadOnlySet<long>?> HeroIdsAsync(long campaignId, CancellationToken ct); // null: no session, so all heroes
}
```

`People` are the Owner, Co-DMs and Players, DMs first, then by name; no Viewers. `SessionRepository.RunAsync` puts the caller and their heroes in, also
when it continues a session; a DM who is `Joined` already keeps their heroes as they are.

**Tests:** who may read and write (Owner, Co-DM, Player, Viewer, public watcher, admin, archived) as one table; someone else's hero refused; taken out
can't rejoin, put in can; joining B leaves A and announces both; next session starts empty; forgotten session; hero moved, member removed, role changed to
Viewer; run by the DM, twice.

## Task 2: Who is online

**Files:** `Features/Live/LiveConnections.cs`, `Features/Live/CampaignPresence.cs` (new), `Features/Live/LiveHub.cs`, `Features/Live/LiveWorker.cs`,
`LiveServiceCollectionExtensions.cs`. Tests: `DndMcpAICsharpFun.Tests/Live/CampaignPresenceTests.cs`.

**Interfaces produced:** `CampaignPresence.Online(long campaignId)` returns `IReadOnlySet<long>` of user ids, without connections that have a `View`;
`Arrived(campaignId, userId)` and `Gone(campaignId, userId)` called by the hub. `Arrived` announces `Attendance` when the user was not shown as online;
`Gone` waits `CampaignPresence.Grace` (5 seconds, on `TimeProvider`) and announces only when no connection of that user listens to the campaign any more.

**Tests:** with a fake clock: reload within the wait announces nothing; gone after it announces once; two tabs; a "View as" connection counts for nothing.

## Task 3: Fights

**Files:** `Features/Combat/CombatService.cs`, `Features/Combat/Live/FightMessages.cs` (`AddSessionHeroes(CampaignId, HeroIds)`, an `ITableMessage` that no page
sends), `FightActor.cs`, `TableActor.cs`, `Features/Combat/Live/FightLateHeroes.cs` (`IFightLateHeroes.AddAsync(campaignId, heroIds)`, like
`FightHeroMax`: never throws), `AttendanceRepository` and `SessionRepository` (call it after a save that put heroes in), `Extensions/AkkaExtensions.cs`.
Tests: `DndMcpAICsharpFun.Tests/Combat/Live/FightAttendanceTests.cs`.

- `StartEncounterAsync` and `DraftPartyAsync` keep only the heroes of `HeroIdsAsync` when it is not null.
- `AddSessionHeroes` adds those of `HeroIds` that are still in the session and not in the fight. It checks no caller; it reads and writes as the campaign's
  owner. Without a running fight it does nothing and starts no actor for a fight.

**Tests:** 3 of 4 heroes; no session takes all; nobody joined starts with monsters only; late hero joins with its current hit points; twice is once; a
removed hero stays away when another joins; after a restart of the actors.

## Task 4: Pages

**Files:** `CompanionUI/Components/JoinSession.razor` (new, on `CampaignDetail` under the head and on `CampaignTable`), `CompanionUI/Components/AttendanceBar.razor`
(new, on `CampaignTable` in `table-head`), `CompanionUI/Live/AttendanceRules.cs` (pure: letter, colour index, dot, what to offer), `CompanionUI/Live/LiveReloadPlans.cs`,
`EncounterStartList.razor` (names who join), `PartyRestCard.razor` with `TableHeroPanel.razor` and `CampaignDetail.razor` (first ticks), `wwwroot/app.css`.
Tests: `DndMcpAICsharpFun.Tests/Live/AttendanceRulesTests.cs`, `DndMcpAICsharpFun.Tests/Components/AttendanceComponentsTests.cs`, a case in `PartyRestCardTests`.

- `JoinSession`: a Player without an answer is asked; "Not today" leaves one small "Join" button; taken out shows the sentence without a button; joined
  shows nothing on the campaign page. With one hero the button names it; with several there are tick boxes, all ticked; with none it says "Join".
- `AttendanceBar`: avatar, dot with a text, name, heroes in the session. Pressing a person opens "Take out" or "Put in" and one switch per hero, for the
  Owner and Co-DMs only. In look-only mode nothing is offered.
- `CampaignPart.Attendance` reads the attendance again on both pages and the start list's names; it never touches typed text or the rest card's ticks.
- An open question keeps its ticks over a live reload.

**Tests:** the rules as tables; a player joins with one of two heroes; a refused join (taken out meanwhile) says so; only DMs get the switches; a public
watcher sees nothing; the rest card's first ticks.

## Task 5: Finish (coordinator)

Full suite once, app rebuilt, browser check at 1280 and 390 px with a temporary campaign, tell the owner, commit; `CLAUDE.md`, main specs by archiving,
roadmap 53.
