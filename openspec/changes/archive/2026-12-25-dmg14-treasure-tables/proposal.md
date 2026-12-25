## Why

Roadmap 46 wanted the treasure tables of the 2014 Dungeon Master's Guide as clean entries with no lost row. A check of the committed book file on 2026-12-25 found
most of that already true: the tables have proper names, the text is clean and no row is lost. What is left:

- "Random Magic Items" is the only home of Magic Item Table A, but holds all of Tables A to I (over 10,000 characters) and repeats what the entries of Tables B
  to I already have. It is also filed under the category "Gp Pp".
- In Treasure Hoard 11-16 the row after 07-09 is printed as 11-12, so a roll of 10 gives nothing. The book misprints it; 5etools has 10-12.

## What Changes

- The long entry is cut to its introduction and Table A, and named "Magic Item Table A".
- The row 11-12 becomes 10-12, with the reason noted in the overrides.
- Ids and the two entries that hold more than one band stay as they are: the reward's `treasureTables` link to them, and splitting them needs code.

## Capabilities

### New Capabilities

- `dmg14-treasure-tables`: the treasure tables of the 2014 Dungeon Master's Guide read right, once each.

## Impact

`books/canonical/dmg14.json` and its overrides, through "Apply overrides"; one re-embed of that book on the graphics card, when the owner agrees. No code.
