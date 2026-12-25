# What a hero carries

## Why

A hero's equipment is a plain list of names. The app knows the weight of most things, but it doesn't know how many of each a hero has, adds nothing up, and never says when it is
too much. Coins are nowhere.

Owner, 2026-12-24 and 2026-12-25: "weight for equipment and thing we dont handle it"; show the carried weight and the limit and slow the hero down when over it; the 2014 variant
"Encumbrance" is a choice per campaign; coins count; a thing without a known weight is named, never guessed; a "not carried" mark; look for more information on magic items first.

## What Changes

- Each piece of equipment gets a quantity, a "not carried" mark and, if the owner of the hero wants, a weight typed by hand.
- A hero has coins (copper, silver, electrum, gold, platinum). They are changed while playing, without a new version of the hero.
- The hero page shows the weight of each line, the total and the limit. Things without a known weight are named beside the total.
- Over the limit the hero's speed is at most 5 feet, in both editions. The page says why.
- A 2014 campaign can use the variant "Encumbrance": slower from 5 times Strength; from 10 times Strength slower still, with disadvantage on rolls with Strength, Dexterity or Constitution.
- Weights that our books don't state come from a list in the book files. Each entry names its source.

## Capabilities

### New Capabilities

- `carried-weight`: quantities, coins, weights and their sources, the limit, and what being over it does.

### Modified Capabilities

- `practice-heroes`: an exported hero carries quantities, marks and coins; older files are still accepted; a copy keeps the coins.

## Impact

- `CharacterSheet.Equipment` changes from names to lines (old saved heroes and old files are still read); everything that reads it: weapons, attunement, level-up, Bastion crafting,
  the equipment picker, the hero page.
- Database: coins on `HeroStates`, one switch on `Campaigns`, a table for the weight list. The list lives in `books/canonical` and is loaded by "Rebuild rule tables".
- Speed and rolls: the hero page, the Game table's Hero tab, `RollService`, the Simulate tab.
- README (credit for the Foundry data), CLAUDE.md. No chat tool, no graphics card, nothing embedded again.
