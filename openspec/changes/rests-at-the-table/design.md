# Design

## Decisions

1. **Temporary HP in the fight.** A fighter linked to a hero takes the hero's temporary HP along when it joins. A hit takes them first. At the end both
   numbers are saved; the DM's review shows them.
2. **The concentration save uses the whole damage**, also the part temporary HP took.
3. **Old fights stay readable.** The new number is optional in the fight's journal, with zero when it is missing. It goes into `SyncFightAsync` too.
   Such a fight does not know the maximum its heroes joined with, so exhaustion doesn't change it there (once, at the update).
4. **Players see temporary HP of heroes** under the same rule as hit points. It is added to `PlayerFightView` on purpose; monsters have none.
5. **"My hero"** writes to the hero's current state, not to the fight, so it works with and without one. A player sees their own heroes, a DM the one they
   pick.
6. **Exhaustion**, from the condition's text in both editions:

   | | 2014 | 2024 |
   | --- | --- | --- |
   | Ability checks (skills and initiative too) | disadvantage from level 1 | minus 2 per level |
   | Attack rolls and saving throws | disadvantage from level 3 | minus 2 per level |
   | Speed | half from level 2, 0 from level 5 | 5 feet less per level |
   | Hit point maximum | half from level 4 | unchanged |
   | Level 6 | death | death |

   The dice box adds it by itself and names it next to the result. Damage rolls don't change. Advantage and this disadvantage cancel out.
7. **Level 6** shows "dies at exhaustion 6" and changes nothing else: what happens is the DM's decision.
8. **The condition list keeps its "Exhaustion" tag** for monsters and fighters without a hero. For a hero's fighter the level comes from the current state,
   and setting the tag asks for a level.
9. **Initiative already rolled** doesn't change when exhaustion changes later.

10. **Gaining temporary HP in a fight** (found while planning: the hero page refuses it during one). The DM gives it to a hero's fighter under "More", a
    player to their own fighter. The larger number counts, they never add up. Monsters have none.
11. **A 2014 maximum follows into the running fight.** When exhaustion reaches or leaves level 4 while the hero fights, the fighter's maximum changes with it. It is worked
    out from the maximum the hero joined with (`HeroMaxHp` on the fighter), never from the sheet, so a sheet edited during the fight stays out of it
    (only the DM sets a fighter's maximum); once the DM typed one, exhaustion no longer changes it.
    The stored current hit points are only read at most at the maximum, as for every lower maximum today; a long rest fills to the maximum it leaves behind.
12. **Only a roll with exactly one d20 is a check, attack or save.** Other pools and free rolls are left alone, and the picker says before the roll what
    exhaustion will do.
13. **Place.** A third tool tab "Hero" between Dice and Log, for the Owner, Co-DMs and Players. "Party rest" is on it for the DM while no fight runs.

## Risks

- The fight's saved state changes. A test must restore a fight journaled before this change.
- The dice box shows one more modifier. It must be plain where each number comes from, or players will add exhaustion twice.
