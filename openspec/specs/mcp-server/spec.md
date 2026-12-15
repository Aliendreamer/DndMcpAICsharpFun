# mcp-server Specification

## Purpose
TBD - created by archiving change mcp-retrieval-tools. Update Purpose after archive.

## Requirements

### Requirement: MCP endpoint is available at /mcp
The server SHALL expose a Streamable HTTP MCP endpoint at `/mcp` using the `ModelContextProtocol.AspNetCore` SDK.

#### Scenario: MCP endpoint responds to initialize

- **WHEN** a client sends a valid MCP `initialize` request to `/mcp`
- **THEN** the server responds with its capabilities and the list of available tools

### Requirement: MCP endpoint requires X-Mcp-Api-Key authentication
The server SHALL reject requests to `/mcp` that carry neither a valid `X-Mcp-Api-Key` header nor a valid Keycloak bearer token. A valid key is either the shared key (`Mcp:ApiKey`) or an active personal MCP key; a present key header is checked first. A valid token is a `Dnd`-realm access token whose signature, issuer, lifetime and audience (`Keycloak:McpAudience`) all validate; it acts as the local user of its `sub`. A rejected request SHALL get HTTP 401 with `WWW-Authenticate: Bearer resource_metadata="<app>/.well-known/oauth-protected-resource"`.

#### Scenario: Request without key is rejected

- **WHEN** a client sends a request to `/mcp` with no key header and no bearer token
- **THEN** the server returns HTTP 401 with a `WWW-Authenticate` header naming the resource metadata URL

#### Scenario: Request with wrong key is rejected

- **WHEN** a client sends a request to `/mcp` with an `X-Mcp-Api-Key` value that is neither the shared key nor an active personal key
- **THEN** the server returns HTTP 401

#### Scenario: Request with correct key is accepted

- **WHEN** a client sends a request to `/mcp` with the shared key or an active personal key
- **THEN** the request is forwarded to the MCP handler

#### Scenario: Valid Keycloak token is accepted as its user

- **WHEN** a client sends a request to `/mcp` with a valid `Dnd`-realm token for the MCP audience
- **THEN** the request is handled as the local user of the token's `sub`, with the same tools a personal key of that user gets

#### Scenario: Token for another audience, issuer, or past expiry is rejected

- **WHEN** the bearer token's audience is not `Keycloak:McpAudience`, or its issuer is not the `Dnd` realm, or it has expired
- **THEN** the server returns HTTP 401

### Requirement: MCP key is configured separately from the admin key
The server SHALL read the MCP API key from `Mcp:ApiKey` in configuration, independent of `Admin:ApiKey`.

#### Scenario: Dev key is configured in Development environment

- **WHEN** the server starts in the Development environment
- **THEN** `Mcp:ApiKey` is set to a non-empty dev value in `appsettings.Development.json`

### Requirement: New tool files are discovered automatically
The server SHALL use `WithToolsFromAssembly()` so any class decorated with `[McpServerTool]` in the assembly is registered without manual wiring.

#### Scenario: Adding a new tool file requires no Program.cs change

- **WHEN** a new file with `[McpServerTool]` methods is added to `Features/Mcp/`
- **THEN** those tools appear in the MCP tools list with no other code changes

### Requirement: Personal-key callers get every chat tool

For a personal-key caller, `/mcp` SHALL list and run every tool the chat offers a signed-in user — the lookup tools,
`search_web`, and the companion tools — built from the same functions as the chat, acting only on data the key owner
may access under the campaign permission matrix (their own heroes and campaigns, and campaigns they are a member of,
by role). A shared-key caller SHALL see only the six lookup tools (`search_dnd`, `search_entities`, `list_entities`,
`get_entity`, `search_lore`, `search_web`) and SHALL have no campaign access. The chat's own tool names, descriptions
and parameters SHALL be unchanged except where a description names who may use a `campaignId` or `heroSnapshotId`.

#### Scenario: Personal key lists companion tools

- **WHEN** a personal-key caller lists tools
- **THEN** the list includes `ask_rules`, `build_encounter`, `plan_level_up` and every other chat tool

#### Scenario: Shared key does not list companion tools

- **WHEN** a shared-key caller lists tools
- **THEN** the list contains only the six lookup tools

#### Scenario: Per-user tools stay owner-scoped

- **WHEN** a personal-key caller calls `critique_build` with a hero snapshot of another user that is not in a campaign where the caller is Owner or Co-DM
- **THEN** no data from that snapshot is returned

#### Scenario: Chat and MCP cannot drift

- **WHEN** a tool is added to the chat without an MCP counterpart or an edition classification
- **THEN** the parity test fails

### Requirement: MCP edition is explicit for core-book tools

For a personal-key caller, every tool SHALL accept an `edition` argument of `"2014"` or `"2024"`. On tools that can
answer from a core book (`ask_rules`, `search_dnd`, `search_entities`, `list_entities`, `build_encounter`,
`rate_encounter`, `plan_level_up`, `recommend_build`, `critique_build`, `resolve_character_feature`,
`multiclass_prerequisites`, `generate_npc`, `generate_npc_party`, `prep_session`,
`calculate_crafting`) it SHALL be required unless a `campaignId` of a campaign the caller may use (Owner, Co-DM or
Player), or a `heroSnapshotId` the caller may use (their own hero, or any hero in a campaign where they are Owner or
Co-DM) whose hero belongs to a campaign, supplies that campaign's edition. It SHALL be
optional on `ask_setting_lore`, `search_lore`, `get_entity`, `search_web` and `plan_downtime` (its XGE/DMG sources are 2014-only, so no edition applies). Any value other than `"2014"` or
`"2024"` SHALL be rejected. An explicit `edition` SHALL win over the campaign's edition; the campaign only fills a missing one. A stateful MCP session SHALL be usable only by the caller that created it.

#### Scenario: Missing edition on a core-book tool

- **WHEN** a personal-key caller calls `ask_rules` without `edition`
- **THEN** the tool returns an error saying edition is required: "2014" or "2024"

#### Scenario: Campaign supplies the edition

- **WHEN** a personal-key caller calls `build_encounter` with a `campaignId` of a campaign where they are Owner, Co-DM or Player and no `edition`
- **THEN** the encounter uses the campaign's edition

#### Scenario: Bogus edition rejected

- **WHEN** a personal-key caller passes `edition` = `"2"`
- **THEN** the tool returns an error naming the allowed values

#### Scenario: Lore without edition

- **WHEN** a personal-key caller calls `ask_setting_lore` without `edition`
- **THEN** the tool answers normally

### Requirement: MCP advertises protected-resource metadata
The server SHALL serve `GET /.well-known/oauth-protected-resource` without authentication, naming `Keycloak:McpAudience` as `resource` and the `Dnd` realm as its authorization server. The `resource` value SHALL come from configuration, never from the request host.

#### Scenario: Metadata names the realm

- **WHEN** a client fetches `/.well-known/oauth-protected-resource`
- **THEN** the JSON lists the `Dnd` realm URL under `authorization_servers` and the configured audience as `resource`
