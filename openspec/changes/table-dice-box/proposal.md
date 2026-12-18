# Proposal

## Why

At the Game table every member rolls with their own dice roller: nobody else sees the roll as it happens, and the app
does not add the hero's bonus. The owner wants one shared dice box that the whole table watches, so a roll is never
argued about, and a game that keeps moving: a result counts at once, and the DM's only say is to allow a reroll.
This is part 3 of the live game table (0t); part 2 gave each campaign a table actor that this change reuses.

## What Changes

- A **dice box** on the Game table that every member and viewer sees. A roll tumbles in as animated dice (SVG,
  faceted bone and sapphire dice in a dark leather box with purple felt) and lands on the result the server rolled,
  then the total shows with the hero's bonus. One box: the newest roll replaces the one shown.
- A **dice picker** above the box for the Owner, Co-DMs and Players: die sizes d4, d6, d8, d10, d12, d20 and d100,
  how many of each (mixing sizes, such as 2d6 + 1d8), advantage or disadvantage on a single d20, what the roll is for,
  and Roll. "For" lists the hero's skills, saving throws, ability checks, initiative, spell attack and weapon attacks
  and damage, plus "Free roll". The app adds the bonus from the hero sheet; the DM rolls as "DM".
- **A result counts at once.** The DM has one control, **Allow reroll**, on each player's latest roll, until that
  player rolls again. An allowed reroll is rolled by the player in the open and replaces the result. There is no OK
  and no set result.
- A **Rolls history** beside the box: who rolled, for what, and the final result, newest first, with a "rerolled" mark.
- **Fair dice:** every face of every die is equally likely, from a cryptographic random source, checked by a
  statistical test.
- The table actor holds the rolls while they can change and saves only each roll's final result to the campaign log.
- **BREAKING (UI):** on the Game table the old dice roller is replaced by the picker; the Scratchpad keeps the old
  roller.

## Capabilities

### New Capabilities

- `table-dice-box`: the shared dice box, picker, bonuses, reroll permission, rolls history and fair dice on the Game
  table.

### Modified Capabilities

- `dice-roller`: the free roller component is no longer on the Game table (it stays on the Scratchpad).
- `campaign-log-history`: a Game table roll is logged once, with its final result, instead of every roll as it is made.

## Impact

- `Features/Dice` (mixed dice pools, a fair random source), `Features/Combat/Live` (`TableActor` gains rolls) or a new
  `Features/Table` area, a bonus calculator over `CharacterSheet`, `CampaignLogRepository` (update a roll's final
  result), `ILiveAnnouncer`/`LiveWorker` (a roll message), `CampaignTable.razor` and new components, `wwwroot` (dice SVG
  and animation, CSS), docs (README, CLAUDE.md).
- No new SQL functions. No new endpoints. Rolls stay inside campaigns the user can see (row-level security unchanged).
