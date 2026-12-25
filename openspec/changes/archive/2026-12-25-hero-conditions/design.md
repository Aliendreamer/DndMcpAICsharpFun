# Design: conditions, death saves and Simulate

## Context

`Condition` (15 values) and `ConditionTimer` live on a fighter and have no effect. `ExhaustionRules` already shows the pattern for effects: pure, worked out when
asked, never stored. `HeroStates` holds what a hero has used up; its owner may write it, so conditions there need a stricter check. `RollService` makes every
roll on the server. The rules come from the Condition and death save entries of the 2014 and 2024 Player's Handbooks in `books/canonical`.

## Decisions

1. **One place for the effects.** `ConditionRules` (`Features/Campaigns/State`, pure) says for an edition, a set of conditions and a roll: advantage,
   disadvantage, automatic failure, and the names behind it; also speed and the reminders. Rolls, pages and Simulate ask the same functions.
2. **Where they are kept.** `HeroStates.Conditions` (JSON list) outside a fight; the fighter in a fight. While a fight runs the hero page shows the fight's list,
   and the DM changes it only there, as with hit points. Exhaustion stays a level and is never in the list.
3. **Only the DMs write.** Setting conditions is one `HeroStep` through `HeroStateRepository` (row lock, refused in a fight and for a dead hero, announced as
   the other steps). A trigger on `HeroStates` refuses a change of the column by anyone but the campaign's Owner and Co-DMs, because the hero's owner may write
   the rest of the row.
4. **Conditions belong to the campaign.** A hero that leaves its campaign, and a copy, starts without them.
5. **Rolls.** The server reads the conditions at the moment of the roll, from the fight when the hero is in one. Advantage and disadvantage from any source
   (picked, condition, exhaustion) cancel to one d20, however many there are. Only a roll with exactly one d20 takes them, as with exhaustion. If the fight does
   not answer, the roll is made without conditions and says "conditions unknown".
6. **Automatic failure.** A Strength or Dexterity save that fails by rule rolls no dice. The entry says "fails: Paralyzed".
7. **What contains what.** Paralyzed, Petrified, Stunned and Unconscious include Incapacitated; Unconscious also Prone. A hero at 0 hit points counts as
   Unconscious without being marked, so healing ends it by itself. Falling to 0 in a fight marks Prone, which stays after healing.
8. **Reminders, not guesses.** Shown beside the hero and the roll: Blinded and Deafened (checks that need the sense fail), Frightened (disadvantage while the
   source is in sight), Grappled 2024 (disadvantage against others than the grappler), Charmed, and what attackers get against the hero. For Frightened and
   Grappled the player presses Disadvantage themselves.
9. **Death saves.** Two counts on the fighter. The roll is a new purpose in `RollService`, a saving throw without an ability, so Bless, Bane, an aura, a Cloak of
   Protection and exhaustion count. The fight takes at most one per hero and round, on the hero's turn, from its player or a DM. `FightRules` applies it. The DM
   can correct both counts at any time. Undo of a hit takes back what the hit did to them.
10. **Damage at 0.** One failure by the app; the page can't know a critical hit, so the DM has "+1 failure". Damage left over that reaches the maximum kills at
    once: three failures.
11. **End of the fight.** `app_save_fight_hp` reads the success count from the fighter's row: at 0 hit points with three successes the hero stays as it is. Any
    other hero at 0 is marked dead, as now. The review's ticks for conditions are on for those without a round count, off for the others. A kept one loses its
    count.
12. **Players see it.** Conditions are visible already. The death save counts are added to `PlayerFightView` on purpose, for heroes only.
13. **Simulate.** `RollUnsavedAsync` takes the chosen conditions, exhaustion level and mode in place of the hero's own. It is the only call that does; a table
    roll never takes conditions from a page. The tab is for the hero's owner. The dice box's off-table mode is reused with the hero fixed.

## Risks

- A stored fight of an older version has no counts: new fields have defaults, so it stays readable. A test reads such a fight.
- The result of a death save is rolled before the fight takes it. If the fight does not answer, the roll stays in the history and the page says that it was not
  counted; the DM can set the count.
- Two pages at once: a player and the DM both press "Death save". The fight takes the first one and refuses the second before any dice are rolled.

## Not in this change

Conditions of monsters change no rolls (the DM's rolls name no monster). Conditions with an end time outside fights. Conditions set by spells by themselves.
