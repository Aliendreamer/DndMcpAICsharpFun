# Tasks

## 1. Change password in the app

- [ ] 1.1 Test first: `/account/password` challenges OIDC with `kc_action=UPDATE_PASSWORD` and a safe return URL; an unsafe return URL falls back to `/`; an anonymous call goes to sign-in; a viewing principal is refused with the look-only message; plain `/login` carries no `kc_action`
- [ ] 1.2 Endpoint and `OnRedirectToIdentityProvider` / `OnRemoteFailure` handling (D3)
- [ ] 1.3 Sidebar "Change password" link, hidden while viewing (bUnit test)
- [ ] 1.4 `.http` and Insomnia entries

## 2. Realm profile and theme (scriptsRepo)

- [ ] 2.1 `keycloak-themes/dnd/login`: theme.properties, `template.ftl` frame, `dnd.css`, fonts
- [ ] 2.2 `keycloak-themes/dnd/email`: set-password and reset templates (html + text) and subjects
- [ ] 2.3 `Dnd-realm.json`: user-profile component (username and email), `loginTheme`/`emailTheme` = `dnd`
- [ ] 2.4 `keycloak/apply-dnd-realm.sh` (idempotent: profile, themes, the old admin settings)
- [ ] 2.5 Keycloak service: theme mount

## 3. devinfra switch

- [ ] 3.1 `dnd-app-role-init` (profile `dnd`), `postgres/dnd-app-role.sql`, `DND_APP_PASSWORD` in the config example
- [ ] 3.2 `copy-from-pcc.sh` (refuses running containers and non-empty destinations)
- [ ] 3.3 scriptsRepo README: targeted start for this app
- [ ] 3.4 App compose files on network `devinfra`, `.mcp.json`, CLAUDE.md, README.md, dev-flow, Serena `operations/running_the_stack`, roadmap 17; markdownlint clean

## 4. Live move and check (owner confirms the stop first)

- [ ] 4.1 Stop the app and PersonalCommandCenter, run the copy, start devinfra, run the role init and the apply script, start the app
- [ ] 4.2 Compare: users, campaigns, Qdrant counts per collection, `ollama list`, chat with search
- [ ] 4.3 Browser check: new user → set password → no name form → app; change password and cancel; forgot password; the two emails in Mailpit; 390 px; the `Pcc` realm unchanged; clean up the test users

## 5. Remove MinerU from devinfra (owner, last step)

- [ ] 5.1 Remove the `mineru` service, `docker/mineru/` and any MinerU proxy route or test-profile entry from devinfra; commit only these lines
- [ ] 5.2 The app's compose comments and docs no longer list MinerU as a required service; note that "Ingest blocks" needs roadmap 16
