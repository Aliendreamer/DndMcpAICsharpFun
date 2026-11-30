# Tasks

## 1. Backstop chat client

- [x] 1.1 Add `Features/Chat/NamedEntityBackstopChatClient.cs` with unit tests in `DndMcpAICsharpFun.Tests/Chat/NamedEntityBackstopChatClientTests.cs` covering: named entry missing → get_entity call+result pair appended before the request goes on; id already in a tool result → unchanged; lookup finds nothing → unchanged; request not ending in a tool result → unchanged; an `app-backstop-get_entity` pair already in the request → not added twice; a second round with the same question → added again without a second get_entity call; long result cut at the cap with "…"; lookup or tool throws → unchanged; get_entity not offered → unchanged. Verify: `dotnet test --filter NamedEntityBackstopChatClientTests` passes.

## 2. Wiring

- [x] 2.1 Place the step directly outside `AnswerFromResultsChatClient` in `ChatExtensions.BuildChatClient` (optional lookup delegate + cap) and resolve `NamedEntityLookup` and `RetrievalOptions.EntityWholeMaxChars` in `AddChat`; a pipeline test shows a tool round whose results miss the named id reaches the model with the added pair and the closing message last. Verify: full `dotnet test DndMcpAICsharpFun.slnx` and `dotnet format DndMcpAICsharpFun.slnx --verify-no-changes` pass.

## 3. Narrow and trace (after the first eval)

- [x] 3.0 Drop Rule/Lore ids from the named ids and record each added pair in a per-turn collector that `DndChatService` adds to the turn trace as app-made calls; tests: a rule-only name adds nothing; `DndChatService`/trace test shows the backstop call with ByApp. Verify: full `dotnet test` and format pass.

## 4. Eval

- [ ] 4.1 Rebuild the app and run the ministral reference set (`Tools/ModelEval/run-full.sh --set reference`); record the score against 52/59 and check the app log for backstop lines on Devour Intellect, Lamordia and Hexblade's Curse. Verify: report committed under `Tools/ModelEval/reports/reference/`.
- [ ] 4.2 Run the cross-check set (scores only) and record against 46/53. Verify: report committed under `Tools/ModelEval/reports/crosscheck/`.

## Workflow follow-up

- On "commit": archive with `openspec archive chat-named-entity-backstop -y`, then run the skill-optimizer skill.
