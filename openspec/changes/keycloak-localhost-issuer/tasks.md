# Tasks

## 1. Backchannel rewrite in the app

- [x] 1.1 `Keycloak:BackchannelUrl` option, rewrite handler shared by OIDC, JwtBearer and the discovery check, Authority default `http://localhost:8180/realms/Dnd`, compose env (verify: new tests against a test realm whose Frontend URL differs from the container address — accepted with backchannel, 401 without; metadata shows the Authority; existing auth tests green; build 0 warnings)

## 2. PersonalCommandCenter and live realm

- [x] 2.1 Traefik `:8180` entrypoint + router to Keycloak; `Dnd-realm.json` `frontendUrl`; live realm attribute via admin API (verify: `http://localhost:8180/realms/Dnd/.well-known/openid-configuration` issuer is `http://localhost:8180/realms/Dnd`; other realms' issuers unchanged)

## 3. Docs and live check

- [x] 3.1 `CLAUDE.md`, `README.md`, dev-flow line; `pnpm lint:md` 0 errors
- [x] 3.2 Rebuilt container: web sign-in, `/review`, logout; personal key; `claude mcp login dnd` then a `search_dnd` call with the Keycloak token; Claude Desktop (owner-assisted) — result in `design.md`
