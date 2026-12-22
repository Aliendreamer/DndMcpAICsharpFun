# Proposal

## Why

The chat's 14 companion tools (rules, encounters, level-up, NPCs, crafting and so on) are written as one method of about
350 lines in `CompanionToolset`, which needs 12 services. Some tools hold real rules there: crafting checks its input,
picks the edition's rule and chooses the citation, and the level-up tool decides what to do when the model invents a hero
id. Those rules can only be reached through the whole set, and every new tool makes the method longer.

This is pattern 5 (Command, again) of `docs/audits/2026-12-22-design-pattern-proposal.md`, which advises doing it only
when a tool is added. No audit bug came from here.

## What Changes

- One class per companion tool: its name, its description, its parameters and what it does.
- One list that fixes which tools exist and in which order.
- Direct tests for the tools that hold rules: crafting, level-up planning, setting lore and building an encounter.
- The model and MCP clients see exactly the same tools: same names, descriptions, parameters, order and answers.

Out of scope: any change to a tool's text or parameters (that needs a chat eval on the GPU), the six lookup tools, and new tools.

## Capabilities

### New Capabilities

- `companion-toolset`: the set of companion tools the chat and MCP offer a signed-in user, and what keeps it stable.

### Modified Capabilities

None.

## Impact

- New: `Features/Chat/Tools/` (interface, context, 14 classes, the ordered list), a recorded tool list, tests.
- Changed: `CompanionToolset.cs` (becomes a short loop), `ChatExtensions.cs`, the set-up of `DndChatServiceTests`.
- Unchanged: `ICompanionTools`, `McpCallerTools`, `McpEditionRules`.
- No database or HTTP endpoint change. No GPU run needed as long as the recorded tool list stays identical.
