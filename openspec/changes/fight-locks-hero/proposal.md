## Why

While a fight runs, a hero's sheet can still be changed on the hero page. The next roll reads the new sheet, so swapping an item or raising a
score in the middle of a fight changes the fight. The owner's rule: in a fight, nothing about a hero is changed from outside the fight.

## What Changes

- A hero that is a fighter in a running fight is locked: no new version of its sheet (edit, level-up, repair, a Bastion's item), no change of its
  coins, own counters or spell loadouts, and no deleting. This holds for everybody, the DM included.
- The lock starts when the hero joins the fight and ends with the fight, or when the DM takes the hero out of it. Nobody switches it.
- What a fight itself uses up (hit points, conditions, slots, Hit Dice, exhaustion, feature uses) is changed on the Game table only; the hero page
  shows it without buttons.
- The campaign's edition and the Encumbrance switch wait for the end of a fight too, because both change the heroes' rolls.
- Text typed in an editor that was open when the fight began stays; saving it works after the fight.

## Capabilities

### New Capabilities

- `fight-lock`: what of a hero and its campaign cannot be changed while a fight runs, and what the pages say about it.

### Modified Capabilities

- `hero-current-state`: during a fight the hero page shows the state without buttons.

## Impact

One migration (a guard on hero versions, loadouts and deleting a hero), `HeroRepository`, `HeroSpellLoadoutRepository`, `HeroStep`,
`CampaignRepository`, `BastionService`, the hero page and the Game table's Hero tab.
