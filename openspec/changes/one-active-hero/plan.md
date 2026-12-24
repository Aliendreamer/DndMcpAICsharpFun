# One active hero: implementation plan

**Goal:** each person has at most one active hero in a campaign; the DM allows a change and marks heroes dead or alive.
**Spec:** `openspec/changes/one-active-hero` (proposal, design, specs). The spec wins over this plan.
**How:** subagent-driven on `main`, tasks in order, one implementer at a time. No task leaves a red build.

## Global constraints

- Serena for every edit of a tracked file, literal mode, `git diff` before each commit. Never `git stash`, never push. New `.cs` files end without a newline.
- No magic strings: `HeroStanding { Active, Former, Dead }`, `HeroPlace { Free, Taken, NeedsYes, AfterFight, None }`, `HeroChangeResult { Changed, Asked,
  NotAllowed, InFight, EditionMismatch, Gone }`; database texts are the enum names, parsed once.
- Writes go through `CampaignWriter`, announce `CampaignPart.Party` once after the commit (the pages' plan for `Party` reads attendance again too).
- Buttons that save use `UiAction`; rules are in models or pure classes, not in markup. Users see plain words.
- Tests: the rule at its lowest place, value tables in one test, never wording or CSS. Run only affected classes; the full suite runs once at the end.

## Review focus

1. A dead or former hero turning up in a fight, rest, roll, aura or encounter budget.
2. A player getting round the DM: take out or delete and add again, a direct database write, a second tab, a copy.
3. A fight that starts at the moment a hero changes.
4. A page left open while the DM allows, refuses or marks dead.
5. Existing campaigns after the migration: every hero still there, one active per person.

---

### Task 1: Database and repository

**Files:** `Domain/HeroStanding.cs`, `Domain/HeroRequest.cs`, `Domain/Hero.cs` (`HeroStanding Standing`, default Active), `Domain/CampaignMember.cs`
(`bool HeroNeedsYes`), `AppDbContext`, one migration `OneActiveHero`, new `Features/Campaigns/HeroPlaceRepository.cs`, `HeroRepository`, `HeroStateRepository`,
`Features/Campaigns/Rests`, `Features/Combat/CombatRepository.cs` (`StartWithFightersAsync`). Tests: new `Campaign/HeroPlaceRepositoryTests.cs`, `RlsPolicyMatrixTests`,
`Combat/CombatServiceEndTests`, `Combat/Live/*`.

**Tables.** `Heroes.Standing varchar(16) not null default 'Active'`; unique index `UX_Heroes_OneActive` on (CampaignId, UserId) where Standing = 'Active' and CampaignId is
not null. Before the index: where a person has several in a campaign, the one with the newest snapshot (then highest id) stays Active, the others become Former.
`HeroRequests`: key (CampaignId, UserId), HeroId (FK, cascade), State `Open`/`Refused`, CreatedAt; FK (CampaignId, UserId) to `CampaignMembers`, cascade. `dnd_app` may
SELECT only: own row, or Owner/Co-DM of the campaign. FORCE RLS, same pattern as `SessionAttendance`.

**Lock.** `pg_advisory_xact_lock(7007, cid::integer)` is taken by every function below and by a BEFORE INSERT trigger on `Combats`. `StartWithFightersAsync` reads the standing of its hero
fighters again after the `Combats` row is inserted and leaves out heroes that are not active any more.

**Functions** (`SECURITY DEFINER`, same grants pattern; "DM" = Owner or Co-DM; all refuse an archived campaign and a caller without a user):

- `app_hero_place(cid) → text` for the caller: `None` (may not bring a hero), `Taken` (has an active one), `AfterFight` (running fight and a dead hero of theirs is in the
  campaign), `NeedsYes` (Player with `HeroNeedsYes`), else `Free`.
- `app_hero_change(cid, hid) → text`: the caller's own hero, a practice hero of the campaign's edition or their own Former hero in this campaign. `InFight` while the campaign has an
  active fight and the place is `Taken` or `AfterFight`. For a DM, or when the place is `Free`: makes it active now → `Changed`. Otherwise upserts the request as `Open` → `Asked`.
- `app_hero_request_cancel(cid) → boolean`: deletes the caller's own row, open or refused.
- `app_hero_request_answer(cid, uid, allow) → text`, DM only: refuse → State `Refused`, returns `Changed`; allow → `InFight` keeps the request; hero no longer usable → delete the row,
  `Gone`; else make it active, delete the row, `Changed`.
- `app_hero_requests(cid)` → for DMs the open requests: user id, hero id, name, created, and of the newest sheet only `Classes` and the level.
- `app_hero_mark(hid, alive) → text`, DM only, refused during a running fight of the campaign (`InFight`). Dead: any hero that is not dead; Standing Dead, open short rest
  closed, temporary hit points 0, `HeroNeedsYes` false when it was the active one. Alive: hit points at least 1, exhaustion at most 5, Active when the player has no active hero, else Former.
- `app_hero_activate(hid) → text`, DM only: a Former hero whose player has no active hero.
- internal `app_hero_put_active(cid, hid)`: the active hero becomes Former, `hid` gets the campaign, PracticeEdition null and Standing Active, `HeroNeedsYes` false, the request goes.
- `app_save_fight_hp`: as today, and with 0 hit points Standing Dead and `HeroNeedsYes` false in the same call.
- `app_return_hero`: refuses a Dead hero; when it was Active sets `HeroNeedsYes`. `app_release_hero`: Standing back to Active with the release.
  `app_release_member_core`: also deletes the member's request.

**Triggers on `Heroes`.** BEFORE INSERT/UPDATE for writes that are neither definer nor system: a changed Standing is refused (42501); coming into a campaign (insert or update)
needs `app_hero_place` = Free and Standing Active, else `ERRCODE unique_violation, CONSTRAINT UX_Heroes_OneActive`, so the writer reports a `Conflict`. AFTER DELETE of an active hero by its
player: `HeroNeedsYes`. AFTER INSERT/UPDATE when a hero is now active in a campaign and its owner is `Joined` in the session that takes people: insert its `CampaignSessionHeroes` row.

**Attendance functions.** `app_session_add_all_heroes`, `app_session_answer`, `app_session_set_hero`, `app_session_set_player` count and accept active heroes only. Rows of heroes that
died or were replaced stay.

**State of a dead hero.** `app_hero_state_writable` is false for Dead (DM and player); `HeroStateRepository.StepAsync` and the rests answer with a refusal `Dead`, text "This hero is dead. The DM can mark
it alive." Saving a sheet of a dead hero keeps working and leaves the hit points.

**C#.** `HeroPlaceRepository(IDbContextFactory<AppDbContext>, ILiveAnnouncer?)`: `PlaceAsync(cid)`, `ChangeAsync(cid, hid)`, `CancelAsync(cid)`, `AnswerAsync(cid, userId, allow)`,
`RequestsAsync(cid)` → `HeroRequestView(UserId, HeroId, Name, CreatedAt, Classes, Level)`, `OwnRequestAsync(cid)` → own row with the hero's name, `MarkAsync(cid, hid, alive)`,
`ActivateAsync(cid, hid)`. `MoveResult.PlaceTaken` and `HeroCopyRefusal.PlaceTaken` for the conflict. `HeroRepository.GetPartyAsync(cid, userId)`: active heroes only.

**Tests.** One table: role × action × result. Place: first hero, taken, died, taken out, deleted, DM after taking out, dead during a fight. Two brings at once → one. Direct
update of Standing as `dnd_app` refused. Allow: practice hero, former hero, hero gone, during a fight, session row for the new one and kept for the old. Mark: active,
former, raised with and without another active hero, exhaustion 6. Fight end: 0 and 1, after a restart of the actor. Migration: two heroes of one person.
Tests that put two heroes of one user in a campaign are changed to a second user (or a former hero), not weakened.

### Task 2: Everything that means "the party"

**Files:** callers of `GetByCampaignAsync`: `AuraPanel`, `DiceBox`, `EncounterStartList`, `PartyRestCard`, `CombatService` (`AddSessionHeroesAsync`, `PartyAsync`), `RollService` (both),
`EncounterDesignService`, `PartyService` → `GetPartyAsync`. `TableHeroPanel` keeps all but Former. `AttendanceRepository.ReadAsync` and `HeroIdsAsync`, `RestRepository` (party read, party
rest, finish), `HeroStateAccess.ExtraDieAsync`, hero counts in `CampaignRepository` → active only. `EndCombatAsync` and `CampaignDetail` keep all. `JoinSession.razor` joins with the active hero
without a choice.
**Tests.** Per consumer in its own test class: one active, one former, one dead → only the active one. A source guard test: `GetByCampaignAsync` of `HeroRepository` is called only in the
places named here. Attendance: a hero that died in the session and is raised is back in it.

### Task 3: Pages

**Files:** `CampaignDetail.razor`, `CampaignDetailModel` (`ICampaignDetailSource` gains the place methods), a new component `PartyTab.razor` with its own model for the tab, `HeroDetail.razor`, `HeroPageModel`,
`IHeroPageSource`, `TableHeroPanel.razor`, `HeroCreate.razor`, `HeroCopyForm`, `HeroMovePicker`, `InitiativeTracker.razor`, `FightEndReview`, `Heroes` list, `app.css`.

- Party tab: active hero cards; own card area shows "+ Add hero" for `Free` and `Change hero` for `Taken` and `NeedsYes` (DMs: `Taken`), a line for `AfterFight`. The picker lists practice heroes of the edition and own living
  former heroes, plus "Create a new hero". After asking: "Waiting for the DM: Borin" with "Cancel"; after a refusal "The DM did not allow Borin" with "OK".
- DMs see each open request above the cards: "player wants to change to Borin, Fighter 3" with "Allow" and "Refuse".
- "Former heroes" below, only when there are any: cards with the sign "Former" or "Dead"; DMs get "Play again" on a former hero whose player has no active one.
- Hero page and Game table "Hero" tab, DMs: "Mark dead" with a question first, "Mark alive" on a dead hero; disabled with a reason during a fight. The sign beside the name. A dead hero's
  "Now" panel and rests show the reason instead of buttons.
- `HeroCreate` with `?campaign=`: `Free` moves the hero in as today, otherwise it is saved as a practice hero and `ChangeAsync` asks; the page then opens the campaign's Party tab.
- Copy and "Move to campaign": campaigns without a free place are listed disabled with the reason.
- End review: below each hero whose approved hit points are 0 "will be marked dead", following the typed number.

**Tests.** Party tab model: role × place → what is offered; requests seen by DMs only; a live reload keeps an open picker. Hero page model: who may mark, during a fight, dead panel. Create: free, asked, place taken
meanwhile. End review: 0 → 1 → 0.

### Task 4: Finish

CLAUDE.md (one paragraph with the rules), README, `openspec validate`, format check, rebuild, browser check at 1280 and 390 px with a temporary campaign, tell the owner, full suite, commit, archive.
