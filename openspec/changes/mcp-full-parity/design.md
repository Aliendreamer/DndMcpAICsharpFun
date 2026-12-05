# Design

## Context

- `/mcp` is served by ModelContextProtocol.AspNetCore 1.3.0 (`AddMcpServer().WithHttpTransport().WithToolsFromAssembly()`),
  guarded by `McpAuthMiddleware`, which compares `X-Mcp-Api-Key` to `Mcp:ApiKey` (fixed-time). The `adminMcp` rate
  limit applies.
- MCP tools today: `DndMcpTools` (`search_lore`, `search_entities`, `list_entities`, `get_entity`, `search_dnd`) and
  `SearchWebTool` (`search_web`). Lookup tools take an optional `edition`.
- The chat is an MCP client over loopback (`McpToolsProvider`, shared key). `DndChatService.BuildToolsAsync(userId,
  allowWebSearch, edition)` takes the loopback tools (drops `search_lore`; drops `search_web` unless allowed) and, for
  a signed-in user, adds 14 in-process `AIFunctionFactory.Create` tools that close over `uid` and the turn's edition:
  `resolve_character_feature`, `multiclass_prerequisites`, `rate_encounter`, `build_encounter`, `plan_level_up`,
  `recommend_build`, `critique_build`, `ask_setting_lore`, `ask_rules`, `plan_downtime`, `calculate_crafting`,
  `generate_npc`, `generate_npc_party`, `prep_session`. `EditionPinnedTools.Pin` then forces `edition` on the lookup
  tools. Campaign-scoped tools use `ToolEditionAsync` (the campaign's edition wins over the chat's).
- SEC-08: per-user tools are deliberately not on the shared-key surface; ownership is enforced in `*ForUserAsync`.
- Users and sign-in: cookie auth, `UserRepository`, `AppDbContext` (Postgres, EF migrations at startup).

## Goals / Non-Goals

**Goals:** a personal-key MCP client can do everything the chat can; per-user tools act only on the key owner's data;
edition is never guessed for core-book answers over MCP; the chat is unchanged; chat and MCP tools cannot drift.

**Non-Goals:** MCP OAuth (roadmap 2a); MCP events/notifications (roadmap 2a); changing the chat to call companion
tools over MCP; changing the shared key's surface; per-key scopes/permissions; key expiry.

**Anti-goals:** any change that moves the pinned chat eval (tool names/descriptions/parameters as the chat sees them
must stay byte-identical); a personal key reaching another user's heroes/campaigns.

## Approaches (decided with the owner)

1. **Shared tool list (CHOSEN).** Extract the tool list into one builder; the chat uses it as now; MCP serves the same
   `AIFunction`s per call for the key's user. One definition per tool, no drift, chat untouched.
2. Separate hand-written `[McpServerTool]` wrappers over the same services + a parity test. Rejected: two copies of
   every description/parameter list; the `= null` optional-binding lesson shows such copies diverge.
3. The chat calls everything over MCP. Rejected: changes how the chat calls every tool, needs a GPU eval re-run and
   risks qwen3 tool-calling fixes, for no new ability.

Identity options considered: **personal keys (CHOSEN)**; shared key + username argument (rejected: anyone with the key
acts as anyone); full MCP OAuth (deferred to roadmap 2a: an authorization server and token flows is out of proportion
now). Edition options: **explicit `edition` argument (CHOSEN)**; a default edition stored per key (rejected: cannot
switch mid-conversation).

## Decisions

### D1. Personal keys

- Table `McpApiKeys`: `Id`, `UserId` (FK, cascade delete), `Name` (user label, required, ≤ 100), `KeyHash` (SHA-256
  hex of the full key, unique index), `Prefix` (first characters, shown in the list to tell keys apart), `CreatedAt`,
  `LastUsedAt` (nullable), `RevokedAt` (nullable). EF migration applied at startup like the others.
- Key format: `dndmcp_` + 32 random bytes (base64url) from `RandomNumberGenerator`. Shown once on creation; never
  retrievable afterwards. SHA-256 (not a slow KDF) is adequate for 256-bit random secrets.
- `McpApiKeyRepository` (via `IDbContextFactory<AppDbContext>`): create (returns the plaintext once), list for a user,
  revoke (only the owner's key; sets `RevokedAt`), find active by hash, touch `LastUsedAt` (throttled, e.g. at most
  once a minute per key, so every MCP request does not write).
- Revoked keys stay listed as revoked (audit), never authenticate again.

### D2. "MCP access" page

- Signed-in Blazor page (e.g. `/mcp-access`), nav link. Create (name → key shown once with copy button and a
  ready-to-paste client config snippet: URL + header), list (name, prefix, created, last used, revoked), revoke with
  confirm. Follows the existing visual design system and the no-page-scroll rule (only the list scrolls).

### D3. Authentication

- `McpAuthMiddleware`: shared key match → caller kind **Service** (as today). Otherwise hash the header and look up an
  active personal key → caller kind **User** with its `UserId`. Otherwise 401. Fixed-time compare for the shared key
  stays; the personal lookup is by hash (unique index).
- The caller is put on the request (`HttpContext.Items` or a `ClaimsPrincipal`) and read through a small scoped
  `IMcpCaller` service. The builder picks the mechanism.
- Rate limiting unchanged (`adminMcp`).

### D4. Shared tool builder

- New `CompanionToolset` (name is the builder's call) builds the list `BuildToolsAsync` builds today: input = lookup
  tools, `userId`, `allowWebSearch`, edition context; output = `List<AITool>`. `DndChatService.BuildToolsAsync`
  becomes a call to it. Behaviour-neutral: a test asserts the chat's resulting tool names, descriptions and JSON
  schemas are identical before/after (snapshot of the current list).
- Edition context for a tool call: the chat passes the turn's edition (today's behaviour). MCP passes the call's
  `edition` argument (D5). `ToolEditionAsync` (campaign edition first) stays as is.

### D5. MCP surface per caller kind

- **Service caller:** exactly today's six lookup tools (static, `WithToolsFromAssembly`).
- **User caller:** the full chat tool set for that user (lookups + `search_web` + 14 companion tools), served via the
  SDK's per-request tool listing/calling hooks (list-tools / call-tool handlers or filters; `McpServerTool.Create(AIFunction)`
  adapts an `AIFunction`). The builder picks the exact SDK API in 1.3.0; the requirement is that `tools/list` and
  `tools/call` for a user caller reflect the user-scoped set, and for a service caller the static six.
- **Edition argument (MCP-only layer, chat schemas untouched):** for a user caller each tool's MCP schema gets an
  `edition` string parameter (`"2014"` | `"2024"`), and a thin delegating wrapper consumes it before invoking the
  shared function. Classification:
  - REQUIRED (core-book tools): `ask_rules`, `search_dnd`, `search_entities`, `list_entities`, `build_encounter`,
    `rate_encounter`, `plan_level_up`, `recommend_build`, `critique_build`, `resolve_character_feature`,
    `multiclass_prerequisites`, `generate_npc`, `generate_npc_party`, `prep_session`,
    `calculate_crafting`.
  - Exception: when the call carries a `campaignId`, or a `heroSnapshotId` whose hero belongs to a campaign, that
    campaign's edition fills a missing `edition` (as in the chat). A campaign the caller does not own never supplies an
    edition: a missing `edition` is then the usual "edition is required" error.
  - Every REQUIRED tool honours the edition: that is delivered first by the separate change
    `edition-aware-companion-tools` (owner decision B, 2026-12-05). This change depends on it.
  - OPTIONAL: `ask_setting_lore`, `search_lore`, `get_entity`, `search_web`, `plan_downtime` (2014-only sources).
  - Missing where required (and no `campaignId`) → tool error result `edition is required: "2014" or "2024"`.
    Any other value → tool error naming the two allowed values (do NOT use `Enum.TryParse`: it accepts bare numbers).
  - Lookup tools already accept `edition`; for them the wrapper only enforces required-ness.
- Where a companion tool does not take edition today (e.g. `ask_rules` takes the turn's edition by closure), the user
  caller's tool is built with the call's edition — i.e. the shared builder is invoked per call (or per edition) for
  MCP. The builder decides between per-call construction and per-edition caching.
- `search_lore` stays offered to MCP user callers (the chat drops it only because qwen3 over-prefers it).

### D6. Parity guard

- A test builds the chat's tool set and the MCP user-caller tool set and asserts the same tool names, and that each
  MCP tool's schema equals the chat's plus only the `edition` parameter. A test lists every chat tool name in exactly
  one of the REQUIRED/OPTIONAL edition lists, so a new chat tool cannot ship unclassified.

## Risks / Trade-offs

- **Chat regression.** Mitigated by D4's byte-identical snapshot test; no GPU eval needed when it passes.
- **SDK API fit.** Per-request tool lists depend on ModelContextProtocol 1.3.0 hooks; if unavailable as hoped, fall
  back to registering all tools statically and having each user-only tool reject service callers — tools/list for a
  service caller must still show only the six (filter).
- **Key leakage.** A leaked personal key acts as its user until revoked; mitigated by revoke, last-used visibility,
  hashing at rest. No expiry (non-goal).
- **Descriptions written for the chat** ("the signed-in user's OWN campaign") read fine for an MCP client acting as
  the key's user; not rewritten (anti-goal: chat byte-identity).

## Builder-check answers (2026-12-05)

- **Lookup source for user callers:** the six static MCP tools (`DndMcpTools`, `SearchWebTool`) as registered today,
  plus the per-user companion tools. The MCP server never calls itself over loopback; the shared builder takes the
  lookup tools as an input, and the MCP path passes the in-process static tools (or lists them statically and adds
  only the companion tools per user).
- **Parity / snapshot baseline:** the chat's tool list for a signed-in user with `allowWebSearch = true`. The snapshot
  test also covers `allowWebSearch = false` and `userId = null`. `search_lore` is the one deliberate MCP-only extra.
- **`search_web`:** always offered to personal-key callers; the client decides.
- **Key checks:** authentication runs on every HTTP request and caller identity is read per request (never captured
  at session initialize), so a revoked key stops working immediately, including mid-session.
- **Error shape:** a missing/invalid edition returns a tool result with `IsError = true` and the message; it never
  throws out of the server.
- **Migration:** standard EF migration; Respawn resets every table, nothing extra to register.

## Left to the builder

Exact SDK hook, caller-passing mechanism, class/page names, key prefix length, `LastUsedAt` throttle interval, nav
placement, test layout.
