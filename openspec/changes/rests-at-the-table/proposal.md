# Proposal

## Why

Slots, uses and temporary hit points are spent in a fight, on the Game table, and exhaustion changes what is rolled there. With only the hero page, players
would have to switch pages on every turn. Last of the four changes; needs the other three.

## What Changes

- **"My hero" on the Game table**: slots, counters and Hit Dice in small, spent with one press during a fight.
- **Temporary hit points in the fight**: damage takes them first.
- **Exhaustion counts**: in the dice box, in the speed shown and, for 2014, in the hit point maximum.
- **"Party rest" on the Game table**, outside a fight.

Out of scope: choosing a spell to spend its slot, features that act by themselves, temporary hit points and exhaustion for monsters, the new look of the
fight area.

## Capabilities

### Modified Capabilities

- `live-fight-view`: temporary hit points; a player spends from the table.
- `table-dice-box`: exhaustion in rolls.
- `hero-current-state`: exhaustion lowers speed and, in 2014, the maximum.

## Impact

- Changed: the fight's state, journal, rows and player view; the Game table; the dice box and `RollBonuses`; the end of a fight.
- The Game table's layout is being decided separately. This change places "My hero" where that decision leaves room, so it is built after it.
