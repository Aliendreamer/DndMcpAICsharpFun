# Hero Rests Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development to implement this plan
> task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** a short and a long rest on the hero page and for the whole party, by the 2014 or 2024 rules, shown before anything changes and kept in the
journal.

**Architecture:** `RestRules` is pure: sheet, state and edition in, new state and a list of gains out; the preview and the rest use the same call. An open
short rest is one JSON column on the hero's `HeroStates` row. `RestRepository` locks that row as `HeroStateRepository` does, rolls on the server and
writes the log entry in the same transaction.

**Tech Stack:** .NET 11, Blazor Server, EF Core + Npgsql, xunit v3, AwesomeAssertions, bUnit, Testcontainers.

**Spec:** `openspec/changes/hero-rests/` (proposal.md, design.md, specs/)

## Global Constraints

- Who rests a hero: who may change its state (`app_hero_state_writable`): the hero's owner, the Owner and Co-DMs; nobody in an archived campaign. A party rest:
  Owner and Co-DMs only. The database enforces both.
- A rest never adds a `HeroSnapshot`. Dice come only from `IRandomSource` on the server.
- Writes through `CampaignWriter`, announced once after the commit: `Party` with the hero id for each hero, and `Log` when an entry was written or changed. A practice
  hero has no log entry and no announcement. Buttons through `UiAction`.
- Nothing is guessed: a class without a known Hit Die is named and gives no dice to roll.
- No magic strings. Pages fit one screen at 1280x800 and 390x844; only inner lists scroll. No button under 32 px.
- Never log hit points, dice or names of heroes; ids are fine.

## Rulings on what the design left open

- **2014, half of the Hit Dice** counts every class level, also those whose die is unknown; only known dice come back.
- **Exhaustion 6** means dead: no rest, with that reason.
- **Constitution 0** is a score nobody filled in: modifier 0.
- **Rolling at full hit points** is refused ("already at full HP"), so no die is wasted.
- **Preview = result:** the long rest carries the `UpdatedAt` the page saw; when the hero changed since, nothing happens and the page shows the new preview
  ("This hero changed meanwhile. Look again.").
- **A party short rest's entry** is written when the DM calls it, with the names; each hero's result is added to the same entry when that hero finishes. A
  hero whose rest is cancelled stays in it by name. A hero's own short rest is written when it is finished.

## Review Focus

- Two presses on "Roll" for the last die → one roll, one die spent, the other is told none is left (task 2).
- The player finishes at the moment the DM presses "Finish for everyone" → the hero is rested once and stands once in the entry (task 2).
- A long rest while a short rest is open → the short rest is closed by it, its rolled hit points don't matter (task 1).
- The DM calls a short rest and one hero already has one open → it joins the party's entry and keeps what was rolled (task 2).
- A level is removed while a rest is open → no die above the new total, nothing negative (task 1).

---

### Task 1: Rules

**Files:**

- Create: `Features/Campaigns/Rests/RestRules.cs`, `Domain/OpenShortRest.cs`
- Modify: `HeroStateRules` (make `Copy`, the slot and Hit Dice helpers internal), `Domain/HeroState.cs`
- Test: `Campaign/RestRulesTests`

**Interfaces (produces):**

```csharp
// Domain. Null on the state = no open short rest.
public sealed record RolledHitDie(int Size, int Face, int Gained);
public sealed record OpenShortRest(DateTime StartedAt, IReadOnlyList<RolledHitDie> Rolls, long? LogEntryId);
// HeroState gains: OpenShortRest? ShortRest; DateTime? LastLongRestAt

public enum RestKind { Short, Long }
public enum RestRefusal { None, NoHitPoints, Dead, InFight, NotOpen, AlreadyOpen, NoDiceLeft, FullHp, WrongDice, Changed, NotAllowed }
public sealed record RestGains(int Hp, int TempHpLost, IReadOnlyList<SlotsLeft> Slots, int PactSlots, IReadOnlyDictionary<int, int> HitDice, int Exhaustion);
    // Slots: SlotLevel, Left = given back, Total; HitDice: size -> given back. bool Nothing.
public sealed record LongRestOptions(bool AteAndDrank = true, IReadOnlyDictionary<int, int>? HitDice = null);
public sealed record RestOutcome(HeroState Next, RestGains Gains, RestRefusal Refusal);

public static class RestRules
{
    RestRefusal CanStart(RestKind kind, HeroNow now, DndVersion edition);
    int HitDiceBack(CharacterSheet sheet, HeroState state, IReadOnlyDictionary<string, int?> hitDie, DndVersion edition); // how many come back in all
    RestOutcome Long(CharacterSheet, HeroState, IReadOnlyDictionary<string, int?>, DndVersion, LongRestOptions);
    (HeroState Next, RolledHitDie? Roll, RestRefusal) RollHitDie(CharacterSheet, HeroState, hitDie, DndVersion, int size, int face);
    RestOutcome FinishShort(CharacterSheet, HeroState, hitDie);   // Gains.Hp = what the rolls gave, HitDice empty
}
```

- [ ] **Step 1: failing tests**, one per cell of the design's table for each edition, and: every scenario of "Short rest" and "Long rest" in the spec; 2014
  multiclass with d10 and d6 spent gives the largest first, a choice of the same total is taken, any other total is `WrongDice`; level 1 gets its one die back;
  gain capped at the maximum (`Gained` is what really came); the five review-focus cases of this task; the input state is never changed.
- [ ] **Step 2: implement**, tests green. - [ ] **Step 3: commit** `feat(rests): the rules of short and long rests`.

### Task 2: Storage and service

**Files:**

- Create: `Features/Campaigns/Rests/RestRepository.cs`, `Features/Campaigns/Rests/RestLog.cs`, migration `HeroRests`
- Modify: `AppDbContext`, `Domain/CampaignLogEntry.cs` (`Rest`), `CampaignPermissions.CanAddLogEntry`, `CampaignLogTexts`, `SessionJournal` + `JournalKind.Rest`,
  `HeroStateRepository` (share the locked read-change-save; `HeroNowRead` gains the rest data below), `DatabaseExtensions`
- Test: `Campaign/RestRepositoryTests`, `Campaign/SessionJournalTests`, `CampaignLogTexts` tests, permission and policy matrix tests

**Migration:** `HeroStates` gains `ShortRest jsonb null`, `LastLongRestAt timestamptz null`. The insert policy of `CampaignLogEntries` lets a Player add a revealed
`Rest` entry as they may a `Roll`. A trigger on `Combatants` (after insert, or update of `HeroId`; `SECURITY DEFINER`, fixed `search_path`) sets `ShortRest` to null for
the hero of an active fight. `app_rest_log_add(hero bigint, entry bigint, line jsonb) returns boolean` (`SECURITY DEFINER`) adds or replaces that hero's line in a `Rest`
entry of the hero's own campaign, only when `app_hero_state_writable(hero)` and the entry already names the hero. `Down` restores all of it.

**Interfaces (produces):**

```csharp
public sealed record RestLogHero(long HeroId, string Name, RestLine? Gains);          // null: not finished (or cancelled)
public sealed record RestLogPayload(RestKind Kind, IReadOnlyList<RestLogHero> Heroes);
public sealed record HeroRestRead(OpenShortRest? Open, DateTime? LastLongRestAt, DateTime StateStamp, int HitDiceBack, DndVersion Edition,
    RestGains LongPreview, RestGains ShortPreview, RestRefusal LongRefusal, RestRefusal ShortRefusal);
public sealed record RestResult(HeroNow? Now, RestRefusal Refusal, RolledHitDie? Roll = null, RestGains? Gains = null);
public sealed record PartyRestResult(IReadOnlyList<long> Rested, IReadOnlyList<(long HeroId, string Name, RestRefusal Reason)> NotRested);

public sealed class RestRepository
{
    Task<HeroRestRead?> ReadAsync(long heroId, LongRestOptions options, CancellationToken ct);
    Task<RestResult> StartShortAsync(long heroId, ct);
    Task<RestResult> RollAsync(long heroId, int size, ct);
    Task<RestResult> FinishShortAsync(long heroId, ct);
    Task<RestResult> CancelShortAsync(long heroId, ct);
    Task<RestResult> LongAsync(long heroId, LongRestOptions options, DateTime seenStamp, ct);
    Task<PartyRestResult> PartyLongAsync(long campaignId, IReadOnlyList<long> heroIds, ct);
    Task<PartyRestResult> PartyShortAsync(long campaignId, IReadOnlyList<long> heroIds, ct);
    Task<PartyRestResult> FinishPartyShortAsync(long campaignId, ct);   // every open short rest of the campaign
}
```

A party call is one transaction: rows locked in the order of the hero ids, heroes of another campaign ignored, one entry. When nobody rests there is no entry.

Log text: title "Short rest" or "Long rest"; detail "Alda +9 HP, 2 warlock slots · Bren". Journal kind `Rest`.

- [ ] **Step 1: failing tests** as `dnd_app`: owner, DM, Co-DM may; another player, a viewer, a stranger and anyone in an archived campaign may not and nothing
  changes; the review-focus cases (parallel tasks with a gate, no delays); rest refused in a fight; adding a hero to a fight closes its rest and keeps the HP; one
  entry per rest, filed in the open session; party with one hero at 0 HP; a player's party call refused; `app_rest_log_add` with a foreign entry or a hero it doesn't name
  returns false; practice hero: no entry; look-only session throws `LookOnlyException`; the announcements, once each.
- [ ] **Step 2: implement**, tests green, migration up and down tested as the others are. - [ ] **Step 3: commit(s)** `feat(rests): …`.

### Task 3: The hero page

**Files:**

- Create: `CompanionUI/Components/RestPanel.razor`, `CompanionUI/Live/RestTexts.cs`
- Modify: `HeroNowPanel.razor`, `HeroPageModel`, `IHeroPageSource` and its fake, `wwwroot/app.css`
- Test: `Components/HeroPageModelRestTests`, `Components/RestPanelTests`

"Short rest" and "Long rest" at the end of the "Now" panel, for who may change it and not in a fight. A press opens the form in the panel; nothing changes yet.

- **Long:** the list of what comes back ("+23 HP", "2 level 1 slots", "3 Hit Dice (d10)", "1 level of exhaustion", "temporary HP end"), or "Nothing to give back."; 2014 and
  exhausted: tick box "Ate and drank", on; 2014 and spent dice of several sizes, more than come back: −/+ per size, "Choose 4 in all", the button locked until it fits;
  "Last long rest: 2026-12-23"; buttons "Take the long rest" and "Cancel".
- **Short:** as in the design's sketch: dice left, a "Roll a d10 +2" button per size, each roll as "rolled 7, +9 HP", what comes back on finishing, "Finish rest", "Cancel
  rest" with "Rolled HP stays". An open rest shows by itself after a reload and when the DM calls one.
- A refusal shows its sentence (`RestTexts.Refusal`). While a rest is open the panel's own buttons keep working.

- [ ] **Step 1: failing model and component tests** (hero changed under the page; another hero opened while a call runs; second press; viewer sees no buttons; the DM's
  call opens it live). - [ ] **Step 2: implement.** - [ ] **Step 3: commit** `feat(rests): short and long rest on the hero page`.

### Task 4: The party

**Files:**

- Create: `CompanionUI/Components/PartyRestCard.razor`
- Modify: `CampaignDetail.razor` (Party tab), `CampaignDetailModel`, `HeroCardHp` neighbours for the card line, `wwwroot/app.css`
- Test: `Components/PartyRestCardTests`, `Components/CampaignPageTests`

"Party rest" is a card beside "+ Add hero" for Owner and Co-DMs of a live campaign with heroes. Open: the heroes with tick boxes, all ticked; "Short rest", "Long rest", "Cancel". A
long rest asks once more ("Take a long rest with 4 heroes?"). Afterwards one line: "Rested: Alda, Bren. Not rested: Cole (0 HP)." While short rests are open the card says
whose, with "Finish for everyone". A hero card shows "Short rest open".

- [ ] **Step 1: failing tests** (roles, archived, live update, names of the refused, second press). - [ ] **Step 2: implement.**
- [ ] **Step 3: commit** `feat(rests): the DM calls a rest for the party`.

### Task 5: Finish (coordinator)

- [ ] One review of the whole change by a fresh reviewer; fixes.
- [ ] Full suite, app rebuilt, browser check at 1280x800 and 390x844 with temporary heroes of both editions, a party rest and the journal; temporary items deleted.
- [ ] CLAUDE.md, README, archive, resume notes.
