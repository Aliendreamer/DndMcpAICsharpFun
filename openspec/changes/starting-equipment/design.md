# Design

## Context

A hero is always created at level 1 (`HeroCreationService`), in a campaign or as a practice hero, and is levelled up afterwards. Items are lines on the
sheet (`EquipmentLine`), coins are on `HeroStates`.

What was found (2026-12-25):

| Need | Where it is |
| --- | --- |
| 2014 packages with their choices, dice for gold | 5etools `class-*.json`, all 12 classes of the 2014 Player's Handbook; the dice are also printed in our book text |
| 2024 packages and gold | the same files, all 12 classes and all 16 backgrounds |
| 2014 background packages | 13 of 20; the other 7 are the custom background and variants of one of the 13 |
| Backgrounds of the setting books | nearly all; a few have none |
| Prices | on 258 of our 258 items, weapons and armour of phb14 and on 229 of 288 of phb24; 5etools has a price for all but a trinket and the Psychic Blade |

## Decisions

1. **One part of the page that is there already**, not a wizard of its own. It needs class and background, so it appears when both are picked. Changing the
   class or background drops what was chosen of it.
2. **What the amount depends on** is only edition, class and background. The level never matters here, because a hero starts at level 1.
3. **Dice on the server.** The 2014 gold is rolled once for a class while the page is open; picking the class again shows the same number. A reload can
   roll again: the DM and the player can change coins by hand anyway, so storing rolls of heroes that don't exist yet isn't worth a table.
4. **All coins can be spent**, also those that come with a package, as the books allow.
5. **The server decides.** The page sends what was chosen and the basket (item and number). `HeroCreationService` works out the money again from the
   books and refuses a basket that costs more, so an open page or a changed request can't overspend.
6. **`startingEquipment` in the book files**, like `itemWeights`: the class or background, its options, each with items (name, number), open picks ("any
   martial weapon"), and money or dice. Gathered once by a script from 5etools and checked by hand. "Rebuild rule tables" loads it; nothing is embedded.
7. **Prices** are read from the items' own entries (`fields.value`, in copper) by the equipment catalogue. The missing ones are added to the book files. An
   item without a price is not sold and not guessed.
8. **The shop sells** the ordinary items of the edition's core book. No magic items, no mounts, ships or vehicles, no trade goods and no coins.
9. **A pack is one line** ("Explorer's Pack"), as in the hero editor; its weight is known.
10. **Armour is put on**: the armour with the best armour class the hero is trained with, and a shield it is trained with, so the armour class is right
    at once.
11. **A pure class** (`StartingEquipmentRules`) works out options, money, cost and the resulting lines; the page and the service both ask it.

12. **Magic items are given, not bought.** 2014 has no fixed prices for them, and both editions hand them out by level. The Owner or a Co-DM gives one on the hero
    page; the books' table for higher levels is shown as a guide and decides nothing.
13. **A gift is one checked database function**: the DM may not write a player's sheet, so the function adds one line to the equipment of the newest version
    and saves that as a new version. Nothing else of the sheet can change that way. The fight lock holds for it too.
14. **The guide's table** is in the book files, one row for each band of levels; 2014 has a row for a low, a standard and a high magic campaign, and all
    three are shown because the app doesn't know which one a campaign is.

## Risks

- A package that names an item our books don't have: a test checks every name of every package against the catalogue of its edition.
- A background without a package: the page says that the books have none, and only the class's part is offered.

## Not part of this

- More gold for higher levels. Both editions print the same table (levels 5 to 10: 500 gp plus 1d10 × 25; 11 to 16: 5,000 plus 1d10 × 250; 17 to 20: 20,000
  plus 1d10 × 250) as a guide for the DM, who can already add coins on the hero page.
- Correcting anything else of a hero's sheet by the DM (roadmap 51).
- Buying and selling later in the campaign, treasure (roadmap 50).
