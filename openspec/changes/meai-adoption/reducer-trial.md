# Reducer trial (phase 6), 2026-12-06

**Decision: not adopted. The chat keeps its own conversation notes (`ConversationNotesWriter`).**

## MessageCountingChatReducer

Not re-run (owner 1a). It is the "window" variant of the 2026-11-29 multi-turn run: last 12 messages kept, older ones
dropped. That run scored window 2/9 against notes 6/9 (`multiturn/result-20261129-window-vs-summary.json`).

## SummarizingChatReducer

Measured with the `meai` variant in `Tools/ModelEval/multiturn/multiturn.py`. The variant is a verbatim copy of MEAI 11's
default prompt, cut rule and summary placement, with target 4 and threshold 6 to match the notes rhythm. The summarizer
call uses the notes writer's settings (thinking off, 400 tokens). Model: ministral-3-text:8b.

Notes-only check, 10 conversations, seeds 1, 2, 3:

| Variant | Facts kept | Leaks | Question lines |
| --- | --- | --- | --- |
| our notes (`statements`) | 30/30 | 0 | 19 |
| MEAI `SummarizingChatReducer` | 24/30 | 3 | 32 |

MEAI lost these facts: `ravenloft-domain` (all 3 seeds), `cleric-destroy-undead` (seeds 1 and 2) and `house-rule`
(seed 3). The full answer run (about 10 minutes of GPU) was skipped with the owner's agreement. Facts that never reach
memory cannot reach the answer.

## Design clashes

These would remain even with a better prompt.

- The reducer keeps only the first system message. The chat sends persona, notes, edition and book-choice system
  messages, so the edition rule would be dropped silently.
- Its prompt summarizes "contributions from both the user and the assistant". The notes deliberately keep only what the
  player stated, because assistant suggestions were being remembered as facts. The `assistant-invents` conversation
  tests this.

To re-check later (for example with a new model), run:

`multiturn.py notes statements,meai 1,2,3`
