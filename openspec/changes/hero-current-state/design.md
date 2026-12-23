# Design

## Decisions

1. **One row per hero, `HeroStates`**: current HP, temporary HP, used slots (levels 1 to 9), used warlock slots, spent Hit Dice per die size, exhaustion
   (0 to 6). It is made with the hero. *Why not in the sheet:* each save of a sheet is a new version, so an evening of play would bury the real ones.
2. **The sheet says how much there is, the state how much is used.** Maximums are never stored in the state. When a sheet change lowers a maximum, the
   state is read as "at most the maximum".
3. **Changes are steps, not whole rows.** "Spend one level 3 slot" locks the hero's row, applies one pure rule that checks the limit, and saves. Two people
   pressing at once both count, and nobody overwrites the other. The rests reuse the same rules.
4. **Warlock slots** are worked out from the class levels (`MulticlassSpellcasting.WarlockPact`) and taken out of the common `SpellSlots` array when shown.
   The array itself stays, so level-up and saved heroes don't change. Slots added by hand count as normal slots.
5. **Hit Dice** come from the classes: Fighter 3 / Wizard 2 has 3d10 and 2d6. A class whose die the books don't give shows "Hit Die unknown" and can't be
   spent; nothing is guessed.
6. **Damage and healing**: damage takes temporary HP first. New temporary HP replaces the old only if it is higher. Healing never passes the maximum.
7. **Who changes it**: the hero's owner, and the Owner and Co-DMs of the hero's live campaign for every hero in it. *Why DMs too:* they already set every
   hero's HP at the end of a fight, and a party rest needs it. Everyone who can read the hero's sheet can read the state.
8. **During a fight the hero is in**, the fight holds the hit points. The panel then shows them locked, with a link to the Game table. Slots, Hit Dice
   and exhaustion stay usable. The numbers shown are the fight's own, read through `FightService.HeroHpAsync` (`IFightHeroHp`), which hides from players
   what their view of the fight hides. *Why:* the owner's rule (2026-12-23) that the hero page in the campaign has to be correct; the row follows only at
   the end of the fight.
9. **A new maximum**: a hero that had all its hit points keeps all of them when a practice hero's maximum changes, or when it had no maximum before.
   Otherwise the current hit points stay. **Old versions** keep the hit points they were saved with, but show only the maximum. A new version still writes the current HP, so older exports
   keep their format.
10. **Export and import** carry the state in new, optional fields. A file without them starts with its own current HP and nothing else spent.
11. Writes go through `CampaignWriter` and announce `CampaignPart.Party`. Buttons use `UiAction`.

## The panel

```text
Now                                             [Damage] [Heal]
HP 21 / 44   Temp 5                         Exhaustion 0 [-][+]
Slots    1 ●●●○   2 ●●○   3 ○○
Warlock  3 ●○
Hit Dice d10 4 of 5
```

A full dot is a slot that is left. Pressing it spends one; pressing an empty one gives it back.

## Risks

- Every place that reads the sheet's current HP must read the state instead (hero cards, campaign page, fight start, level-up). A test over the source
  keeps new reads out.
- Going back to an older app version would show the HP of the last saved version.
