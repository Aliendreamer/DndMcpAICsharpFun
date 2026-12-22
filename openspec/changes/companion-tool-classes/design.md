# Design

## Context

See proposal.md for why. What must survive the move:

- `AIFunctionFactory.Create` builds a tool's parameters from the lambda: names, types, order and defaults. Optional ones must
  stay optional (`chat-tool-optional-binding`).
- The tools are bound to a user, an edition, and whether an MCP caller gave the edition explicitly. In that case the
  campaign's edition is not looked up. None of these may appear as a parameter: the user id would let a model name another user.
- `ICompanionTools.CompanionTools(userId, edition, explicitEdition)` serves both the chat and `McpCallerTools`, and
  `McpParityTests` checks that the two agree.
- An 8B model chooses among these tools by their text and possibly by their order, so both count as behaviour.

## Goals / Non-Goals

**Goals:** each tool can be read, tested and added on its own; the tool list is byte-for-byte what it is today.

**Non-Goals:** better descriptions; changing which services do the work; finding tools by reflection.

## Decisions

1. **The interface**, in `Features/Chat/Tools/`:

   ```csharp
   public interface ICompanionTool
   {
       AIFunction Create(CompanionToolContext ctx);
   }
   public sealed record CompanionToolContext(long UserId, DndVersion Edition, bool ExplicitEdition);
   ```

2. **Each class has a public `InvokeAsync(ctx, …)`** with the work, and `Create` wraps it in a lambda with today's
   parameters. The lambda alone shapes what the model sees, so the user id cannot slip in; tests call `InvokeAsync` directly.
   *Alternative:* hand the method itself to the factory; rejected, because `ctx` would become a parameter.
3. **Name and description are constants of the class.** `McpEditionRules` keeps its own lists by name; the parity test
   already fails when a tool is missing there.
4. **One ordered list:** `AddCompanionTools()` registers the 14 classes in today's order, and `CompanionToolset` takes them as
   `IEnumerable<ICompanionTool>`, which the container returns in that order. They are scoped, like the services they use.
5. **Shared helpers move out of the set:** the campaign's edition (`ToolEditionAsync`) and reading a difficulty each get
   one place; reading a rarity goes into the crafting tool, its only user.
6. **The recorded list is the gate.** Before anything moves, a test records name, description and parameter schema of all 14 in
   order, for both editions, and compares it with a committed file. If a move changes it, the move is wrong. The file is only
   updated on purpose, together with a chat eval the owner has agreed to.
7. **Answers are pinned too** for the tools with rules: crafting for both editions, both kinds of item and every
   error; level-up for a foreign hero id with and without class and level; setting lore for a campaign that is not the caller's.
8. **`CompanionToolset` keeps `BuildAsync`** and `ICompanionTools`, so the chat service and MCP do not change.

## Risks / Trade-offs

- [14 small files instead of one long one] → accepted: a tool is then found by its name.
- [Work without a visible result] → build it together with the next new tool, as the proposal document advises.
- [The registration order is changed by accident] → the recorded list fails.

## Migration Plan

No data. The frame first, then a few tools per commit; each commit keeps the recorded list.

## Open Questions

None.
