# Proposal

## Why

The MCP server (`/mcp`) only offers six lookup tools (`search_dnd`, `search_entities`, `list_entities`, `get_entity`,
`search_lore`, `search_web`). Everything that makes the app a companion — rules rulings, encounters, hero coaching,
NPCs, session prep, downtime and crafting — exists only inside the built-in chat, as 14 in-process tools. An outside
MCP client (Claude Desktop, etc.) can look things up but cannot do anything else. The owner wants the MCP server to
do everything the app can do.

Half of those tools read the caller's own heroes and campaigns, and the server only knows one shared key, so it
cannot tell who is calling (SEC-08 keeps per-user tools off the shared-key surface for that reason).

## What Changes

- **Personal MCP keys.** A signed-in user creates, lists and revokes named personal keys on a new "MCP access" page.
  A personal key sent as `X-Mcp-Api-Key` identifies its user. Only a hash is stored; the key is shown once.
- **Full tool parity for personal keys.** The chat's tool list moves into one shared builder. A personal-key MCP
  caller gets every chat tool (the 14 companion tools plus the lookups and `search_web`), built for that user, from
  the same functions the chat uses — same names, parameters, descriptions and behaviour.
- **Edition is explicit over MCP.** MCP calls carry an `edition` argument (`"2014"` / `"2024"`). It is REQUIRED on
  every tool that can answer from a core book (PHB/DMG/MM exist in both editions), unless a `campaignId` supplies the
  campaign's edition. It is optional on `ask_setting_lore`, `search_lore`, `get_entity` and `search_web`.
- **The shared key is unchanged.** `Mcp:ApiKey` keeps serving the six lookup tools only (the chat's loopback client),
  with today's optional edition. The chat's behaviour and tool definitions do not change.
- **Parity guard.** A test fails when a chat tool has no MCP counterpart.

## Capabilities

### New Capabilities

- `mcp-personal-keys`: personal, revocable, per-user MCP keys and their management page.

### Modified Capabilities

- `mcp-server`: authentication accepts personal keys as well as the shared key; a personal key exposes the full tool
  set with explicit edition.

## Impact

- New table + EF migration (`McpApiKeys`), repository, Blazor page + nav link.
- `McpAuthMiddleware` (personal-key lookup, caller identity), MCP server registration in `Program.cs`.
- `DndChatService.BuildToolsAsync` extracted into a shared tool builder (behaviour-neutral for the chat).
- `DndMcpAICsharpFun.http` / `dnd-mcp-api.insomnia.json`: a personal-key MCP example.
- Docs: README/CLAUDE.md MCP section (markdownlint).
