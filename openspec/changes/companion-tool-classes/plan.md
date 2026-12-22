# Companion Tool Classes Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development to implement this plan
> task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** each of the 14 companion tools is one class; the model sees exactly the list it sees today.

**Architecture:** `ICompanionTool` classes in `Features/Chat/Tools/`, registered in today's order by
`AddCompanionTools()`. `CompanionToolset` takes them as `IEnumerable<ICompanionTool>` and binds them to a user and an edition.

**Tech Stack:** C# / .NET 11, Microsoft.Extensions.AI, xunit v3, NSubstitute, AwesomeAssertions.

**Spec:** `design.md` and `specs/` in this folder.

## Global Constraints

- The recorded list (task 1) never changes in this work: names, descriptions, schemas, order, both editions. Move texts by
  copying them; never retype or reword one.
- No tool has a user id or the chat's edition as a parameter; no `ctx` in a schema.
- `CompanionToolset.BuildAsync`, `CompanionTools(uid, edition, explicitEdition)` and `ICompanionTools` keep their signatures.
- An explicit edition (MCP) means the campaign's edition is not looked up.
- The comments that explain a behaviour (an invented hero id, passages sent once, `targetClass` as class) move with the code.
- No GPU, no eval. Warnings are errors. Serena tools for code edits.

## Review Focus

- Optional parameters stay optional in the schema, with today's defaults.
- Anonymous result objects keep their property names and which properties are present (`note` only where it is today).
- A foreign hero id or campaign id: nothing of it is read, the answer is the one of today.
- The container gives the tools in the registered order, also when a service is resolved twice.
- `calculate_crafting` with both, neither, zero, an unknown rarity, three crafters in 2024.

---

### Task 1: Recorded list and today's answers

**Files:** create `DndMcpAICsharpFun.Tests/Chat/Tools/CompanionToolRecordingTests.cs`, `…/Tools/Recorded/companion-tools.json`,
`…/Tools/CompanionToolAnswerTests.cs`.

- [ ] Recording: `CompanionTools(1, edition)` for both editions, written as indented JSON (name, description, parameter schema) in order.
  `UPDATE_RECORDING=1` writes it; otherwise the test compares and names the first tool that differs. Prove it fails on a changed
  word and a changed order. A second test: no parameter named like a user id or `edition`.
- [ ] Answers through the current set, called as `AIFunction`: crafting (both editions, both kinds, 3 crafters in 2024, every
  error), `plan_level_up` (foreign id with and without class and level, no id and nothing else, level 0 and 20, `targetClass` alone),
  `ask_setting_lore` (foreign campaign falls back to the books), `build_encounter` (grouping, unknown difficulty is Medium).
- [ ] Pass twice. Commit.

### Task 2: The frame, crafting and the character tools

**Files:** create `Features/Chat/Tools/{ICompanionTool,CompanionToolContext,ToolEditions,ToolDifficulty,CompanionToolRegistration}.cs`
and `{CraftingTool,LevelUpTool,MulticlassTool,CharacterFeatureTool,BuildRecommendationTool,BuildCritiqueTool}.cs`; modify `CompanionToolset.cs`,
`Extensions/ChatExtensions.cs`, `ToolEditionTests.cs` and tests that build a `CompanionToolset`.

**Produces:**

```csharp
public sealed record CompanionToolContext(long UserId, DndVersion Edition, bool ExplicitEdition);
public interface ICompanionTool { AIFunction Create(CompanionToolContext ctx); }
public sealed class ToolEditions(CampaignRepository? campaigns = null)
{
    public Task<DndVersion> ForAsync(CompanionToolContext ctx, long? campaignId);   // explicit edition wins, else the campaign's, else the chat's
}
public static class ToolDifficulty { public static Difficulty Parse(string? text); }  // unknown = Medium
```

- [ ] Each class: `public const string Name`, `public const string Description`, `InvokeAsync(ctx, …, ct)` with the work, and `Create`
  wrapping it in a lambda with today's parameters. Until task 3 the set mixes classes and old lambdas in today's order.
- [ ] The crafting answers of task 1 also run against `CraftingTool` alone, created without any service.
- [ ] After every tool: recording unchanged, `McpParityTests`. Two commits: frame with crafting, then the five character tools.

### Task 3: The other tools; the set without lambdas

**Files:** create `Features/Chat/Tools/{RateEncounterTool,BuildEncounterTool,SessionPrepTool,RulesTool,SettingLoreTool,DowntimeTool,NpcTool,NpcPartyTool}.cs`;
modify `CompanionToolset.cs`, registration, tests.

- [ ] Encounter tools and session prep: the campaign's edition wins in the chat, an explicit one wins over MCP. Commit.
- [ ] Rules, lore, downtime, NPC, NPC party. Commit.
- [ ] `CompanionToolset(IEnumerable<ICompanionTool> tools)` only; test: the container returns the 14 in the recorded order. Commit.

### Task 4: Finish (coordinator)

- [ ] Full suite, build without warnings, app rebuilt; tools listed with a personal key and crafting called through MCP: the same 20
  tools; tasks ticked, change archived.
