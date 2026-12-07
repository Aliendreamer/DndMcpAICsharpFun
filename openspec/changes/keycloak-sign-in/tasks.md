# Tasks

## 1. Spike and realm

- [ ] 1.1 Spike against the live PCC Keycloak 26.0 with a throwaway realm: can Claude Code (and Claude Desktop if available) discover metadata, get a client id (dynamic registration vs pre-registered public `dnd-mcp`), sign in, and call a tool? Record the result in design.md (verify: written result names the working client-id route per client)
- [ ] 1.2 Add `harness/keycloak/Dnd-realm.json` to PersonalCommandCenter (realm `Dnd`, `dnd-web` confidential client, `dnd-admin` role, MCP audience mapper, MCP client setup from 1.1) and commit it there (verify: after Keycloak restart, the realm's discovery document loads at `http://keycloak.pcc.localhost/realms/Dnd/.well-known/openid-configuration`)

## 2. Users

- [ ] 2.1 `User` gets `KeycloakSubject` (unique, nullable) + `Email`; drop `PasswordHash` + `IsAdmin`; migration deletes existing users; repository upsert-by-subject (verify: persistence tests for create/reuse/update pass)
- [ ] 2.2 Seed `eval` service user at startup; `IEvalUserResolver` uses it; remove `test` seed (verify: eval resolver test on a fresh DB)

## 3. Web sign-in

- [ ] 3.1 `AddDndAuthentication`: cookie default + OIDC (`Keycloak` options) + role mapping + local user upsert on token validation; `/login` and `/logout` endpoints; delete `Login.razor`, `Register.razor`, `PasswordHasher` and their tests; `Admin` policy = role `dnd-admin` (verify: unit tests for claim mapping and policy; build 0 warnings)

## 4. MCP sign-in

- [ ] 4.1 JWT bearer + MCP SDK metadata scheme; `McpAuthMiddleware` key-then-token order; 401 challenge with `resource_metadata` (verify: Testcontainers Keycloak tests — valid token, wrong audience, wrong issuer, expired, no credentials, personal key, service key, metadata document)

## 5. Contracts, config, docs

- [ ] 5.1 `Keycloak` config section + startup discovery warning; compose `extra_hosts` for `keycloak.pcc.localhost` (verify: app starts with Keycloak down and logs the warning)
- [ ] 5.2 `DndMcpAICsharpFun.http` + `dnd-mcp-api.insomnia.json` for the new/changed routes; `CLAUDE.md` + `README.md` (verify: every new route has an example; `pnpm lint:md` 0 errors)

## 6. Verification

- [ ] 6.1 Full gates: build 0 warnings, full suite green, scoped `dotnet format --verify-no-changes` (verify: command output)
- [ ] 6.2 Live check on the rebuilt container: Playwright sign-in through Keycloak lands on the app, `/review` follows `dnd-admin`, logout ends the session; an MCP client from 1.1 signs in and calls a tool (verify: screenshots + tool result)

## Workflow follow-up

- Commit to main; commit the realm file in PersonalCommandCenter.
- `openspec archive keycloak-sign-in -y`; run `skill-optimizer`; update roadmap memory.
