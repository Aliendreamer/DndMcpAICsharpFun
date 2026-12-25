# Magic items with charges

## Why

A Wand of Fireballs has 7 charges, gets some back at dawn and may crumble when the last one goes. Today the app only holds
its name, so players count on paper and the DM has to remember the d20.

## What Changes

- **A counter for each charged item** on the hero page's "Now" panel and the Game table's "Hero" tab, one for each copy, with
  spend and give back, also during a fight.
- **A long rest is the next dawn:** charges come back, with the server's dice. A dawn without a rest is entered by hand.
- **The last charge:** where the book asks for a d20 the app rolls it, says what the book says and marks the item. The
  player removes it.
- **The numbers come from the books:** a new list `itemCharges` in the book files, each entry with the book's sentences.
- **Giving an item away** takes its charges with it, and a secret item's counter stays secret.

Not part of it: casting the item's spell or changing rolls, items used "once per dawn" without charges, monsters' items, a
game clock, items whose number of charges the book does not print.

## Capabilities

### New Capabilities

- `item-charges`: counting the charges of a hero's magic items.

## Impact

- **Database:** a rule table `ItemCharges`, a column `HeroStates.ItemCharges`, a trigger on new sheet versions and a new
  version of `app_hero_hand_over_item`.
- **Books:** `itemCharges` in 10 book files (160 entries); "Rebuild rule tables" after deployment.
- **Code:** state rules, rests, the hand-over, the hero page and the Game table.
- **No change** to HTTP endpoints, the chat or the graphics card. Builds on `give-between-heroes`.
