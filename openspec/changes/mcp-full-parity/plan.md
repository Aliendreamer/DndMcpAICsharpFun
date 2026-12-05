# MCP Full Parity Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** A personal-key MCP caller gets every tool the chat has (lookups, `search_web`, 14 companion tools), acting
as the key's user, with an explicit `edition`; the shared key and the chat stay exactly as they are.

**Architecture:** Personal keys (hashed, revocable) identify a user in `McpAuthMiddleware`; a scoped `IMcpCaller`
exposes Service/User per HTTP request. The chat's tool list moves into a shared `CompanionToolset`. MCP
`tools/list` / `tools/call` filters (ModelContextProtocol 1.3.0 `AddListToolsFilter` / `AddCallToolFilter`) add the
user's companion tools (via `McpServerTool.Create(AIFunction)`) and enforce the edition rules.

**Tech Stack:** .NET 10, ModelContextProtocol(.AspNetCore) 1.3.0, Microsoft.Extensions.AI 9.7, EF Core/Npgsql,
Blazor Server, xUnit + FluentAssertions + NSubstitute, Testcontainers Postgres.

**Spec:** `openspec/changes/mcp-full-parity/design.md` (incl. "Builder-check answers") and
`specs/mcp-server/spec.md`, `specs/mcp-personal-keys/spec.md` — read before each task.

## Global Constraints

- Warnings are errors; `dotnet build` 0 warnings. Edit `.cs`/`.razor` with Serena tools only (project rule). Work on
  `main`, commit per task.
- The chat's tool names, descriptions and JSON schemas stay byte-identical (snapshot test, Task 3).
- Shared-key callers see exactly the six lookup tools (`search_dnd`, `search_entities`, `list_entities`,
  `get_entity`, `search_lore`, `search_web`), unchanged.
- Edition values accepted over MCP: exactly `"2014"` or `"2024"`; never `Enum.TryParse` (accepts bare numbers).
- REQUIRED-edition tools: `ask_rules`, `search_dnd`, `search_entities`, `list_entities`, `build_encounter`,
  `rate_encounter`, `plan_level_up`, `recommend_build`, `critique_build`, `resolve_character_feature`,
  `multiclass_prerequisites`, `generate_npc`, `generate_npc_party`, `prep_session`,
  `calculate_crafting`. OPTIONAL: `ask_setting_lore`, `search_lore`, `get_entity`, `search_web`, `plan_downtime` (2014-only sources).
- Missing required edition (and no owned `campaignId` / `heroSnapshotId` campaign to supply it) → tool result with
  `IsError = true` and text `edition is required: "2014" or "2024"`. Bad value → `IsError = true`, text naming both values.
- Personal key format `dndmcp_` + 32 random bytes base64url (`RandomNumberGenerator`); store SHA-256 hex only.
- Auth runs per HTTP request; identity is never captured at session initialize.
- Any HTTP route change updates `DndMcpAICsharpFun.http` and `dnd-mcp-api.insomnia.json` (repo rule); markdown edits
  pass `pnpm lint:md`.
- `dotnet` commands need `dangerouslyDisableSandbox: true`; persistence tests need Docker.

## Review Focus

- A revoked key used mid-session (same `Mcp-Session-Id`) → 401 on the next request. Test in Task 2.
- A personal-key caller passes another user's `campaignId` with no `edition` → "edition is required" error, not the
  other campaign's edition, and no data. Test in Task 4.
- `edition` sent as `2014` (JSON number) or `"Edition2014"` → rejected with the allowed-values message. Test in Task 4.
- A shared-key caller calls a companion tool by name (not listed) → error, no execution. Test in Task 4.
- Chat with `allowWebSearch=false` and anonymous chat (`userId` null) → tool lists identical to before. Test in Task 3.

---

### Task 1: Personal key storage

**Files:**
- Create: `Domain/McpApiKey.cs`, `Features/Mcp/McpApiKeyRepository.cs`, EF migration `AddMcpApiKeys` under the
  existing migrations folder
- Modify: `Infrastructure/Persistence/AppDbContext.cs` (DbSet + mapping), DI registration next to the other repositories
- Test: `DndMcpAICsharpFun.Tests/Persistence/McpApiKeyRepositoryTests.cs`

**Interfaces:**
- Produces: entity `McpApiKey { long Id; long UserId; string Name; string KeyHash; string Prefix; DateTimeOffset CreatedAt; DateTimeOffset? LastUsedAt; DateTimeOffset? RevokedAt }`
  (FK to users, cascade delete; unique index on `KeyHash`; `Name` required, max 100).
- `McpApiKeyRepository` (uses `IDbContextFactory<AppDbContext>`):
  `Task<(McpApiKey Key, string Plaintext)> CreateAsync(long userId, string name)`;
  `Task<IReadOnlyList<McpApiKey>> ListAsync(long userId)` (newest first, revoked included);
  `Task<bool> RevokeAsync(long keyId, long userId)` (false if not the owner's or already revoked);
  `Task<McpApiKey?> FindActiveByPlaintextAsync(string plaintext)` (hashes, matches non-revoked);
  `Task TouchAsync(long keyId)` (sets `LastUsedAt` only if null or older than 1 minute).
  Static `string Hash(string plaintext)` (SHA-256 lowercase hex). `Prefix` = first 12 chars of the plaintext.

- [ ] **Step 1: Failing tests:** create returns a plaintext starting `dndmcp_` whose hash is stored and plaintext is
  not; `FindActiveByPlaintextAsync` finds it; after `RevokeAsync` it returns null; user B cannot revoke user A's key
  (returns false, key still active); `ListAsync(A)` excludes B's keys; `TouchAsync` twice within a minute writes once.
- [ ] **Step 2: Run** `--filter "FullyQualifiedName~McpApiKeyRepositoryTests"` — FAIL.
- [ ] **Step 3: Implement** entity, mapping, migration (`dotnet ef migrations add AddMcpApiKeys` per the project's
  existing migration workflow), repository.
- [ ] **Step 4: Run** — PASS; full suite. **Commit** `feat(mcp): personal MCP key storage`.

### Task 2: Authentication by personal key

**Files:**
- Modify: `Features/Mcp/McpAuthMiddleware.cs`; DI in `Program.cs` / `Extensions/*`
- Create: `Features/Mcp/McpCaller.cs`
- Test: `DndMcpAICsharpFun.Tests/Mcp/McpAuthMiddlewareTests.cs`

**Interfaces:**
- Consumes: Task 1 repository.
- Produces: `public enum McpCallerKind { Service, User }`; `public sealed record McpCallerInfo(McpCallerKind Kind, long? UserId)`;
  scoped `IMcpCaller { McpCallerInfo? Current { get; } }` reading `HttpContext.Items["McpCaller"]` (set by the
  middleware) through `IHttpContextAccessor`.

- [ ] **Step 1: Failing tests (TestServer):** shared key → handler sees `Service`; active personal key → `User` with
  its user id and `LastUsedAt` touched; revoked key → 401; unknown key → 401; missing header → 401; two consecutive
  requests where the key is revoked between them → second is 401.
- [ ] **Step 2: Run** — FAIL. **Step 3: Implement** (shared key keeps the fixed-time compare; personal lookup by
  hash). **Step 4: Run** — PASS; full suite. **Commit** `feat(mcp): personal keys authenticate as their user`.

### Task 3: Shared companion toolset

**Files:**
- Create: `Features/Chat/CompanionToolset.cs`
- Modify: `Features/Chat/DndChatService.cs` (`BuildToolsAsync` delegates; constructor drops the dependencies that
  move), DI registration
- Test: `DndMcpAICsharpFun.Tests/Chat/ChatToolSnapshotTests.cs` + snapshot file(s) under the test project

**Interfaces:**
- Produces: `public sealed class CompanionToolset` (DI scoped/singleton per its dependencies) with
  `Task<List<AITool>> BuildAsync(IReadOnlyList<AITool> lookupTools, long? userId, bool allowWebSearch, DndVersion edition, CancellationToken ct)`
  — returns exactly what `BuildToolsAsync` returns today (the `search_lore` / `search_web` filtering stays in it), and
  `IReadOnlyList<AITool> CompanionTools(long userId, DndVersion edition)` returning only the 14 companion functions.
  `ToolEditionAsync` moves with it (keep it `internal static`).

- [ ] **Step 1: Snapshot test FIRST, on the unchanged code:** for (userId set, web on), (userId set, web off),
  (userId null, web on) capture each tool's name, description and `JsonSchema` text; write the snapshot file and
  assert equality. Run — PASS on current code. Commit the test: `test(chat): snapshot of the chat's tool list`.
- [ ] **Step 2: Extract** `CompanionToolset`; `DndChatService` uses it.
- [ ] **Step 3: Run** the snapshot test + `--filter "FullyQualifiedName~Chat"` — PASS unchanged (no snapshot edits).
- [ ] **Step 4: Full suite. Commit** `refactor(chat): companion tools built by a shared CompanionToolset`.

### Task 4: MCP surface per caller, with edition rules

**Files:**
- Create: `Features/Mcp/McpEditionRules.cs`, `Features/Mcp/McpCallerTools.cs`
- Modify: `Program.cs` (`AddMcpServer()` gets `.AddListToolsFilter(...)` / `.AddCallToolFilter(...)`, or the
  equivalent `WithListToolsHandler`/`WithCallToolHandler` in ModelContextProtocol 1.3.0 — check the package XML docs)
- Test: `DndMcpAICsharpFun.Tests/Mcp/McpParityTests.cs`

**Interfaces:**
- Consumes: Task 2 `IMcpCaller`, Task 3 `CompanionToolset.CompanionTools`, Task 1 of `edition-aware-companion-tools`
  `HeroRepository.GetSnapshotWithEditionForUserAsync`, `CampaignRepository.GetByIdAsync(id, userId)`.
- Produces: `McpEditionRules`: `static IReadOnlySet<string> Required`, `static IReadOnlySet<string> Optional`
  (the constraint lists verbatim); `static bool TryParse(JsonElement? value, out DndVersion edition, out string? error)`
  (only JSON strings `"2014"`/`"2024"`); `Task<(DndVersion? Edition, string? Error)> ResolveAsync(string toolName, IReadOnlyDictionary<string, JsonElement> args, long userId, CancellationToken ct)`
  (explicit edition → owned `campaignId` → owned `heroSnapshotId`'s campaign → error if required, else null).
- Behaviour: list filter — Service: `next` unchanged; User: `next` result + the 14 companion tools (schemas with an
  added `edition` string property, `enum ["2014","2024"]`, listed in `required` for REQUIRED tools; the lookup tools'
  existing `edition` property marked required for REQUIRED ones). Call filter — Service calling a companion name →
  `IsError` "unknown tool"; User → resolve edition (error result if it fails), then for companion tools build
  `CompanionTools(userId, edition)`, find by name, invoke via `McpServerTool.Create(fn)` (remove `edition` from the
  arguments before invoking); for lookup tools set the resolved edition on the arguments and call `next`.

- [ ] **Step 1: Failing tests** (in-process MCP client against TestServer, or the filters invoked directly — pick the
  project's existing MCP test pattern in `DndMcpAICsharpFun.Tests/Mcp`): shared key lists exactly the six; personal key
  lists six + 14 with `edition` required on REQUIRED tools only; every chat tool name is in `Required ∪ Optional`
  (classification guard) and every chat tool is listed for a user caller (parity guard); `ask_rules` without edition →
  the required-error; with `"2024"` → runs with 2024; `edition: 2014` (number) and `"Edition2014"` → allowed-values
  error; `build_encounter` with own `campaignId` and no edition → campaign's edition; another user's `campaignId` and
  no edition → required-error; `critique_build` with another user's snapshot → no data (ownership); shared key calling
  `ask_rules` → error, service not invoked; `ask_setting_lore` without edition → runs.
- [ ] **Step 2: Run** `--filter "FullyQualifiedName~McpParity"` — FAIL.
- [ ] **Step 3: Implement.**
- [ ] **Step 4: Run** — PASS; full suite. **Commit** `feat(mcp): personal-key callers get every chat tool with an explicit edition`.

### Task 5: "MCP access" page

**Files:**
- Create: `CompanionUI/Pages/McpAccess.razor` (route `/mcp-access`, `[Authorize]`)
- Modify: `CompanionUI/Layout/MainLayout.razor` (nav link "MCP access"), `wwwroot/app.css` (only if the existing
  tokens/classes don't cover it)
- Test: `DndMcpAICsharpFun.Tests/Mcp/McpAccessPageTests.cs` only if the project has a component-test pattern;
  otherwise the repository tests (Task 1) cover the logic and Step 3 is a Playwright smoke.

**Interfaces:**
- Consumes: Task 1 repository; signed-in user id the way other pages get it (see `Heroes.razor`).

- [ ] **Step 1: Implement** create (name input → key shown once with a copy button and a config snippet:
  URL `http://localhost:5101/mcp` + header `X-Mcp-Api-Key: <key>`), list (name, prefix, created, last used, revoked),
  revoke with confirm. Existing visual design tokens; the window never scrolls — only the key list scrolls.
- [ ] **Step 2: Build** 0 warnings; full suite.
- [ ] **Step 3: Commit** `feat(ui): MCP access page for personal keys`.

### Task 6: Docs and live verification

**Files:**
- Modify: `DndMcpAICsharpFun.http`, `dnd-mcp-api.insomnia.json` (a `/mcp` `tools/list` example with a personal key,
  kept in sync), `README.md` / `CLAUDE.md` MCP section (personal keys, edition rule)

- [ ] **Step 1: Update** the two API files and the docs; run `pnpm lint:md` — `0 error(s)`.
- [ ] **Step 2: Commit** `docs(mcp): personal keys and full tool parity`.
- [ ] **Step 3 (controller, live):** rebuild the container; create a key on `/mcp-access`; `tools/list` with it shows
  20 tools; call `ask_rules` with and without `edition`; shared key still shows six.
