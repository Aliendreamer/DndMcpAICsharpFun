## 1. Storage

- [ ] 1.1 Add the `ChatNotes` entity (`Id`, `UserId`, `CampaignId?`, `HeroId?`, `Notes`, `CoveredExchanges`, `UpdatedAt`) and its `DbSet` in `AppDbContext`, with a unique index on (`UserId`, `CampaignId`, `HeroId`) that treats NULLs as equal
- [ ] 1.2 Add the EF Core migration and check it applies on a fresh Postgres (persistence test)
- [ ] 1.3 `ChatRepository`: `GetNotesAsync(scope)`, `SaveNotesAsync(scope, notes, covered)` as an upsert, and `DeleteConversationAsync` also deleting the scope's notes; Testcontainers tests for upsert, scope isolation and delete

## 2. Writing the notes

- [ ] 2.1 A notes writer (prompt constants + one model call, reasoning off, no tools, short `num_predict`) that takes the previous notes and the new exchanges and returns the replacement notes; unit test with a fake `IChatClient` checks the request (no tools, think off, previous notes and the new turns in the content)
- [ ] 2.2 Tighten the notes prompt from the multi-turn test: drop the questions the player asked and rules answers; keep only the newest value of a changed fact

## 3. Chat service

- [ ] 3.1 `RunTurnAsync` takes optional notes (text + covered exchanges) and builds `[persona] + [notes message] + uncovered turns (window 12)`; without notes the list is unchanged; unit tests for both and for the window after the notes
- [ ] 3.2 `SendAsync` starts the notes task after the reply is persisted on every 5th prompt (counting the whole persisted conversation, not only the loaded window), keeps it in a field, and awaits it (bound 30 s) at the start of the next turn; failures and timeouts are logged and the turn continues; tests: reply returns before the notes finish, the next turn sees the new notes, a throwing writer does not fail the turn
- [ ] 3.3 `LoadHistoryAsync` loads the notes and reconciles the covered count with the 40-turn load cap; test
- [ ] 3.4 `ClearAsync` deletes the notes, clears the in-memory notes and discards a notes task still running (generation counter); test

## 4. Check it

- [ ] 4.1 Build, the non-persistence suite, the full suite (Docker), `dotnet format --verify-no-changes` on the changed files
- [ ] 4.2 Point `Tools/ModelEval/multiturn` at the production notes prompt and re-run it against the rebuilt app: the summary variant at or above 6/9, the notes free of "player asked about" lines; commit the result
- [ ] 4.3 Live smoke in the chat UI: 6 prompts with a fact in the first, reload the page, ask a question that needs the fact; then Clear and confirm the notes row is gone
