## Why

A new hero starts with nothing: every item and coin is added by hand afterwards, and nobody checks what a level 1 hero may own. The books say exactly
what a class and a background give, or how much gold there is to spend instead. The owner wants heroes to choose their starting equipment up to a
certain price.

## What Changes

- "New hero" gets an "Equipment" part, shown once class and background are picked: take the ready package, or take the gold and buy.
- 2014: the package is what the class and the background give, with the choices of the book ("a shield or any martial weapon"). The gold replaces both;
  the app rolls the class's dice (a Fighter 5d4 × 10 gp), nobody types it.
- 2024: the class and the background are chosen one by one, a package or its gold (a Fighter 155 gp, every background 50 gp).
- A shop with the ordinary items of the edition's core book and their prices. The basket can never cost more than the hero has. What is left becomes
  the hero's coins.
- The Owner and Co-DMs can give a hero of their campaign a magic item. The page shows what the books suggest for the hero's level; the DM decides.
- "Decide later" makes the hero without equipment, as today.
- The packages come from the book files, like weights and feature uses. No price or package is in code.

## Capabilities

### New Capabilities

- `starting-equipment`: what a new hero can take or buy, how much it may cost, and where the packages, dice and prices come from.

- `magic-item-gift`: the DM gives a hero a magic item, with the books' guide for its level.

### Modified Capabilities

- `practice-heroes`: creating a level 1 hero also saves its starting equipment and coins.

## Impact

The New hero page, `HeroCreationService`, the equipment catalogue (prices), a new list `startingEquipment` in the book files with its table and "Rebuild
rule tables", one migration, a "Give magic item" button on the hero page. No change of the chat, of searching or of saved heroes.
