# Dice, rests and injuries for Cosmere campaigns

## Why

A Cosmere campaign has heroes, but nobody can roll for them, rest them or hurt them by the rules. This is part three of four (campaign,
heroes, **dice and rests**, fights), all before the merge into `main`. The owner agreed to the plan on 2026-12-29.

## What Changes

- **Dice on the Game table:** a skill test of the hero (d20, skill modifier, a bonus typed for the moment), with or without the plot die,
  and a free roll of any dice. The server rolls; every roll is one entry of the campaign's log.
- **Raising the stakes:** the Owner or a Co-DM switches it on for the table, and every test then has the plot die. A player can also add it
  to one test, since some talents do.
- **Advantages and disadvantages** on a die: it is rolled twice. With an advantage the roller chooses which result stays, with a
  disadvantage a DM does.
- **Opportunities and Complications** are shown with what the book lets one do with them. What changes focus is done with one press.
- **Conditions and exhaustion** of a hero. The app takes the exhaustion off a test; for every other condition it shows the book's words.
- **Rests:** a short rest with the recovery die, split between health and focus, or helping someone else; a long rest; the DM rests the
  party.
- **Injuries:** the injury roll with worn armor and earlier injuries, its duration in days of the campaign, an effect the player chooses,
  and healing by the campaign's day.

## Not in this part

Attacks and damage, turns, fights, conversations and endeavors (part four). Investiture is still changed by hand: how it comes back differs
by power and is no part of a rest. Talents that change a roll only at times are shown as reminders, as on the sheet.

## Impact

- `CosmereHeroStates` gets conditions, injuries and an open short rest. The rules lists of both handbooks get the plot die, the rests and
  the injury table.
- The Game table of a Cosmere campaign gets the tabs Dice and Hero.
- The help page and `CLAUDE.md`.
