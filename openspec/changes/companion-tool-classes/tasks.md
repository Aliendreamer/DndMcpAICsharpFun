# Tasks

## 1. Safety net

- [ ] 1.1 Recorded tool list: name, description and parameter schema of the 14 tools in order, for both editions, compared with a
  committed file (design 6). Verify: it passes twice in a row, and changing one word or the order makes it fail.
- [ ] 1.2 Tests for today's answers of crafting, level-up planning, setting lore and building an encounter (design 7),
  through the current set. Verify: they pass before anything moves.

## 2. The frame

- [ ] 2.1 `ICompanionTool`, `CompanionToolContext`, `AddCompanionTools()`; `CompanionToolset` offers the tool classes and, until
  they are all moved, the old lambdas, in today's order (design 1-4). Verify: recorded list, `McpParityTests`.
- [ ] 2.2 Move the shared helpers (design 5). Verify: `ToolEditionTests`.

## 3. Move the tools (recorded list unchanged after every commit)

- [ ] 3.1 Crafting. Verify: the tests of 1.2 now call the class directly, for both editions and every error.
- [ ] 3.2 Level-up planning, multiclass prerequisites, character features, build recommendation, build critique. Verify:
  the tests of 1.2 and the existing tool tests.
- [ ] 3.3 Rating an encounter, building an encounter, session prep. Verify: the campaign's edition wins in the chat, an explicit one
  wins over MCP.
- [ ] 3.4 Rules, setting lore, downtime, NPC, NPC party. Verify: the tests of 1.2 and the existing tool tests.
- [ ] 3.5 `CompanionToolset` without lambdas and without the services it no longer needs. Verify: build, `DndChatServiceTests`.

## 4. Finish

- [ ] 4.1 Full test suite and build without warnings. Verify: `dotnet test` summary, recorded list identical to task 1.1.
- [ ] 4.2 Rebuild the app; list the tools with a personal key and call crafting through MCP (no model, no GPU). Verify: the same 20
  tools as before, app log has no errors.
