# Tasks

Detailed, test-first steps live in `plan.md` (written next with superpowers:writing-plans).

## 1. Personal keys

- [ ] 1.1 `McpApiKey` entity, `AppDbContext` mapping, EF migration
- [ ] 1.2 `McpApiKeyRepository` (create / list / revoke / find active by hash / throttled touch) + Postgres tests
- [ ] 1.3 "MCP access" Blazor page + nav link

## 2. Authentication

- [ ] 2.1 `McpAuthMiddleware` accepts personal keys; caller identity (Service / User) available to tools
- [ ] 2.2 Tests: shared key, active personal key, revoked key, wrong key

## 3. Shared tool builder

- [ ] 3.1 Snapshot test of the chat's current tool list (names, descriptions, schemas)
- [ ] 3.2 Extract `BuildToolsAsync` into the shared builder; snapshot unchanged

## 4. MCP surface

- [ ] 4.1 Per-caller tool listing and calling (service → six lookups; user → full set)
- [ ] 4.2 Edition layer: required/optional classification, campaignId fallback, strict "2014"/"2024" parsing
- [ ] 4.3 Parity + classification tests; owner-scoping test over MCP

## 5. Docs and verification

- [ ] 5.1 `.http` + insomnia: personal-key MCP example; README/CLAUDE.md MCP section (lint-md)
- [ ] 5.2 Build 0 warnings; full suite green; live smoke: Claude-Desktop-style client lists and calls a companion tool
