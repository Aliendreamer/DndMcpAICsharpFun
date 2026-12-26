# The chat's level-up advice comes back to the hero

## Why

A player can ask the chat how to level up, but then has to type every pick again on the level-up page.

Owner, 2026-12-26: "if i request help for leveling we can then pressing button back receive it as leveling of the character, now we can chat about but not level up
automatically based on the recommendation"; the flow "as i imagined it"; "will be annoying if only 1 level".

## What Changes

- The level-up page's link to the chat becomes **Talk it over in the chat**. It names the hero, the level now, the level wanted and what each level asks.
- The chat then shows a line for that hero with **Back to level-up with these picks**.
- The level-up page reads the conversation and shows a list of **all levels up to the target**: class, picks, and what is still open. **Take these levels** saves
  them one after another and stops at the first level with something open, which is shown as usual with its picks filled in.
- Nothing is saved before that press. The hit die stays rolled by the server, or fixed, by one choice for all levels.

## Capabilities

### New Capabilities

- `level-up-from-chat`: from the level-up page to the chat and back with picks for one or more levels.

## Impact

- `Features/LevelUp/Advice` (new), the level-up wizard, the chat page, the help page, CLAUDE.md.
- The graphics card: one short request for each level that asks something, when the player presses the button.
- No chat tool, persona or endpoint changes, no database change.
