## Context

A fighter copies AC, initiative and maximum HP when it joins, but every roll reads the hero's newest sheet. Hit points and conditions already wait
for the fight through `HeroStep.WaitsForFight`, asked while the hero's state row is held, and joining a fight takes that row too.

## Decisions

- **The database refuses.** A trigger on `HeroSnapshots` and `HeroSpellLoadouts` (insert and update; delete of a loadout) and on deleting a hero
  raises 42501 with the constraint name `Hero_in_fight` when the hero is a fighter of an active fight. It holds the hero's state row first, so a
  save and a fight that starts at the same moment come one after the other. System mode and cascades pass.
- **Coins and own counters** use the check that hit points already have (`WaitsForFight`): the state row also carries what the fight uses up, so a
  trigger on the whole row would be wrong.
- **One text, one exception.** `HeroInFightException` carries the sentence; the pages show it, and typed edits stay.
- **The hero page is outside, the Game table inside.** `HeroNowModel` knows which one it is; the steps are the same.

Alternative left out: freezing a copy of the sheet for the fight. It would let edits through and make two truths of one hero.

## Risks

- A hero cannot get a new item in the middle of a fight. That is the rule; attacks with everything on the sheet still work.
- A member who leaves the campaign, or is taken out, still goes at once with their hero, as today: nobody is held in a campaign by a fight.
