# Design

## Decisions

1. **Temporary HP in the fight.** A fighter linked to a hero takes the hero's temporary HP along when it joins. A hit takes them first. At the end both
   numbers are saved; the DM's review shows them.
2. **The concentration save uses the whole damage**, also the part temporary HP took.
3. **Old fights stay readable.** The new number is optional in the fight's journal, with zero when it is missing. It goes into `SyncFightAsync` too.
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

## Risks

- The fight's saved state changes. A test must restore a fight journaled before this change.
- The dice box shows one more modifier. It must be plain where each number comes from, or players will add exhaustion twice.
