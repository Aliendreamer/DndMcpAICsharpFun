## Context

`DndChatService` (scoped per Blazor circuit) keeps the conversation in `History` (user and assistant text only;
tool results never outlive their turn), persists each message as a `ChatTurn` row, and on every turn sends the
model `[persona] + History.TakeLast(12)`. Older messages are dropped silently. `ClearAsync` empties `History` and
deletes the scope's `ChatTurn` rows (`ChatRepository.DeleteConversationAsync`).

The multi-turn test (`Tools/ModelEval/multiturn`, 9 scripted conversations with facts given early) measured
today's window at 2/9 and notes every 5 prompts at 6/9, prompt size unchanged, ~4 s per notes call with
reasoning off. Its notes prompt also wrote "player asked about X" lines: noise to remove.

The owner chose: notes every 5 prompts, written in the background after the answer, persisted; no new button,
the existing Clear deletes the notes too.

## Goals / Non-Goals

**Goals:**

- Facts the player gave early stay in front of the model however long the conversation runs.
- The prompt stays small: notes replace the turns they cover.
- No added wait in the normal flow; notes survive a reload; Clear removes them.

**Non-Goals:**

- Showing or editing the notes in the UI.
- Notes for the single-turn eval endpoint (a one-message conversation never reaches 5 prompts).
- Cross-conversation memory (notes belong to one conversation scope).
- Changing the 12-message window size or the persona.

## Decisions

1. **Cadence and coverage: every 5th answered prompt, cover all but the last 2 exchanges.** Constants
   `NotesEvery = 5`, `NotesKeepExchanges = 2`. Measured in the test; the last 2 exchanges stay verbatim so a
   follow-up ("and at level 8?") still reads naturally. Alternative: summarise on a token budget. Rejected for
   now: the owner asked for a fixed cadence and the budget would need a tokenizer.

2. **Rolling notes.** The notes prompt gets the previous notes plus the newly covered exchanges and returns the
   full replacement set (≤ ~150 words). The number of conversation messages they cover is stored with the notes (messages, not exchanges: a failed turn leaves a prompt without a reply, so pairs do not stay aligned). Alternative: one summary per
   block, concatenated. Rejected: grows without bound and repeats stale values (level 6 and level 7).

3. **Background write, awaited by the next turn.** After `SendAsync` persists the reply, when the user-prompt
   count is a multiple of 5 it starts the notes task and keeps it in a field; it does not await it. The next
   `SendAsync` awaits that task with a bound (`NotesWaitBound`, 30 s) before building messages; on timeout or
   failure it continues with the notes it has. The task uses its own `CancellationTokenSource` (not the turn's
   token) and a generation counter so a `ClearAsync` during the write discards the result. Exceptions are logged
   and swallowed. Alternative: write notes before answering the 5th prompt (simpler, but the player waits ~4 s
   every 5th prompt) — the owner chose background.

4. **Notes model call.** The same chat client, a dedicated short system prompt and the user content
   "current notes + new turns + instructions", no tools, reasoning off (the existing think-off path), low
   `num_predict` (about 400). The prompt text matches the multi-turn test, tightened: leave out the questions the
   player asked and rules answers. It lives as a constant next to the service (or a file beside the persona) and
   the test harness copies it; the harness is the check that they agree. The writer gets the player's messages
   plus only the assistant's closing question, so the assistant's own suggestions are never recorded as facts.
   A player message that only asks (ends in "?" with no I/my/me/we/our/us) is left out with its reply, and the
   prompt tells the writer to keep every still-true line of the current notes. Measured notes-only over 10
   conversations × 3 seeds: facts kept 27/30 → 30/30, question lines 157 → 21, notes time 91 s → 54 s.

5. **Persistence: a `ChatNotes` table.** Columns: `Id`, `UserId`, `CampaignId?`, `HeroId?`, `Notes` (text),
   `CoveredMessages` (int), `UpdatedAt`. Unique index on (`UserId`, `CampaignId`, `HeroId`) — note: Postgres
   treats NULLs as distinct in unique indexes, so use `NULLS NOT DISTINCT` (Postgres 15+; the stack runs 18) or
   upsert by query. `ChatRepository` gains `GetNotesAsync` and `SaveNotesAsync` (upsert) and
   `DeleteConversationAsync` also deletes the scope's notes. Alternative: store notes as a `ChatTurn` with role
   "notes". Rejected: every history reader would have to filter it out, and it would replay into the thread.

6. **Message building.** `RunTurnAsync` gains the notes (text + covered count) as an optional input:
   `[persona] + [system: "Notes on this conversation so far (from earlier messages the player sent):\n" + notes]
   + conversation.Skip(covered).TakeLast(12)`. Without notes it is exactly today's list. The stored count is over
   the whole persisted conversation; `LoadHistoryAsync` loads at most the last 40 turns, so the service keeps the
   number of messages not loaded and subtracts it (messages dropped by the 40-turn cap count as covered).

7. **Eval and the multi-turn test.** The single-turn eval is unchanged. `Tools/ModelEval/multiturn` stays the
   measure: re-run it after the build with the production prompt; the summary variant should stay at or above
   6/9 and the notes should no longer list the player's questions.

## Risks / Trade-offs

- [The model writes wrong notes (drops or invents a fact)] → the notes prompt keeps only stated facts; the last 2
  exchanges stay verbatim; the multi-turn test checks the planted facts survive.
- [Notes call competes with the next answer for the GPU] → it runs right after an answer, when the player is
  usually reading; ~4 s; the next turn waits at most the bound.
- [Circuit ends while notes are being written] → the task may finish or be dropped; the next session reuses
  the last stored notes, so the worst case is notes one block old.
- [History loaded with the 40-turn cap does not line up with the stored covered count] → reconcile on load
  (Decision 6) and cover it with a test.
- [Clear races the background write] → the generation counter discards a result started before the clear.

## Migration Plan

One EF Core migration adds `ChatNotes`; it applies at startup like the others. Existing conversations start
without notes and get them at their next 5th prompt. Rollback: revert the commit; the table is unused by the
old code and can be dropped by a follow-up migration.
