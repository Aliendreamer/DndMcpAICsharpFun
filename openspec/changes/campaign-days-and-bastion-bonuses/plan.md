# Plan

Read `design.md` first; its names are binding, and so are the contracts below. Tests: only those named here, at the lowest
place.

## Contracts (first commit of task 1; tasks 2 and 3 start from it)

```csharp
// Domain/Boon.cs
/// Key: the bonus of the book list; a hero has each key at most once. Level: the giver's level when it was given.
public sealed record Boon(string Key, int FromDay, int? UntilDay, int? UsesLeft, int Level, IReadOnlyList<string> Picks);

// Domain/StructuredFacts.cs
public sealed class BastionBonusRow { long Id; string SourceBook; string Key; string Facility; string Name; string When;
    string? Option; int? Days; int? Uses; string EffectJson; string Text; }   // unique (SourceBook, Key)

// Domain/Entities: the list `bastionBonuses` of a book file
public sealed record CanonicalBastionBonus(string EntityId, string Key, string Name, BonusWhen When, string? Option,
    int? Days, int? Uses, BonusEffect Effect, bool OddRollOnly, bool BackOnLongRest, IReadOnlyList<string> Sentences);
public enum BonusWhen { LongRest, ShortRest, Order, Stay }
public enum BonusEffectKind { Spell, TempHp, Saves, Skill, Slot, Text }
public sealed record BonusEffect(BonusEffectKind Kind, string? Spell = null, int? PerLevel = null, bool OnlyInBastion = false,
    bool GiversLevel = false, int? MaxSlotLevel = null, int? Count = null, IReadOnlyList<string>? From = null);
```

- `HeroState.Boons` (`List<Boon>`, jsonb, default `[]`), `Campaign.Day` (default 1), `CampaignSession.FirstDay` / `LastDay`
  (nullable), `Bastion.LastTurnDay` (default 1), `CampaignLogKind.Day`, the table `BastionBonuses`: one migration, with
  `app_campaign_move_day` (`SECURITY DEFINER`, like the functions that are there).
- `Stay` is a benefit for spending the days of a turn in the facility (Meditation Chamber). `BackOnLongRest`: a used one stays
  in the list with 0 uses, so it can't be had again, until a long rest removes it (Sacristy, Workshop). Several entries with
  the same facility and option are a choice of one (Training Area, Observatory). `OddRollOnly`: the server rolls a die, and
  an even number gives nothing.

## Task 1: the day (`.wt/days`)

**Step 1:** the contracts, own commit. **Step 2:** `CampaignDayRepository.MoveAsync(campaignId, expectedDay, days)`; the
session's days in `RunAsync` and `EndAsync(campaignId, sessionId, daysPassed, expectedDay)` in one transaction; past sessions
stay without days. **Step 3:** the day in the head of the campaign page and the Game table, for DMs with "+1 day" and "Change
day"; "Days that passed" in both "End session" questions; the "+1 day" button in the result of a party's long rest; "Day 12" or
"Days 12 to 15" in the journal; the log entry's text.

**Tests:** who may move it and an archived campaign (row-level security, one table); a stale day; never below 1; ending with
days is all or nothing; the journal's text.

## Task 2: the book's bonuses and their rules (`.wt/boons`)

**Step 1:** go through all special facilities of `dmg24` and write the list with quoted sentences. **Step 2:** loader checks,
projector, "Rebuild rule tables", the cached source `BastionBonusBook`, as `itemCharges` does it. **Step 3:** `BoonRules`
(`Features/Campaigns/State`, pure): `Active(state, book, day)`, `AfterRest(...)`, `Give(...)`, `Use(...)`, `ForSave(...)`,
`ForSkill(...)`. **Step 4:** `RestRules` takes "rested in the Bastion" and the active boons, for the preview and the rest alike;
`HeroStep.UseBoon` / `DropBoon`; `RollService` asks `BoonRules`; boons cleared when a hero leaves its campaign and not copied
with it.

**Tests:** the quotes stand in the book (as `ItemChargeBookTests`); one table for `BoonRules` with each effect, the end by day,
a day set back, a Charm that is still held; one rest with a Charm and temporary hit points; who may use and drop one; one roll
with advantage.

## Task 3: turns that are due (`.wt/due`, from the contracts)

`BastionDue.Of(day, lastTurnDay, turnDays)` (pure): how many are due and the day of the next. `SaveTurnAsync` checks it for the
Bastion's owner and moves `LastTurnDay` by `TurnDays`; `SetCampaignAsync` sets it to the campaign's day. "N turns due" or "next
turn on day N" on the Bastions tab, the Turns tab and, for its owner and the DMs, one line on the Game table.

**Tests:** one table for `BastionDue`; the owner is refused early, a Co-DM is not; joining a campaign.

## Task 4: orders and pages (after 1 to 3)

Who gets an order's bonus, its picks and the roll, in the turn's transaction. The tick on the rest and per hero on the party
rest. The list on the hero page and the Hero tab (`HeroNowModel`): name, facility, days left, uses, "Use", and for DMs "Take
away". Help page and `CLAUDE.md`.

**Tests:** the turn and the boon are saved together or not at all; the tick is shown only when a rest gives something.

## Task 5

One review by the strongest model for rights, data loss and rules; fix; deploy; one look.
