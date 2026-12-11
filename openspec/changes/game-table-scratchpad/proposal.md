# Proposal: game table and Scratchpad

## Why

On the Game table the fight sits below the dice and the encounter builder, so running one means scrolling past both,
on a phone for several screens. Rows hold many tiny fields. The owner approved a clickable mock-up (2026-12-11). This
is the second piece of part 3 of the UI redesign.

## What Changes

- **Game table:** the fight fills the main area with "Next turn" always in view. Dice, Encounter and Log are tabs
  beside it; on a phone, Fight joins them as the first tab. Fighter rows get an amount with Hit and Heal, and "⋯".
- **Scratchpad:** dice and encounter side by side, stacked on a phone.
- **Dice:** tapping a die rolls it at once.
- **Fixes:** a built encounter joins the fight only when asked, starting one if needed; "+ Party" never adds a hero
  twice; the rules year follows the campaign; copies of a monster are numbered; a monster's armor class is shown.

## Capabilities

### New Capabilities

- `game-table-page`: layout of the Game table.

### Modified Capabilities

- `combat-initiative-tracker`: party added once, numbered copies, monster armor class.
- `dice-roller`: one-tap rolls.
- `campaign-log-history`: a built encounter joins the fight on request; the edition comes from the campaign.
- `scratch-surface`: layout.

## Impact

- **UI:** `CampaignTable.razor`, `Scratch.razor`, the four table components, `wwwroot/app.css`, `wwwroot/app.js`.
- **Code:** `CombatService`, `MonsterRef` and its two producers.
- **Not affected:** database schema, HTTP routes, MCP and chat tool output, the AI model.
