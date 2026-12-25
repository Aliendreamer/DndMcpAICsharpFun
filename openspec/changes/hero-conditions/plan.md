# Conditions, death saves and Simulate: implementation plan

**Goal:** conditions that count in rolls and outlive a fight, death saves in a fight, and a Simulate tab on the hero page.
**Spec:** the other files of this folder; they win over this plan. **Method:** subagent-driven on `main`, one task after the other.

## Global constraints

- Rules come from the Condition and death save entries of `books/canonical/phb14.json` and `phb24.json`; never a guessed effect.
- Effects are worked out when asked and never stored. Only `ConditionRules` knows them.
- Enums, no magic strings. Unknown or old stored JSON never breaks a read (a stored fight without the new fields must open).
- Nothing about a hidden fighter reaches a player: for a hidden hero the roll uses the stored state.
- Never log a fight's state, a roll or a condition.
- Tests: rule once at the lowest place; tables of values in one test inside an `AssertionScope`; no tests of wording or markup.
- A write announces after its commit (existing `CampaignWriter`). A saving button uses `UiAction`.

## Task 1: `ConditionRules` (pure)

Create `Features/Campaigns/State/ConditionRules.cs`, test `DndMcpAICsharpFun.Tests/Campaigns/ConditionRulesTests.cs` (put it beside the exhaustion tests).

```csharp
public sealed record ConditionsOnRoll(
    IReadOnlyList<Condition> Advantage, IReadOnlyList<Condition> Disadvantage, IReadOnlyList<Condition> Fails);
public static class ConditionRules
{
    IReadOnlySet<Condition> With(IEnumerable<Condition> marked, bool atZeroHp);   // Exhaustion dropped; 0 HP adds Unconscious; included ones added
    ConditionsOnRoll ForRoll(DndVersion edition, IReadOnlySet<Condition> on, RollPurposeKind kind, Ability? save);
    int Speed(IReadOnlySet<Condition> on, DndVersion edition, int speed);         // 0 or speed
    Condition? SpeedStopper(IReadOnlySet<Condition> on, DndVersion edition);      // the one to name
    IReadOnlyList<string> RollReminders(DndVersion edition, IReadOnlySet<Condition> on, RollPurposeKind kind);
    IReadOnlyList<string> AgainstReminders(DndVersion edition, IReadOnlySet<Condition> on);
}
```

| Condition | Own attacks | Checks (skill, ability, initiative) | Saves | Speed |
| --- | --- | --- | --- | --- |
| Poisoned | disadvantage | disadvantage | - | - |
| Blinded, Prone | disadvantage | - | - | - |
| Restrained | disadvantage | - | Dex disadvantage | 0 |
| Invisible | advantage | initiative advantage, 2024 only | - | - |
| Incapacitated | - | initiative disadvantage, 2024 only | - | - |
| Grappled | - | - | - | 0 |
| Stunned | - | - | Str, Dex fail | 0 in 2014 only |
| Paralyzed, Petrified, Unconscious | - | - | Str, Dex fail | 0 |

Included: Paralyzed, Petrified, Stunned, Unconscious bring Incapacitated; Unconscious brings Prone. A name appears in a list by the condition that does it
(an unconscious hero's attack names Prone only when Prone is marked, else Unconscious). DeathSave (task 4) takes no condition.
Reminders on rolls: Blinded (checks that need sight fail), Deafened (checks that need hearing fail), Frightened (disadvantage on attacks and checks while the
source is in sight), Grappled 2024 (attacks against others than the grappler have disadvantage). Against the hero: attack advantage for Blinded, Restrained,
Paralyzed, Petrified, Stunned, Unconscious; disadvantage for Invisible; Prone within 5 feet advantage, else disadvantage; Paralyzed and Unconscious: a hit within
5 feet is a critical hit.

## Task 2: database, conditions on the hero, into and out of a fight

- `HeroState.Conditions` (`List<Condition>`, jsonb of names, unknown names skipped when read, default `[]`); `Combatant.DeathSuccesses`, `DeathFailures` (int, 0..3
  check constraint, default 0), `DeathSaveRound` (int?).
- One migration `HeroConditions`: columns; trigger `HeroStates_conditions_guard` BEFORE INSERT OR UPDATE: when `Conditions` changes (insert: is not `[]`), allow
  `app_is_system()`, the Owner or a Co-DM (`app_campaign_role`) of the hero's campaign, or `pg_trigger_depth() > 1`; else raise 42501. Trigger on `Heroes` AFTER
  UPDATE OF `CampaignId`: SECURITY DEFINER, sets the hero's `Conditions` to `[]`. New `app_save_fight_hp(combatant bigint, hp integer, temp integer, conditions
  jsonb)` replacing the three-argument one: the newest body, plus at `hp <= 0` a fighter with `DeathSuccesses = 3` stays alive with 0 HP and keeps its conditions;
  a hero marked dead gets `[]`. Down restores the old function. Grants and revokes as the old one.
- `HeroStep.SetConditions(IReadOnlyList<Condition> Conditions)`: distinct, `Exhaustion` refused as `InvalidAmount`; refused `InFight` in a fight (extend the check of
  `ChangesHp`); `SaveAsync` and `Copy` carry the field; `HeroNow` gets `Conditions`.
- `TakeHeroHpAsync` puts the state's conditions on the fighter without a round count (typed maximum etc. unchanged).
- `EndFight` and `FightService.EndAsync` get `IReadOnlyDictionary<long, IReadOnlyList<Condition>>? keptConditions` (by fighter id); null: those without a round count.
  `CombatService.EndCombatAsync` passes them to `SaveFightHpAsync(combatant, hp, temp, conditions)`. Only conditions the fighter has at that moment are kept.
- A copied hero starts with none (check, it has a fresh row).
- Tests: DM may set, hero's owner may not (repository and raw SQL as `dnd_app`), refused in a fight and when dead; leaving a campaign clears; into and out of a
  fight; a stable hero at 0 stays alive, any other at 0 is dead.

## Task 3: death saves in the fight (`Features/Combat/Live`)

- `Fighter` + `int DeathSuccesses = 0, int DeathFailures = 0, int? DeathSaveRound = null`; load, `SyncFightAsync`, `ToDmFight` carry them. Stable = 3 successes.
- Only fighters with `HeroId` and `MaxHp > 0`. In `DecideAdjustHp`, with *past* = damage beyond temporary hit points:
  from above 0 to 0: failures 3 when what is left over is at least `MaxHp`, else 0; Prone marked when it is not; at 0 already and past > 0: stable first goes back to
  0/0, then +1 failure (3 when past is at least `MaxHp`), at most 3; ending above 0: 0/0 and `DeathSaveRound` null.
- `HpStep` also keeps the counts before and after and whether Prone was added; `DecideUndoHp` restores them and refuses `HpChanged` when the counts are not what
  the step left.
- Commands: `TakeDeathSave(FighterId)` (the DM, or the hero's player; `Invalid` unless at 0 HP, not stable, under 3 failures; `NotYourTurn` unless it is the
  fighter's turn and `DeathSaveRound != Round`; sets `DeathSaveRound = Round`); `CountDeathSave(FighterId, Face, Total)` (same callers; only while
  `DeathSaveRound == Round` or it was the round just left; face 20: 1 HP, 0/0; face 1: +2 failures; total 10 or more: +1 success, else +1 failure; third success
  sets 3/0); `SetDeathSaves(FighterId, Successes, Failures)` (DM only, 0..3 each, not both 3, at 0 HP).
- A hero with 3 failures is skipped like a monster at 0.
- `PlayerFighter` + `DeathSuccesses`, `DeathFailures`, `CanRollDeathSave`, for heroes only.
- `IFightHeroHp`'s `FightHp` + `Conditions`, so the hero page and cards show the fight's list.
- Tests on `FightRules` (tables), one actor test for a restart with counts, one that a stored fight without the fields opens.

## Task 4: rolls (`Features/Dice`)

- `RollPurposeKind.DeathSave`: Bless, Bane, aura, items' save bonus and exhaustion count as for a save; no ability, no proficiency. Not in `Choices`.
- `RollService.RollAsync`: for a hero's roll the marked conditions are those of its fighter (`GetFight`, fighter not hidden), else of `Hero.State`; 0 HP with a
  maximum above 0 counts as Unconscious. If the fight does not answer: no conditions, payload says so. Advantage sources (picked, conditions) against disadvantage
  sources (picked, conditions, 2014 exhaustion): both sides present gives Normal.
- Automatic failure (`Fails` not empty, one d20): no dice. `RollDice` gets `bool NoDice`; the actor logs the entry without faces and it can't be rerolled.
- `RollLogPayload` + `IReadOnlyList<Condition>? AdvantageFrom`, `DisadvantageFrom`, `FailsFrom`, `bool ConditionsUnknown`; `PayloadWithResult`, `DiceBoxRules.Summary`
  and `RollText` name them ("disadvantage: Poisoned", "fails: Paralyzed", "conditions unknown"). A reroll keeps what the first roll had. Old entries read as before.
- `RollDeathSaveAsync(campaignId, userId, fighterId, buffs)`: `TakeDeathSave`, then the roll (never rerollable; the DM's press rolls for that hero too), then
  `CountDeathSave` with the kept d20 and the total. `RollReply` carries the `PoolResult`. Not counted because the fight did not answer: outcome says so.
- `RollUnsavedAsync` gets `SimulatedHero? simulated` (`IReadOnlySet<Condition> Conditions, int Exhaustion`) used instead of the hero's own; `PreviewAsync(userId, request,
  edition, simulated)` returns `RollPreview(int? Bonus, RollMode Mode, ConditionsOnRoll Conditions, ExhaustionOnRoll? Exhaustion, IReadOnlyList<string> Reminders)`
  without rolling, for the caller's own hero only.
- Tests: poisoned attack at the table; both cancel; paralyzed Dex save rolls nothing; hidden hero uses the stored state; fight silent; death save once a turn;
  unsaved simulation leaves log and hero alone; someone else's hero refused.

## Task 5: Game table

- `HeroNowRows`: a "Conditions" row for everyone who reads the hero; the DM (`_rights.CanRunSessionPrep`, not dead, not in a fight) has "+ Condition" with the
  14 toggles; what attackers get, and speed 0, as muted text. `HeroNowModel.CanSetConditions`.
- `InitiativeTracker` and `PlayerFightPanel`: a hero at 0 HP shows successes and failures as marks with text for screen readers, "Stable", and a "Death save" button on
  its turn (player: own hero; DM: any). The DM's detail has the counts to correct and "+1 failure". Against-reminders in the open detail.
- End review: "stable, stays alive" instead of "will be marked dead" (`FightEndReview.WillDie`), and per hero the conditions left, ticked when without a round
  count; a live change of the list keeps the DM's ticks.
- `DiceBox` (table): the conditions line beside the exhaustion line, with reminders.

## Task 6: hero page, cards, Simulate, Encounter builder

- Hero card and page: condition chips; the speed on the sheet shows 0 with the condition's name (as exhaustion does today).
- `HeroPageModel.SimulateTab = "Simulate"`, after Level up, only for `Hero.UserId == userId` with a readable sheet (a dead hero too).
- `SimulatePanel.razor` with `SimulateModel` (no Blazor types): condition toggles, exhaustion 0 to 6, "As the hero is now", speed, the preview line, then `DiceBox` in
  `DiceBoxMode.Scratch` with one hero, without the hero field and rules field. Changing a choice never rolls. A live reload of the hero does not replace the choices.
- `Scratch.razor`: no dice, the encounter takes the width; `ScratchEditionMemory.Edition` goes if nothing uses it.

## Task 7: finish (coordinator)

CLAUDE.md and README, browser check, final review, full suite, archive.
