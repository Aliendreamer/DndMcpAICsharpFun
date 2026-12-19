# Keycloak profile, theme and devinfra switch Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Remove Keycloak's first/last-name form, give the `Dnd` realm a login and email theme that looks like the app, let players change their own password, and move the app from PersonalCommandCenter to the `devinfra` stack with all data copied. MinerU is removed from devinfra last.

**Architecture:**
- **App (this repo):** one new endpoint, `GET /account/password`, which challenges OIDC with `kc_action=UPDATE_PASSWORD`. A sidebar link points to it. Compose and docs move to the `devinfra` network.
- **Infra (`~/projects/scriptsRepo/docker`):** a theme folder, the realm JSON, an idempotent apply script, a `dnd-app-role-init` service in profile `dnd`, and a one-time volume copy script.

**Tech Stack:** .NET 11 / ASP.NET Core OIDC, Keycloak 26.0 (FreeMarker themes, kcadm.sh), Docker Compose, bash.

**Spec:** `openspec/changes/keycloak-profile-theme-devinfra/` (proposal.md, design.md, specs/sign-in-pages/spec.md, specs/shared-infra-stack/spec.md)

## Global Constraints

- The realm profile has attributes `username` and `email` only. No `firstName`/`lastName`.
- Theme name is `dnd` (login and email). It is set on realm `Dnd` only. `accountTheme` stays unset. The `Pcc` and `ControlCenter` realms are untouched.
- Theme colours come from `wwwroot/app.css`: `--ink #0E1018`, `--surface #171A27`, `--surface-2 #20243A`, `--border #2A2F48`, `--arcane #8B7CF6`, `--ember #E8B65A`, `--hp #E5484D`, `--muted #8A90A6`, `--text #E7E9F2`.
- Fonts: "Grenze Gotisch" 700 (the title "DnD Companion"), "Alegreya Sans" 400/500/700 (text). Copy the woff2 files from `wwwroot/fonts/`.
- Route `GET /account/password?returnUrl=…`. The authorize parameter is `kc_action=UPDATE_PASSWORD`. The return URL goes through `AppExtensions.SafeReturnUrl`. Rate limit `"global"`.
- A viewing principal (`ViewingPrincipal.IsView`) is refused with `LookOnlyException.Text`, and the link is hidden.
- The app never receives a password. Players can't change their email.
- The devinfra network is `devinfra`. The app reaches `postgres`, `qdrant`, `ollama`, `searxng`, `otel-collector`.
- `dnd-app-role-init` is in `profiles: [dnd]` and takes its password from `DND_APP_PASSWORD` in `config.conf`. Never write a real value. The owner fills `config.conf`.
- Volume copy pairs:
  - `personalcommandcenter_pcc-postgres` → `devinfra_postgres-data`
  - `personalcommandcenter_qdrant-data` → `devinfra_qdrant-data`
  - `personalcommandcenter_ollama-data` → `devinfra_ollama-data`
  - Sources are read-only. Refuse if any container of either stack runs, or if a destination holds any file.
- scriptsRepo has someone else's uncommitted edits (Langfuse) in `docker/compose.yaml`, `docker/README.md`, `docker/test-profiles.sh`, `docker/traefik/dynamic.yml`, `README.md` and others. **Commit only this change's lines:** make a patch of only our hunks and `git apply --cached` it, then commit. Never stage, revert or stash their lines. New files are staged by name.
- This repo: `.cs`/`.razor` edits use Serena tools. TDD: run the failing test and paste its output before implementing. No magic strings (constants). Warnings are errors. Every endpoint change updates `DndMcpAICsharpFun.http` and `dnd-mcp-api.insomnia.json` in the same commit. Markdown passes `pnpm lint:md`.
- dotnet and docker commands need `dangerouslyDisableSandbox`.
- Never read `Config/appsettings*.json`, `.env`, or `config.conf` values.

## Review Focus

1. **A user who opens `/account/password` while their Keycloak SSO session has expired.** Keycloak asks them to sign in first, then shows the change-password page, and they still land back on the return URL. Covered live in Task 6.
2. **Cancel on the change-password page.** No error page, back on the return URL, still signed in. The code handles both return shapes: a normal code with `kc_action_status=cancelled`, or an `error` → `OnRemoteFailure`. Test in Task 1.
3. **The existing "account unavailable" 403 must still win** for a disabled user, even on a password-change round trip. Test in Task 1.
4. **The copy run twice, or run against a running stack.** It must refuse and write nothing. Dry checks in Task 4.
5. **The live realm after the apply script.** A second run changes nothing, and `Pcc`/`ControlCenter` keep their themes. Checked in Task 6.

---

### Task 1: Change password in the app

**Files:**
- Create: `Features/Auth/PasswordChange.cs`
- Modify: `Extensions/AppExtensions.cs` (map the route next to `/login`)
- Modify: `Extensions/AuthExtensions.cs` (OIDC `OnRedirectToIdentityProvider`, and `OnRemoteFailure` after the existing `AccountInactiveException` branch)
- Modify: `CompanionUI/Layout/MainLayout.razor` (link in `.sidebar-footer` before Logout)
- Modify: `DndMcpAICsharpFun.http`, `dnd-mcp-api.insomnia.json`
- Test: `DndMcpAICsharpFun.Tests/Auth/PasswordChangeTests.cs`

**Interfaces:**
- Produces, in `public static class PasswordChange`:
  - `public const string Route = "/account/password";`
  - `public const string KcActionParameter = "kc_action";`
  - `public const string UpdatePasswordAction = "UPDATE_PASSWORD";`
  - `public const string ItemKey = ".dnd.kc_action";` (the `AuthenticationProperties.Items` key)
  - `public static IResult Start(HttpContext ctx, string? returnUrl)`:
    - viewing principal → `Results.Content(LookOnlyException.Text, "text/plain; charset=utf-8", statusCode: 403)`
    - otherwise → `Results.Challenge(props with RedirectUri = AppExtensions.SafeReturnUrl(returnUrl) and Items[ItemKey] = UpdatePasswordAction, [OpenIdConnectDefaults.AuthenticationScheme])`
  - `public static void AddActionParameter(AuthenticationProperties? props, OpenIdConnectMessage message)` sets `kc_action` only when `Items[ItemKey]` is present.
  - `public static bool IsPasswordChange(AuthenticationProperties? props)`
  - `public static bool LinkVisible(ClaimsPrincipal user)` is true when authenticated and not viewing.
- The route requires an authenticated user (`.RequireAuthorization()`), so anonymous calls go to sign-in.

- [ ] **Step 1: Write the failing tests** in `PasswordChangeTests`:
  - `Start_challenges_oidc_with_update_password_and_safe_return`: `returnUrl="/campaigns/3"` gives a `ChallengeHttpResult` with scheme `OpenIdConnectDefaults.AuthenticationScheme`, `Properties.RedirectUri == "/campaigns/3"` and `Properties.Items[PasswordChange.ItemKey] == "UPDATE_PASSWORD"`.
  - `Start_falls_back_to_home_for_unsafe_return`: `returnUrl="https://evil.example"` gives `RedirectUri == "/"`.
  - `Start_refuses_a_viewing_principal`: the principal from `ViewingPrincipal.Create(...)` gives status 403, and the body equals `LookOnlyException.Text`.
  - `AddActionParameter_sets_kc_action_only_for_password_change`: with the item, `message.GetParameter("kc_action") == "UPDATE_PASSWORD"`; with `new AuthenticationProperties()` and with `null`, the parameter is null.
  - `LinkVisible_only_for_signed_in_non_viewing_users`: anonymous → false, normal signed-in → true, viewing → false.
  - `Route_requires_authorization`: the mapped endpoint has `IAuthorizeData` metadata. Follow the endpoint-metadata pattern in `ViewAsEndpointsTests`.
- [ ] **Step 2: Run** `dotnet test --filter FullyQualifiedName~PasswordChangeTests`. Expected: FAIL (type missing). Paste the output.
- [ ] **Step 3: Implement `PasswordChange` and map the route.** Use `app.MapGet(PasswordChange.Route, PasswordChange.Start).RequireAuthorization().RequireRateLimiting("global")`.
- [ ] **Step 4: Wire the OIDC events in `AuthExtensions`.**
  - `o.Events.OnRedirectToIdentityProvider = ctx => { PasswordChange.AddActionParameter(ctx.Properties, ctx.ProtocolMessage); return Task.CompletedTask; };`
  - In `OnRemoteFailure`: keep the `AccountInactiveException` branch first and unchanged. Then add: if `PasswordChange.IsPasswordChange(ctx.Properties)`, redirect to `AppExtensions.SafeReturnUrl(ctx.Properties!.RedirectUri)` and `ctx.HandleResponse()`.
  - Add a test that the inactive branch still wins. Extract the failure handler to a testable static if needed (e.g. `PasswordChange.HandleRemoteFailure`), with a test giving an `AccountInactiveException` failure *and* password-change properties → 403.
- [ ] **Step 5: Add the sidebar link** in `MainLayout.razor`: `@if (PasswordChange.LinkVisible(user))`, rendering `<a href="/account/password?returnUrl=@Uri.EscapeDataString(currentRelativeUrl)" class="sidebar-logout" title="Change password"><Icon Name="key" /><span class="nav-label">Change password</span></a>` before Logout. Get the current relative URL from `NavigationManager.ToBaseRelativePath(Nav.Uri)` with a leading `/`.
- [ ] **Step 6: Update the API docs.** Add a `GET {{host}}/account/password?returnUrl=/` example (cookie session, 302 to Keycloak) to `.http`, and the same request to the Insomnia JSON.
- [ ] **Step 7: Run** the `PasswordChangeTests`, `ViewAs` and `Auth` tests, then `dotnet build` (0 warnings).
- [ ] **Step 8: Commit** `feat(auth): change password through Keycloak (kc_action) from the sidebar`.

### Task 2: Keycloak theme `dnd` (scriptsRepo)

**Files** (all new, under `~/projects/scriptsRepo/docker/keycloak-themes/dnd/`):
- `login/theme.properties`, `login/template.ftl`, `login/resources/css/dnd.css`, `login/resources/fonts/*.woff2`
- `email/theme.properties`, `email/html/executeActions.ftl`, `email/text/executeActions.ftl`, `email/html/passwordReset.ftl`, `email/text/passwordReset.ftl`, `email/messages/messages_en.properties`

**Interfaces:** Produces the theme name `dnd`, which Task 3 sets on the realm.

- [ ] **Step 1: Pick the parent.** Extract Keycloak 26.0's built-in `template.ftl` for the parent you choose: `docker run --rm --entrypoint sh quay.io/keycloak/keycloak:26.0 -c 'cd /tmp && unzip -o -q /opt/keycloak/lib/lib/main/org.keycloak.keycloak-themes-*.jar "theme/keycloak/login/*" "theme/keycloak.v2/login/*" && ls theme/*/login'`. Choose the parent whose `template.ftl` you can copy and extend (expected: `keycloak`). Record the choice and reason in the report.
- [ ] **Step 2: Write `login/template.ftl`.** Copy the parent's `template.ftl` and change only the header: show "DnD Companion" in the display font, and keep every `<#nested>` section and message block.
- [ ] **Step 3: Write `login/theme.properties`.** `parent=<chosen>`, `import=common/keycloak`, `styles=` the parent's styles followed by `css/dnd.css`, `locales=en`.
- [ ] **Step 4: Write `dnd.css`.** Include the `@font-face` rules for the copied fonts, the colour variables, a dark centred card on `--ink`, inputs on `--surface-2` with `--border`, the primary button in `--arcane`, links in `--ember`, error alerts in `--hp`, and a focus ring. It must stay readable at 390 px wide.
- [ ] **Step 5: Write the email theme.** `parent=base`. The two html templates each have an inline-styled card with the title "DnD Companion", one sentence, one button ("Set your password" / "Reset your password") linking `${link}`, and the expiry via `${linkExpirationFormatter(linkExpiration)}`. The text twins carry the same content. `messages_en.properties` overrides `executeActionsSubject=DnD Companion: set your password` and `passwordResetSubject=DnD Companion: reset your password`.
- [ ] **Step 6: Verify.** Check that `find keycloak-themes/dnd -type f` lists every file, and that the five font files are the same size as in `wwwroot/fonts/`. The render check is in Task 6.
- [ ] **Step 7: Commit in scriptsRepo** (new files only, staged by name): `feat(keycloak): dnd login and email theme`.

### Task 3: Realm profile, apply script, compose wiring (scriptsRepo)

**Files:**
- Modify: `docker/keycloak/Dnd-realm.json`
- Create: `docker/keycloak/apply-dnd-realm.sh`, `docker/keycloak/dnd-user-profile.json`, `docker/postgres/dnd-app-role.sql` (copied verbatim from `~/projects/PersonalCommandCenter/harness/postgres/dnd-app-role.sql`)
- Modify (our hunks only): `docker/compose.yaml`, `docker/test-profiles.sh`, `docker/README.md` (config template gains `DND_APP_PASSWORD=`, targeted start for this app)

**Interfaces:**
- Consumes: theme `dnd` (Task 2).
- Produces:
  - service `dnd-app-role-init` (profile `dnd`)
  - script `docker/keycloak/apply-dnd-realm.sh`, with env `KEYCLOAK_CONTAINER` defaulting to `devinfra-keycloak-1`
  - the start command, documented in the README: `devinfra up proxy postgres postgres-ext-init dnd-app-role-init qdrant ollama keycloak-db-init keycloak mailpit searxng`

- [ ] **Step 1: Write `dnd-user-profile.json`** (Keycloak 26 UP config):
  - attributes `username` and `email` only, each with the defaults Keycloak ships for them (validators, `permissions.view/edit`, `required` for email as today)
  - `groups`: the default `user-metadata` group
  - `unmanagedAttributePolicy` absent
- [ ] **Step 2: Update `Dnd-realm.json`.** Add `"loginTheme": "dnd"`, `"emailTheme": "dnd"`, and the `org.keycloak.userprofile.UserProfileProvider` component with `config."kc.user.profile.config"` = the JSON from Step 1 as a string. Validate with `python3 -I -m json.tool`.
- [ ] **Step 3: Write `apply-dnd-realm.sh`.**
  - Port `~/projects/PersonalCommandCenter/harness/keycloak/apply-dnd-admin.sh` as-is: `dnd-web` service account, realm-management roles, SMTP → mailpit, `resetPasswordAllowed=true`.
  - Then add `kcadm.sh update users/profile -r Dnd -f -` fed from `dnd-user-profile.json` (pipe it through `docker exec -i`), and `kcadm.sh update realms/Dnd -s loginTheme=dnd -s emailTheme=dnd`.
  - Use `set -euo pipefail`, the bootstrap admin env inside the container, and print no secrets.
  - Run `bash -n` on it.
- [ ] **Step 4: Edit `compose.yaml`.**
  - Keycloak volumes gain `- ./keycloak-themes/dnd:/opt/keycloak/themes/dnd:ro`.
  - Add `dnd-app-role-init`, ported from `~/projects/PersonalCommandCenter/docker-compose.yml` lines 91–114: `profiles: [dnd]`, the `*pg-client` env plus `DND_APP_PASSWORD: ${DND_APP_PASSWORD:-}`, the SQL mount `./postgres/dnd-app-role.sql:/dnd-app-role.sql:ro`, and `-U "$$POSTGRES_USER"`/`-d "$$POSTGRES_DB"` instead of hard-coded `pcc` (keep the db-exists check and the empty-password exit 1).
  - Add the `dnd` group to the header comment.
- [ ] **Step 5: Edit `test-profiles.sh`.** Add `dnd="dnd-app-role-init"` and an expectation for the `dnd` profile in the same style as the others. Add `DND_APP_PASSWORD=p_test` to its throwaway conf.
- [ ] **Step 6: Run** `docker/test-profiles.sh` (offline, `docker compose config`). Expected: no failures.
- [ ] **Step 7: Edit the README** with only our lines: the `dnd` group row, `DND_APP_PASSWORD=` in the config template, and a "DnD companion" section with the start command, the role-init note, and `keycloak/apply-dnd-realm.sh`.
- [ ] **Step 8: Commit our hunks only** (see Global Constraints) plus the new files: `feat(devinfra): Dnd realm profile + theme, apply script, dnd-app-role-init`. Afterwards `git diff` still shows the Langfuse lines unstaged, and `git show --stat HEAD` lists only our files.

### Task 4: One-time copy script (scriptsRepo)

**Files:** Create `docker/copy-from-pcc.sh`.

- [ ] **Step 1: Write the script** (`set -euo pipefail`):
  - It refuses (exit 1, naming the containers) if `docker ps --filter label=com.docker.compose.project=personalcommandcenter -q` or the same check for `devinfra` returns anything.
  - For each of the three pairs: it refuses if the source volume is missing. It creates the destination with `docker volume create` if absent, adding the labels `com.docker.compose.project=devinfra`, `com.docker.compose.volume=<name>` and `com.docker.compose.version` so compose adopts it without a warning.
  - It refuses if the destination is not empty (`docker run --rm -v dst:/to alpine sh -c '[ -z "$(ls -A /to)" ]'`).
  - The empty-destination check runs for all three pairs before any copy, so nothing is written on refusal.
  - It copies with `docker run --rm -v src:/from:ro -v dst:/to alpine cp -a /from/. /to/`, and prints `du -sh` for source and destination.
- [ ] **Step 2: Dry checks** (no copy happens). Run `bash -n`. Run the script while PersonalCommandCenter is up and confirm it refuses with exit 1 and names a running container. Paste the output.
- [ ] **Step 3: Commit (new file only):** `feat(devinfra): one-time copy of PCC volumes`.

### Task 5: App side of the switch (this repo)

**Files:**
- Modify: `docker-compose.yml`, `docker-compose.prod.yml` (network `name: devinfra`; the header comments name the devinfra stack in `~/projects/scriptsRepo/docker` and drop MinerU from the required-services list, noting that "Ingest blocks" needs roadmap 16)
- Modify: `.mcp.json` (`personalcommandcenter-postgres-mcp-1` → `devinfra-postgres-mcp-1`)
- Modify: `CLAUDE.md`, `README.md`, `.claude/skills/dev-flow/SKILL.md`
  - PersonalCommandCenter becomes devinfra (`~/projects/scriptsRepo/docker`).
  - The realm file path becomes `docker/keycloak/Dnd-realm.json`, and the apply script becomes `docker/keycloak/apply-dnd-realm.sh`.
  - `personalcommandcenter-*-1` container names become `devinfra-*-1`.
  - The dev-flow start command becomes the devinfra one.
  - The "PCC down?" bullet is replaced.
  - Add one line to the Sign-in section: "Change password" (sidebar) → `/account/password` (`kc_action=UPDATE_PASSWORD`), and the realm profile is username and email only.
- Modify: Serena memory `operations/running_the_stack` (same renames), and roadmap 17 in `.serena/memories/roadmap_later.md` (mark it in progress, with its location in scriptsRepo).

- [ ] **Step 1: Make the edits.** Afterwards, `grep -rn "personalcommandcenter\|PersonalCommandCenter" CLAUDE.md README.md docker-compose*.yml .mcp.json .claude/skills/dev-flow/SKILL.md` returns nothing, except deliberate history notes.
- [ ] **Step 2: Lint.** Run `pnpm lint:md`; expect `0 error(s)`. Then `docker compose -f docker-compose.yml config -q` must exit 0.
- [ ] **Step 3: Commit:** `chore(infra): run on the devinfra stack`.

### Task 6: Live move and checks (controller; owner confirms the stop first)

Not delegated. The controller asks the owner before stopping anything.

- [ ] **Step 1: Record the "before" numbers** while PersonalCommandCenter runs. Users count, campaigns count, heroes count, and Keycloak user count in realm `Dnd` (`kcadm get users -r Dnd --fields id | grep -c id`). Qdrant points per collection. `ollama list` names.
- [ ] **Step 2: Stop the app and PersonalCommandCenter** (after the owner confirms): `docker compose stop` in each.
- [ ] **Step 3: Run** `docker/copy-from-pcc.sh`.
- [ ] **Step 4: Start devinfra's Postgres alone** and check a login with `config.conf`'s credentials (`devinfra exec postgres psql -U "$POSTGRES_USER" -d dnd -c 'select 1'`). If it fails, stop and tell the owner.
- [ ] **Step 5: Start the rest.** Run the README start command, then `devinfra up dnd-app-role-init` (it must exit 0), then `docker/keycloak/apply-dnd-realm.sh` twice (the second run makes no change).
- [ ] **Step 6: Start the app** (`docker compose up -d --build`) and check `/ready`.
- [ ] **Step 7: Compare the "after" numbers** with Step 1; all must be equal. Then ask the chat a question that uses web search and an entity lookup.
- [ ] **Step 8: Browser check** (throwaway users via the app's Admin ▸ Users, Playwright):
  - a new user sets the password from Mailpit → no name form → the app
  - Change password, then Cancel, then Change password for real
  - Forgot password
  - both emails look themed
  - 390 px and wide
  - the `Pcc` realm sign-in page unchanged
  - a disabled user still gets the 403 page
  - then delete the test users (DB and Keycloak)
- [ ] **Step 9: Tick** `tasks.md` 4.x and commit.

### Task 7: Remove MinerU from devinfra (owner, last step)

**Files** (scriptsRepo, our hunks only):
- `docker/compose.yaml`: delete the `mineru` service, the "ai" header line's `mineru`, and any mention
- `docker/test-profiles.sh`: `ai="ollama qdrant"`, and the stop-group expectation without `mineru`
- `docker/traefik/dynamic.yml`: any MinerU route (none expected; grep)
- `docker/README.md` and the root `README.md`: MinerU rows and mentions
- delete `docker/mineru/` with `git rm -r docker/mineru` (owner-approved; this is a tracked folder)

- [ ] **Step 1: Make the edits.** `grep -rni mineru docker README.md` must return nothing.
- [ ] **Step 2: Run** `docker/test-profiles.sh`; expect no failures.
- [ ] **Step 3: Commit our hunks only:** `chore(devinfra): remove MinerU (owner; blocks move to the book-extractor, roadmap 16)`.
- [ ] **Step 4: In this repo,** check that the `docker-compose.yml` comments no longer list MinerU (done in Task 5), tick `tasks.md` 5.x, and commit.
