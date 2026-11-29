## Why

The chat sends the model only the last 12 messages, so anything the player set up earlier in a long
conversation (their character's class and level, ability scores, the campaign's setting, a house rule) silently
drops out of view. A multi-turn test (`Tools/ModelEval/multiturn`, commit 202d808e) showed today's window
loses those facts in all 8 long conversations (2/9 correct), while short notes written every 5 prompts keep
them (6/9 correct) at the same prompt size. The owner wants the context kept small and precise so the 8B model
does not lose or ignore what matters.

## What Changes

- Every 5 user prompts, the chat folds the older turns (all but the last 2 exchanges) into short conversation
  notes: the player's characters, campaign, setting, house rules, decisions, and anything they asked to keep.
  Each new note set folds in the previous one, so the notes stay short however long the conversation runs.
- The notes are written in the background right after the answer is shown, so the player does not wait for
  them; a prompt sent before they are done waits for them, up to a short bound.
- The model sees the persona, then the notes, then the turns the notes do not cover (still capped by the
  existing message window).
- Notes are persisted per conversation scope, load with the history, and survive a page reload.
- The existing Clear control also deletes the notes. No new UI control (owner decision).
- The multi-turn test is aligned to the production notes prompt and stays the measure for this behaviour.

## Capabilities

### New Capabilities

- `chat-conversation-notes`: writing, persisting, loading and sending the conversation notes.

### Modified Capabilities

- `chat-reasoning-mode`: the bounded history window now follows the notes (persona, notes, then the
  uncovered turns) instead of always being the last 12 messages.
- `blazor-chat-ui`: clearing a conversation also deletes its notes.

## Impact

- `Features/Chat/DndChatService.cs` (history load, message building, background notes after a reply, clear).
- `Features/Chat/ChatRepository.cs`, `Infrastructure/Persistence/AppDbContext.cs`, a new `Domain` entity and an
  EF Core migration (new notes table, one row per conversation scope).
- One extra model call every 5 prompts (~4 s on qwen3:8b, think off), off the reply path.
- `Tools/ModelEval/multiturn` (notes prompt kept in step with production). The single-turn eval
  (`/admin/eval/turn`) is unaffected: a one-message conversation never has notes.
