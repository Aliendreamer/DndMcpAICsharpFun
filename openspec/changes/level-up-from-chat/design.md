# Design

## Context

- The wizard (`LevelUpWizard.razor`) already walks to a target level, fills in the picks of a followed build (`PrefillAsync`), and saves each level through
  `HeroLevelUpService.CommitStepAsync`, which refuses a wrong pick.
- Its footer links to `/?prompt=…`, which only fills the message box. The conversation is stored (`ChatTurn`), so the level-up page can read it itself.
- "Find the tags" has the pattern for a model that sorts and code that decides: a chat client that records no text, JSON back, the chat's limit, a time limit, Cancel.

## Decisions

### The level-up page reads the conversation

The chat's button is a link back to the hero (`picks=1` and the target). The page reads the stored conversation as the user, shows "Reading level 6 of 7" with
Cancel, and takes `picks` out of the address so a reload does not ask again. The same button, "Use the picks from the chat", is on the level-up page, so the way back
through the menu works too. Not chosen: passing picks from the chat page (lost with the circuit) and a new chat tool (changes the chat's behaviour).

### Which part of the conversation

From the player's last message that holds the app's own opening for this hero (what "Talk it over in the chat" puts in the box; `LevelChatOpening` writes and
reads it, and the player may add words). The opening is this hero's when the snapshot it names is one of the hero's, so a copy of the same name is another hero;
with that part cut out, the name decides. With none in the last 100 turns: from the player's first message there that names the hero (whole words). In both cases
the part ends where the opening for another hero begins, and after a namesake's opening the name alone no longer starts it. A later message that names the hero
again cuts nothing off. The newest messages are kept up to a fixed length, whole. No part: the page says that the chat has not talked about this hero; a part
whose start the length limit dropped and that no longer names the hero: the page says the talk is too far back. In both cases the model is not asked.

### Level by level, on a copy

`LevelAdviceService` (one run = one message of the chat's limit; the hero's owner only; not in a look-only view) starts from the saved sheet and does for each level up
to the target: plan it with the engine, ask the model for its choices with their real options, check, apply to the copy, go on. A level that asks nothing needs no
request. Nothing is saved.

- **Class.** The class last taken, unless the conversation names another class; only then the model is asked once for the class of each level. A class the hero may not
  take leaves this and the later levels to the player, with the reason.
- **What counts as a pick** (`LevelAdvicePicks`, pure): the choice is one the level asks, the name is one of its options and not already taken, no more than asked, and
  the **name stands in the conversation**, and not only inside a longer name the books know (the feats, boons, cantrips and spells of every class of the edition:
  `PickNamesAsync`; plus the level's own options). An ability counts by its name, or by its short form only in capitals or next to a "+N". A pick that would push a
  score over its cap stays open. A picked feat's prerequisite stands on its row, as on the level-up page. Everything else stays open and is named. A refusal of the
  engine opens that level's picks.
- An option the player turned down ("no, not that one") is the model's to understand; the list is looked at before anything is saved.

### The list and "Take these levels"

One row per level: class, class level, picks, open choices. The hit points: "Fixed" or "Rolled" for all levels, rolled on the server as each level is saved, once
per level. **The press saves exactly what the list shows, and a row counts only while the hero is as the row expects it** (`LevelAdviceRows`, pure):

- A row that no longer fits (another class or class level, a level taken otherwise, or missing) ends the list from there on, and the page says so. A level not in
  the list is never saved by the press.
- A level is saved without asking only when its plan takes the row's picks, all of them and nothing more, and nothing is open. A shown pick that could not be
  filled in stops the press, and so does an open choice: a followed build fills nothing in while the press runs.
- A class the player picked by hand wins over the list until the wanted level is reached; every planned class is checked. A level open with answers the player
  chose turns the press off until "Next" saves them.

The levels go through the wizard's own path (plan, fill in, commit), so every rule, the question about leaving a followed build and "changed in another tab" stay as
they are. The press says how many levels it saved. Reading leaves alone a target changed meanwhile and an open plan's target.

### Never in a log

Neither the conversation nor the answer is logged or recorded; errors by their type only.

## Risks

- The small model misses a pick or takes the wrong one of two named: it is shown before saving, and saved levels can be edited as today.
- A long conversation is cut at its old end.
