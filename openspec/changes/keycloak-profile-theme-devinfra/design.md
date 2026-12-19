# Design

## Context

- **The name form.** App-created users set a temporary password, then Keycloak's VERIFY_PROFILE form demands first and last name. Cause: the `Dnd` realm has no user-profile config, so Keycloak 26's default profile (which requires both) applies. The app stores only `Username` and `Email` (`Domain/User.cs`); names are used nowhere.
- **No theme.** `Dnd-realm.json` sets no `loginTheme` or `emailTheme`.
- **No self-service.** There is no profile or account page in the app. Admins reset email and temporary passwords (Admin ▸ Users, `KeycloakAdminClient`).
- **The infra moved** to `~/projects/scriptsRepo/docker` (project and network `devinfra`, settings in git-ignored `config.conf`, wrapper `devinfra`, groups core/ai/auth/obs/ml/tools/llmtrace). The live containers and data are still PersonalCommandCenter's (`personalcommandcenter_pcc-postgres`, `_qdrant-data`, `_ollama-data`). devinfra has fresh, empty volumes and no `dnd-app-role-init`.
- **The two stacks are compatible:**
  - same Postgres image built from an identical Dockerfile (pg18, mounted at `/var/lib/postgresql`)
  - same `POSTGRES_USER`/`POSTGRES_DB` (`pcc`)
  - same Qdrant v1.18.2, Ollama 0.40.19 and Keycloak 26.0
  - same proxy hosts (`*.pcc.localhost`, entrypoint `dndkc :8180`)

## Goals / Non-goals

- **Goals:**
  - no name form
  - Keycloak pages and emails that look like the app
  - players change their own password
  - the app on devinfra with all data intact and no re-ingest
- **Non-goals:**
  - players changing their email
  - showing real names anywhere
  - styling the Keycloak account console
  - Keycloak version upgrade
  - Grafana dashboards for this app in devinfra (separate)
  - removing the PersonalCommandCenter stack or volumes (kept as backup)
- **Anti-goals:**
  - any password passing through the app
  - a re-ingest of books
  - touching the `Pcc` and `ControlCenter` realms' look or settings

## Approaches

**Names (owner chose 2).**
1. Ask for names at creation and show them in the app.
2. **Drop the names.** The realm profile becomes username and email only.

**Theme (owner chose 1).**
1. **Keycloak's standard pages + our CSS + a custom `template.ftl` frame + our email text.** This means a few files, no build, and it survives upgrades. The layout stays Keycloak's.
2. Rewrite every page template. This gives full layout control, but leaves about eight templates to maintain, and upgrades break them.
3. Keycloakify (React, built into a jar). This adds a Node build and an artifact to the infra repo for six pages.

**Own password change (my call, owner did not object).**
- **Chosen: Keycloak Application Initiated Action** (`kc_action=UPDATE_PASSWORD` on an OIDC challenge). It is Keycloak's own themed page, and the app never touches the password.
- Rejected: our own form calling the admin API, because the password would pass through the app.
- Rejected: linking the account console, which is unstyled and offers more than we want.

**Data (owner chose: copy all).** Postgres, Qdrant and Ollama are copied once into devinfra's volumes, and the PersonalCommandCenter volumes are kept untouched.
- Rejected: pointing devinfra at the PersonalCommandCenter volume names, because there would be no backup and devinfra's compose would be tied to the old names.
- Rejected: starting fresh, because the users and campaigns would be lost.

## Decisions

### D1. Realm profile

- **Live realm:** `apply-dnd-realm.sh` puts the Keycloak 26 user-profile config (`kcadm.sh update users/profile -r Dnd -f -`) with the attributes `username` and `email` only. It keeps the default validators and permissions for those two and has no groups beyond the default.
- **`Dnd-realm.json`:** carries the same config as the `org.keycloak.userprofile.UserProfileProvider` component (`kc.user.profile.config`).
- **Unmanaged attributes:** stay disabled (the default).
- **`VERIFY_PROFILE`** stays enabled as a required action. With no required attribute missing, it never fires.

### D2. Theme `dnd`

- **Location:**
  - The theme lives in `scriptsRepo/docker/keycloak-themes/dnd/`, mounted as `./keycloak-themes/dnd:/opt/keycloak/themes/dnd:ro`.
  - It is a separate folder from `keycloak/`, so the import mount stays realm JSON only.
  - `start-dev` disables the theme cache, so edits show on reload.
- **`login/`:**
  - `theme.properties` sets the parent to Keycloak's default login theme for 26.0, our stylesheet, and the default locale `en`.
  - The only template override is the page frame `template.ftl`. It adds the "DnD Companion" title in the display font and keeps every form block of the parent.
  - `resources/css/dnd.css` holds the app's variables, copied from `wwwroot/app.css`:
    - colours `--ink #0E1018`, `--surface #171A27`, `--surface-2 #20243A`, `--border #2A2F48`, `--arcane #8B7CF6`, `--ember #E8B65A`, `--hp #E5484D`, `--muted #8A90A6`, `--text #E7E9F2`
    - radii and focus ring
    - a dark centred card
  - `resources/fonts/` holds copies of the `grenze-gotisch-700`, `alegreya-sans-400/500/700` woff2 files from `wwwroot/fonts/`.
  - Pages covered: login, login-update-password, login-reset-password, error and expired-link (info/error) pages. They come from the parent templates under our frame and CSS.
- **`email/`:**
  - The parent is `base`.
  - It overrides the `html/` and `text/` templates for `executeActions` (set password) and `passwordReset`, and `messages/messages_en.properties` for subjects.
  - The text: who it's from ("DnD Companion"), one sentence, one button ("Set your password" / "Reset your password"), the link's expiry, and the plain-text twin.
  - The CSS is inline, because mail clients ignore stylesheets.
- **Scope:** only `Dnd` gets `loginTheme=dnd` and `emailTheme=dnd`. `accountTheme` is unset.
- **Logo:** none exists in the app today, so the title text is the logo.

### D3. Change password in the app

- **Endpoint:** `GET /account/password?returnUrl=…` in `Extensions/AppExtensions.cs`, next to `/login`.
  - It requires an authenticated user and is rate-limited `global`.
  - It returns `Results.Challenge` on the OIDC scheme, with `RedirectUri = SafeReturnUrl(returnUrl)` and the authorize parameter `kc_action=UPDATE_PASSWORD`.
  - The parameter goes through `AuthenticationProperties.Parameters` / `OnRedirectToIdentityProvider`. It only applies when the property is set, so plain sign-in is unchanged.
- **Cancel:**
  - Keycloak returns with `kc_action_status=cancelled`, on a normal code (the user is still authenticated), so the normal ticket flow returns to `RedirectUri`.
  - If Keycloak returns an `error` instead, `OnRemoteFailure` for that flow sends the user to the return URL, not an error page.
  - Which of these happens is checked live; the test pins the app's handling of both.
- **Viewing as another user:** the endpoint refuses (the viewing principal has `view_by`) with a redirect to the return URL carrying the look-only message, and the sidebar hides the link.
- **Re-sign-in:** finishing the action re-runs the normal sign-in callback. The local cookie is re-issued as today, with no new code path.
- **Sidebar:** a "Change password" link with a `key` icon next to Logout in `MainLayout.razor`, hidden while viewing. It fits the existing footer at 390 px.
- **API docs:** `.http` and `dnd-mcp-api.insomnia.json` gain the route.

### D4. devinfra changes (in scriptsRepo)

- **`dnd-app-role-init`:**
  - It is ported from PersonalCommandCenter as is, with `profiles: [dnd]`.
  - It uses the `*pg-client` env anchor plus `DND_APP_PASSWORD: ${DND_APP_PASSWORD:-}`.
  - The SQL is copied to `postgres/dnd-app-role.sql`.
  - `config.conf` and its example gain `DND_APP_PASSWORD`. The value is written by the owner, never by an agent.
- **Keycloak service:** gains the theme mount.
- **`keycloak/apply-dnd-realm.sh`:**
  - It replaces PersonalCommandCenter's `apply-dnd-admin.sh`: the same admin settings plus the profile and themes.
  - The container name defaults to `devinfra-keycloak-1`.
  - It uses the bootstrap admin env inside the container, so no secret is printed.
- **`copy-from-pcc.sh`:** a one-time script.
  - It checks that no container of either stack is running.
  - For each pair (`personalcommandcenter_pcc-postgres`→`devinfra_postgres-data`, `_qdrant-data`→`devinfra_qdrant-data`, `_ollama-data`→`devinfra_ollama-data`), it refuses if the destination has any file. It creates the destination if missing and copies with `cp -a` in a throwaway `alpine` container (source mounted read-only).
  - It prints sizes before and after.
- **README:** documents the targeted start for this app:
  - `devinfra up` of `proxy postgres postgres-ext-init dnd-app-role-init qdrant ollama keycloak-db-init keycloak mailpit searxng`
  - optionally `obs` for traces
  - in the wrapper's syntax, which the builder confirms from `devinfra` / `test-profiles.sh`
- **Uncommitted work in scriptsRepo:** scriptsRepo has someone else's uncommitted work (Langfuse) in `compose.yaml`, `README.md`, `traefik/dynamic.yml` and others. Our commits there stage only our own hunks (`git add -p` is unavailable non-interactively, so this change's edits go in new files where possible). OWNER 2026-12-19: edit on top of that work and commit only this change's lines (build the patch of our hunks and `git apply --cached` it), leaving theirs uncommitted.

### D5. App side of the switch

- **`docker-compose.yml` and `docker-compose.prod.yml`:** network `shared: name: devinfra`, and the comments name devinfra and `scriptsRepo/docker`.
- **`.mcp.json`:** the postgres-mcp container becomes `devinfra-postgres-mcp-1`.
- **Docs and memory:**
  - `CLAUDE.md` (Sign-in, Persistence role sentence, Observability)
  - `README.md`
  - dev-flow `SKILL.md` (start command, container names `devinfra-*`, realm file path)
  - Serena `operations/running_the_stack`
  - roadmap 17
- **Lint:** markdownlint clean.

### D6. Order of the live move

1. Build and test everything with PersonalCommandCenter still running.
2. Owner confirms. Stop the app and PersonalCommandCenter.
3. Run `copy-from-pcc.sh`.
4. Start the devinfra services.
5. Run `dnd-app-role-init`, then `apply-dnd-realm.sh`.
6. Start the app on `devinfra`.
7. Check: users, campaigns, Qdrant counts per collection, `ollama list`, sign-in, a chat with search, and the browser check of the new pages.

PersonalCommandCenter stays stopped, with its volumes kept.

### D7. Builder-check answers (my calls)

- **Passwords after the copy (OWNER: dev box, no worry).** Use whatever `config.conf` holds. The copied cluster keeps PCC's role passwords. `POSTGRES_USER`/`POSTGRES_DB` in `config.conf` are already `pcc`. After the copy, the runbook starts devinfra's Postgres alone and checks a login with `config.conf`'s credentials before starting anything else. If that fails, it stops and asks the owner to align `POSTGRES_PASSWORD`; no password is printed. `dnd_app` keeps its existing password, because `dnd-app-role.sql` only sets a password when it creates the role. So the app's `.env` does not change.
- **The Keycloak data comes with the Postgres copy** (database `keycloak`), so the live `Dnd`, `Pcc` and `ControlCenter` realms and their users arrive intact. `--import-realm` skips existing realms, so `Dnd-realm.json` matters only on a fresh start. On the live realm, `apply-dnd-realm.sh` is the only thing that changes it.
- **Change password, live first.** Task 1 begins with a short live check of what Keycloak 26.0 returns for a finished and a cancelled `kc_action`, against the current stack. Tests 1.1 are written from what it shows. The new `OnRemoteFailure` case must leave the existing `AccountInactiveException` → 403 path unchanged, and a test keeps it pinned. After the action, `OnTokenValidated` re-issues the cookie exactly as on a normal sign-in, which is accepted.
- **`extra_hosts: keycloak.pcc.localhost:host-gateway`** stays: devinfra's proxy binds the same host ports 80/8180.
- **MinerU (OWNER 2026-12-19): removed from devinfra completely, as the LAST step of this change.** It is not started or built during the move. The last task removes the `mineru` service, its `mineru/` build folder and any proxy route from devinfra, and drops `mineru` from the app's required-services list and docs. The app's MinerU code (block ingestion) stays for roadmap 16. Until then "Ingest blocks" fails with a clear connection error, and the existing `dnd_blocks` stay searchable.
- **Login parent theme:** check first which 26.0 login theme supports a `template.ftl` frame override (expected: classic `keycloak`) before writing CSS.
- **Old apply script:** `~/projects/PersonalCommandCenter/harness/keycloak/apply-dnd-admin.sh` is the source for the admin settings to carry over.

## Risks / Trade-offs

- **The copy needs both stacks stopped.** Copying a running Postgres corrupts it, so the script refuses running containers.
- **Port clash.** Both stacks bind `127.0.0.1:80`, `:8180` and `:5432`, so they can't run together. The move is a switch, not a side-by-side test.
- **Keycloak's parent login theme in 26.0** (classic `keycloak` vs `keycloak.v2`) decides which CSS hooks exist. The builder picks the one whose page frame can be overridden by `template.ftl` and records it.
- **`kc_action` cancel behaviour** differs by Keycloak version. This is covered by handling both return shapes (D3).
- **The other session's scriptsRepo changes.** See D4.

## Left to the builder

- exact CSS, and the parent theme choice (record it)
- the wrapper syntax for a targeted start
- the email wording within D2's outline
- the icon name, if `key` doesn't exist in `Icon.razor` (pick the closest)

## Outcome notes (2026-12-19)

- OWNER: no separate `dnd_app` password; `dnd-app-role-init` uses the Postgres password (`DND_APP_PASSWORD` removed).
- devinfra's proxy binds 127.0.0.1, so the app reaches Keycloak as `http://keycloak:8080` on the `devinfra` network (`extra_hosts` dropped).
- `devinfra up` with `COMPOSE_PROFILES` from config.conf builds every image in those groups first; start the app's services with `--no-build` or empty `COMPOSE_PROFILES`.
- Follow-up: the admin's set-password email has no `client_id`/`redirect_uri`, so Keycloak's "account updated" page has no way back to the app.
