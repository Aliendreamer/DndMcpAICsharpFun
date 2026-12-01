# Design

## Context

`DndChatService.RunTurnAsync` runs every chat turn (UI and `/admin/eval/turn`). `NamedEntityLookup.FindAsync` finds
named entries in a question (used by the named-entity backstop) from an in-memory snapshot of entity ids, raw text and
source book. `BookCatalog` holds book keys and full names. `TextMatch.TokenF1` measures word overlap. The eval sends one
prompt per case to `/admin/eval/turn`.

## Goals / Non-Goals

Goals: ask instead of guessing when versions differ; no model call for the question; reprints unaffected; the eval
measures the two-step flow.

Non-goals: campaign allowed-books narrowing; clickable choices; asking about rule or lore sections.

## Decisions

- **Check placement:** at the start of `RunTurnAsync`, before the router and the model, so the UI and the eval share
  it. The check returns a `ChatTurnResult` with the question text, no tools offered, latency 0 and `AskedBooks` set.
- **Detection:** `FindAsync(question, null, ct, oneWordHeadings: false)`, drop rule/lore ids, take the top tier, group
  entries by normalised name; a group with two or more source books whose texts have pairwise token F1 < 0.9 triggers.
  The first such group in rank order is asked about. Entry text comes from the lookup snapshot (no extra fetch).
- **Book mentions:** a new static `BookMentions` (keys as whole words, full names, an alias table), normalising case
  and apostrophes; used for "question names a book", "earlier message names a book" and "player picked a book".
- **Pick follow-up:** the previous assistant message is recognised by the fixed template ending "and the versions
  differ. Which one do you want?"; books are read back from it by full name. The note is a system message placed after
  the persona: "The player chose the <full name> version of <Name>; use it (sourceBook <KEY>)."
- **Trace:** `ChatTurnResult` gains `AskedBooks` (book keys, empty normally). `/admin/eval/turn` returns it and takes
  optional prior `Messages` (role + text) to run a follow-up turn.
- **Eval:** full mode reads `AskedBooks`; maps the case's evidence id prefixes (e.g. `mtf`, `mm14`) to catalog keys
  through the entity id slug table, picks the first in `AskedBooks`, sends its full name as the second prompt with the
  first exchange as history, and grades the second reply; latency is the sum.

## Risks / Trade-offs

- A wrong name match asks a pointless question; mitigated by the backstop's tuned matching and the text-differs test.
- Gods (121 shared names) often differ only in wording; the 0.9 threshold decides; measure on the eval sets.
- Asking costs the player one extra message for differing versions; that is the chosen trade.
