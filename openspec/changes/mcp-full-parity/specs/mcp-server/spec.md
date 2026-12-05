# Spec Delta

## MODIFIED Requirements

### Requirement: MCP endpoint requires X-Mcp-Api-Key authentication
The server SHALL reject requests to `/mcp` that do not include a valid `X-Mcp-Api-Key` header. A valid key is either
the shared key (`Mcp:ApiKey`) or an active personal MCP key.

#### Scenario: Request without key is rejected

- **WHEN** a client sends a request to `/mcp` without the `X-Mcp-Api-Key` header
- **THEN** the server returns HTTP 401

#### Scenario: Request with wrong key is rejected

- **WHEN** a client sends a request to `/mcp` with an `X-Mcp-Api-Key` value that is neither the shared key nor an
  active personal key
- **THEN** the server returns HTTP 401

#### Scenario: Request with correct key is accepted

- **WHEN** a client sends a request to `/mcp` with the shared key or an active personal key
- **THEN** the request is forwarded to the MCP handler

## ADDED Requirements

### Requirement: Personal-key callers get every chat tool

For a personal-key caller, `/mcp` SHALL list and run every tool the chat offers a signed-in user — the lookup tools,
`search_web`, and the companion tools — built from the same functions as the chat, acting on the key owner's data
only. A shared-key caller SHALL see only the six lookup tools (`search_dnd`, `search_entities`, `list_entities`,
`get_entity`, `search_lore`, `search_web`). The chat's own tool names, descriptions and parameters SHALL be unchanged.

#### Scenario: Personal key lists companion tools

- **WHEN** a personal-key caller lists tools
- **THEN** the list includes `ask_rules`, `build_encounter`, `plan_level_up` and every other chat tool

#### Scenario: Shared key does not list companion tools

- **WHEN** a shared-key caller lists tools
- **THEN** the list contains only the six lookup tools

#### Scenario: Per-user tools stay owner-scoped

- **WHEN** a personal-key caller calls `critique_build` with a hero snapshot owned by another user
- **THEN** no data from that snapshot is returned

#### Scenario: Chat and MCP cannot drift

- **WHEN** a tool is added to the chat without an MCP counterpart or an edition classification
- **THEN** the parity test fails

### Requirement: MCP edition is explicit for core-book tools

For a personal-key caller, every tool SHALL accept an `edition` argument of `"2014"` or `"2024"`. On tools that can
answer from a core book (`ask_rules`, `search_dnd`, `search_entities`, `list_entities`, `build_encounter`,
`rate_encounter`, `plan_level_up`, `recommend_build`, `critique_build`, `resolve_character_feature`,
`multiclass_prerequisites`, `generate_npc`, `generate_npc_party`, `prep_session`,
`calculate_crafting`) it SHALL be required unless a `campaignId` argument, or a `heroSnapshotId` whose hero belongs to a campaign the caller owns, supplies that campaign's edition. It SHALL be
optional on `ask_setting_lore`, `search_lore`, `get_entity`, `search_web` and `plan_downtime` (its XGE/DMG sources are 2014-only, so no edition applies). Any value other than `"2014"` or
`"2024"` SHALL be rejected. An explicit `edition` SHALL win over an owned campaign's edition; the campaign only fills a missing one. A stateful MCP session SHALL be usable only by the caller that created it.

#### Scenario: Missing edition on a core-book tool

- **WHEN** a personal-key caller calls `ask_rules` without `edition`
- **THEN** the tool returns an error saying edition is required: "2014" or "2024"

#### Scenario: Campaign supplies the edition

- **WHEN** a personal-key caller calls `build_encounter` with a `campaignId` and no `edition`
- **THEN** the encounter uses the campaign's edition

#### Scenario: Bogus edition rejected

- **WHEN** a personal-key caller passes `edition` = `"2"`
- **THEN** the tool returns an error naming the allowed values

#### Scenario: Lore without edition

- **WHEN** a personal-key caller calls `ask_setting_lore` without `edition`
- **THEN** the tool answers normally
