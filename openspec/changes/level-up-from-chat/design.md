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
finds it, and the player may add words). With none in the last 100 turns: from the player's first message there that names the hero (whole words). A later message
that names the hero again cuts nothing off. The newest messages are kept up to a fixed length, whole. Neither message: the page says that the chat has not talked
about this hero, and the model is not asked.

### Level by level, on a copy

`LevelAdviceService` (one run = one message of the chat's limit; the hero's owner only; not in a look-only view) starts from the saved sheet and does for each level up
to the target: plan it with the engine, ask the model for its choices with their real options, check, apply to the copy, go on. A level that asks nothing needs no
request. Nothing is saved.

- **Class.** The class last taken, unless the conversation names another class; only then the model is asked once for the class of each level. A class the hero may not
  take leaves this and the later levels to the player, with the reason.
- **What counts as a pick** (`LevelAdvicePicks`, pure): the choice is one the level asks, the name is one of its options and not already taken, no more than asked, and
  the **name stands in the conversation** (an ability by its name or short form). Everything else stays open and is named. A refusal of the engine opens that level's
  picks.
- An option the player turned down ("no, not that one") is the model's to understand; the list is looked at before anything is saved.

### The list and "Take these levels"

One row per level: class, picks, open choices. The hit points: "Fixed" or "Rolled" for all levels, rolled on the server as each level is saved, once per level. The press
takes the levels through the wizard's own path (plan, fill in, commit), so every rule, the question about leaving a followed build and "changed in another tab" stay
as they are. It stops at the first level with an open choice, a question or a refusal and says how many levels were taken. The rest of the list stays for the next
levels. A level planned in another class than advised is not filled in.

### Never in a log

Neither the conversation nor the answer is logged or recorded; errors by their type only.

## Risks

- The small model misses a pick or takes the wrong one of two named: it is shown before saving, and saved levels can be edited as today.
- A long conversation is cut at its old end.
