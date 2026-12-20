# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

A D&D-themed ASP.NET Core app on .NET 11.0. A **single host** (port 5101) serves three things at once: the ingestion/RAG **API**, the **MCP server** (`/mcp`, Model Context Protocol tools for AI integration), and the **Blazor Server UI** (auth, campaigns, heroes, chat). The companion UI was merged into this project — there is no separate `DndMcpAICompanion` project.

## Commands

Standard `dotnet build` / `run` / `watch run` / `test` apply (the host serves API + MCP + Blazor UI on <http://localhost:5101>). For the chat-quality eval (`Tools/ModelEval`), use the `model-eval` skill.

## Architecture

- **Program.cs** — composition root; wires the API, MCP server, and the Blazor UI (auth, rate limiting, chat) in one host
- **CompanionUI/Components/** — Blazor Server UI components; **wwwroot/** (repo root) — its static assets (`app.css`, `app.js`), served as static web assets so `dotnet publish` includes them
- **Infrastructure/Persistence/** — `AppDbContext` (EF Core, **PostgreSQL** via Npgsql), the single context for all tables
- **Config/** — `appsettings.json` and `appsettings.Development.json` (loaded automatically by the host)

### Persistence

All relational data lives in one EF Core `AppDbContext` on **PostgreSQL** (Npgsql), configured by a connection string from the `Postgres` config section (`Postgres__*` env overrides; dev/test default to `localhost`, the container to the `postgres` service). Repositories (`UserRepository`, `CampaignRepository`, `HeroRepository`, `ChatRepository`) use `IDbContextFactory<AppDbContext>` for short-lived, Blazor-safe contexts. Schema is created by EF migrations applied at startup (`MigrateDatabaseAsync`); an `eval` service user (no Keycloak subject, used by `/admin/eval/turn`) is seeded. `HeroSnapshot.CharacterSheet` persists as a JSON column. Chat conversation turns are persisted as `ChatTurn` rows keyed by the signed-in user.

**Two database logins and row-level security.** Migrations run on the owner login. The app itself connects as the non-owner login `dnd_app` (`Postgres__AppUser`; it uses the same password as the owner login unless `Postgres__AppPassword` is set). devinfra's `dnd-app-role-init` service (profile `dnd`) creates it; the role must not be a superuser, must not bypass RLS, and must not belong to any group role. `DbRoleGuard` refuses to start otherwise. Postgres row-level security (FORCE RLS) decides which campaign, hero, note, log, combat and Bastion rows each user may read or change. The database is the source of truth, and `CampaignAccess` (`Features/Campaigns/Access`) asks the same questions in C# so pages can hide what a user can't use. The current user reaches Postgres through `DbSessionContext` (`RunAsUser`), set by `DbSessionMiddleware` for HTTP and MCP and by `DbSessionCircuitHandler` for Blazor circuits. Background work that must see every row (purge, cleanup, admin delete, and the running fight's background save and journal cleanup) enters `EnterSystemMode(reason)`, which is logged (the fight's work in quiet mode). Rules that touch other people's rows (invites, leave, remove, role change, moving a hero out, deleting a campaign) run as checked `SECURITY DEFINER` SQL functions. Database tests run as `dnd_app` too, so RLS is exercised in every test.

**Read-only viewing session.** While an admin views as a user, every connection runs as the target user (not as admin) with `default_transaction_read_only` on, and `EnterSystemMode` keeps it read-only. A write fails with Postgres error 25006, which becomes `LookOnlyException`; `FightService`, `RollService` and the chat refuse or skip saving. The one exception is `ViewAsRepository.EndAsync` with `allowWrite: true` (ending the record), and a test enforces that it is the only one. The `ViewAsSessions` table is admin-only under RLS; the viewed user reads their own notice through `SECURITY DEFINER` functions.

**Campaign members.** The campaign's creator is its Owner. The Owner invites other users by **exact email** and gives each a role: Co-DM, Player or Viewer. Invites are capped at 20 attempts an hour. Invitees accept or decline on the Campaigns page, and each player brings **their own** heroes and Bastions through "+ Add hero" / "+ Add Bastion". A public campaign is readable by every signed-in user as a Viewer; DM and private notes and the member list stay hidden. When an owner is hard-deleted, their campaigns with other members become archived and frozen (no changes at all). An admin may delete one after it has been archived for more than a year, and the daily purge removes archived campaigns that have no members left.

**Live updates.** Open pages follow other people's saves through our own SignalR hub (`/hubs/live`, `Features/Live`). A repository or service announces after its commit with `ILiveAnnouncer` (`CampaignChanged` / `InvitesChanged`), `LiveWorker` sends it to the campaign's or user's group, `wwwroot/live.js` hands it to `LiveUpdates.razor`, and the page reads that part again as its own user. Messages carry ids and a kind, never content. **Rule: a new write to campaign, hero, note, log, combat, member or Bastion data must announce after it commits**, and a page must never replace text or edits the user hasn't saved (`EditNotice`; `@key` on lists that can reorder). Start a reload only from the component callback, never from a timer or `Task.Run`: those have no database user and read nothing. The queue and groups live in memory, so this works with **one copy of the app** only. Script tests: `node --test DndMcpAICsharpFun.Tests/Live/Js/`.

**The running fight.** A running fight lives in Akka.NET actors (`Features/Combat/Live/`, `Extensions/AkkaExtensions.cs`): `TablesActor`, one `TableActor` per campaign, and one persistent `FightActor` while a fight runs. There is no cluster, so this works with **one copy of the app** only. The fight actor is the live copy. Each change is stored in Akka's journal (Postgres schema `akka`, tables made by `dnd_app`) before it is confirmed. The `Combats` and `Combatants` rows follow in the background within about a second, in system mode, and are finished before a fight ends. After a restart the fight comes back from the journal, or from the rows when there is none; at startup the journals of fights that are over are removed. **Rule:** pages read and change a running fight only through `FightService`, which checks the role on every call; nothing else writes the rows of a running fight. **Rule:** what players and viewers get is made by `PlayerFightViews.For` in C#. The database does not mask columns, and players have no rights on the fight tables. A new field on a fighter is secret until it is added to `PlayerFightView` on purpose. Never log a fight's state, commands or events. `FightRules` holds all rules as pure functions; a new column must also be added to `SyncFightAsync`.

**Table rolls.** The Game table's dice box (`CompanionUI/Components/DiceBox.razor`, rules in `CompanionUI/Live/DiceBoxRules.cs`) rolls through the campaign's `TableActor`, whose `rolls` child (`RollsActor`) takes one message at a time. **Rule:** pages roll, allow a reroll and reroll only through `RollService`, which checks the role and the caller's own hero on every call; faces come only from the server (`CryptoRandomSource`), never from a page. The actor writes the final result of each roll as one `Roll` log entry (a reroll updates it) and announces `CampaignPart.Rolls`; pages read the rolls back as their own user. Reroll allowances live in memory only: they are lost on restart and after the table actor's 30-minute idle stop, by design, and the actor tells pages which rolls it can still allow, so the DM's button shows only for those. A player who rolls as a DM loses the old allowance. A weapon list that cannot be read gives "bonus unknown" rolls, not an error. A live reload replaces the box and the history, never the picker's state.

Persistence tests run against a **real Postgres** via Testcontainers (`postgres:18-alpine`), isolated per test with Respawn, and the auth tests start a **Keycloak** Testcontainer (realm `Dnd`) — so **Docker must be running** to run them. The non-persistence tests need no database. (There is no SQLite anywhere in the project; the one-time SQLite→Postgres migration was performed by a now-retired `Tools/SqliteToPostgres` console.)

> The chat feature is an MCP **client** that calls this same host's MCP server over a loopback endpoint (`McpClient:Url`), initialised lazily on first use to avoid a single-process startup deadlock. The server's `Mcp:ApiKey` and the client's `McpClient:ApiKey` must match.

### Sign-in

Keycloak is the only sign-in: realm `Dnd` in the devinfra stack (`~/projects/scriptsRepo/docker`), public address `http://localhost:8180/realms/Dnd` (realm file `docker/keycloak/Dnd-realm.json`; a localhost address so MCP clients can sign in over plain http). The container reaches Keycloak internally through `Keycloak__BackchannelUrl=http://keycloak.pcc.localhost` (through Traefik: the devinfra proxy answers the `*.pcc.localhost` names as network aliases on the `devinfra` network; its host ports bind 127.0.0.1 only, so `host-gateway` does not work); the admin console stays at `http://keycloak.pcc.localhost`. Admin = the realm role `dnd-admin`. The `dnd-web` client secret goes in `.env` as `DND_KEYCLOAK_CLIENT_SECRET` (compose passes it as `Keycloak__ClientSecret`; an empty value fails startup). Accounts are created and managed in the app under **Admin ▸ Users** (`/admin/users`): create (Keycloak emails a set-password link), disable/enable, reset email or temporary password, admin role, soft delete with a purge 6 months later (daily `UserPurgeWorker`), restore. The app calls Keycloak's admin API with the `dnd-web` service account; on a live realm imported before that existed, run `docker/keycloak/apply-dnd-realm.sh` in `~/projects/scriptsRepo` once. The realm profile is username and email only, and the realm uses the `dnd` login/email theme (`docker/keycloak-themes/dnd`). The sidebar "Change password" link goes to `/account/password`, which sends the user to Keycloak with `kc_action=UPDATE_PASSWORD`; the app never sees a password. Realm mail goes to Mailpit (inbox `http://mailpit.pcc.localhost`). The app is also served at `http://dnd.pcc.localhost` through devinfra's Traefik (`localhost:5101` still works; MCP stays on `localhost:5101`), and the admin's set-password email returns to `Keycloak:AppBaseUrl`. Disabled and deleted users lose web, open-circuit and MCP access within a minute. A startup check logs one warning if the realm is unreachable. If the devinfra Keycloak volume already holds the `Dnd` realm, set its `frontendUrl` to `http://localhost:8180` through the admin console or API, because realm import skips a realm that already exists.

**View as.** An admin starts a look-only view of a user from **Admin ▸ Users** (`POST /view-as/{userId}`; `POST /view-as/exit` ends it; both check antiforgery in the handler). The browser gets a viewing cookie principal with the target's ids, no roles, and the claims `view_by`, `view_id` and `view_until`. A view ends after 30 minutes, on Exit, or when the admin is no longer active, the target is deleted or the record has ended. Each view is recorded, and the user sees "An admin viewed your account (look only) on <date>" until they dismiss it. The UI shows a banner with Exit, and a "Look only" bar with Continue when a change is refused.

### Chat-quality eval in the app

Chat-eval history (tiles, run-order chart, run table, failed questions) and the eval run controls share one admin-only page, **Admin ▸ Eval** (`/admin/eval`), where admins start and cancel runs; players see no eval scores. `/quality` only redirects admins there. Runs live in Postgres (`EvalRuns`/`EvalCaseResults`), the runner core is `Features/Eval/Runner` (shared with `Tools/ModelEval`), and compose mounts `./Tools/ModelEval:/app/eval:ro` with `Eval__CasesDir`/`Eval__ReportsDir`. App runs use 1 run per question and the configured chat model, one at a time; old JSON reports are imported once (and on demand from Admin ▸ Eval).

### MCP access and personal keys

Create and revoke personal keys on the `/mcp-access` page (nav "MCP access"). A key looks like `dndmcp_...`, is shown once, and goes in the `X-Mcp-Api-Key` header to `http://localhost:5101/mcp`; it acts as its user. `/mcp` also accepts a Keycloak access token for the realm (`Authorization: Bearer`, audience `http://localhost:5101/mcp`) and advertises `/.well-known/oauth-protected-resource`; personal keys still work. MCP clients such as Claude Code sign in with `claude mcp add --transport http dnd http://localhost:5101/mcp` then `/mcp` (or `claude mcp login dnd`). The realm gives self-registered clients `offline_access` by default, so that sign-in survives website logout and lasts until 30 days unused. The shared `Mcp:ApiKey` still sees the six lookup tools (`search_dnd`, `search_entities`, `list_entities`, `get_entity`, `search_lore`, `search_web`); a personal key sees those plus the chat's 14 companion tools (20 in all).

`edition` is exactly the string `"2014"` or `"2024"`. It is required on the core-book tools (a `campaignId` you run or play in, or a `heroSnapshotId`'s campaign, can supply it) and optional on `ask_setting_lore`, `search_lore`, `get_entity`, `search_web` and `plan_downtime` (2014-only sources); an explicit `edition` always wins over the campaign's, which only fills a missing one; a missing or invalid value returns a tool error. Revoking a key takes effect on the next request, even mid-session. Examples are in `DndMcpAICsharpFun.http`.

### Key project settings

Build configuration is centralized at the repo root — edit there, not in csproj files:

- `Directory.Build.props` — `net11.0`, nullable, implicit usings, **warnings-as-errors** for every project
- `Directory.Packages.props` — ALL NuGet package versions (Central Package Management); csproj `PackageReference`s are version-less
- `Directory.Build.targets` — shared test stack (xunit, AwesomeAssertions, Test.Sdk, coverage) for projects with `<IsTestProject>true</IsTestProject>`
- `Build/GenerateCanonicalSchemas.targets` — regenerates `Schemas/canonical/*.schema.json` from domain types via `Tools/SchemaGenerator`; incremental (stamp file `obj/canonical-schemas.stamp`; delete it to force regen, `SkipCanonicalSchemaGen=true` to bypass)

### Structured Entity Extraction

The retrieval pipeline uses a dual-collection setup in Qdrant: `dnd_blocks` holds prose chunks for narrative retrieval, while `dnd_entities` holds typed entity records (Class, Monster, Spell, etc.) for structured lookups. Each entity's `canonicalText` is embedded into `dnd_entities` so structured queries return rule-accurate snippets alongside the parsed fields.

`books/canonical/<book-slug>.json` is the hand-correctable source of truth for structured entities (reviewed in PRs before landing). For adding a book, extraction routes (programmatic vs LLM), sidecar files, and the **always-pass-`fivetoolsSourceKey`** rule, use the `book-ingestion` skill.

## Observability

Observability is provided by the shared **devinfra** infra stack in `~/projects/scriptsRepo/docker` (bring it up first, `obs` profile) — Prometheus, Grafana, Tempo, and the OTel collector all live there, not in this repo. Metrics reach Prometheus via the stack's OTel collector. The UIs are exposed through the stack's Traefik router at `*.pcc.localhost`:

| Service | URL | Notes |
| --- | --- | --- |
| Grafana | <http://grafana.pcc.localhost> | Dashboards incl. this app's .NET-runtime, Qdrant, and Ollama boards (this app's dashboards are not in devinfra yet) |
| Prometheus | <http://prometheus.pcc.localhost> | Metrics store (scrapes the app via the OTel collector) |
| pgAdmin | <http://pgadmin.pcc.localhost> | Browse/query the Postgres tables (incl. `IngestionRecords`) |
| Qdrant UI | <http://qdrant.pcc.localhost/dashboard> | Vector collection browser |
| Langfuse | <http://langfuse.pcc.localhost> | One trace per chat and eval question (devinfra `obs` + `llmtrace`); admins get "Open trace" links; eval scores and datasets; traces kept 30 days |

> **Note:** The `/metrics` endpoint is guarded by the admin API key (SEC-09, `AdminApiKeyMiddleware` covers both `/admin` and `/metrics`) — scrapers must send `X-Admin-Api-Key`. It can be disabled by setting `OpenTelemetry:Enabled: false` in configuration.

**Langfuse from Claude Code.** `.mcp.json` has a `langfuse` HTTP server (`http://langfuse.pcc.localhost/api/public/mcp`) that reads `LANGFUSE_MCP_AUTH`. Export it before starting Claude Code (restart after setting it; without it only this server fails auth):

```bash
export LANGFUSE_MCP_AUTH=$(c=~/projects/scriptsRepo/docker/config.conf; printf '%s:%s' "$(sed -n 's/^LANGFUSE_PUBLIC_KEY=//p' $c)" "$(sed -n 's/^LANGFUSE_SECRET_KEY=//p' $c)" | base64 -w0)
```

Read tools (`list`, `get`, `query`, `render`, `load`) run without prompts; writes prompt. Langfuse v4 `events_only` refuses the dataset-run tools, so use `listExperiments`.

## API Contracts

`DndMcpAICsharpFun.http` at the project root is the authoritative runnable reference for all API endpoints.

**Rule:** When you touch any HTTP endpoint (`MapGet`, `MapPost`, `MapPut`, `MapDelete`), update `DndMcpAICsharpFun.http` in the same commit. This covers not only adding, renaming, or removing a route, but also **changing an existing route's contract** — auth/required headers (e.g. `X-Admin-Api-Key`), query-string parameters, or request/response body shape. Every registered route must have a corresponding example request in the file, and that example must reflect the route's current auth and parameters. A backend endpoint change is not done until the `.http` file matches.

**Rule:** `dnd-mcp-api.insomnia.json` at the project root is the Yaak-importable collection (Insomnia v4 format). Keep it in sync with `DndMcpAICsharpFun.http` — any change to the `.http` file must be reflected in the `.insomnia.json` file in the same commit. Import into Yaak via **File → Import**.

## Markdown docs

Hand-authored markdown (`README.md`, `CLAUDE.md`, `docs/`) must pass markdownlint with **zero errors**.

**Rule:** Whenever you write or edit one of those markdown files, lint it before committing — run the `/lint-md` skill, or directly `pnpm lint:md:fix` (auto-fix) then `pnpm lint:md` (must report `0 error(s)`). This is part of the dev flow: a markdown change is not done until it lints clean. Config is `.markdownlint-cli2.jsonc` (openspec specs are excluded — `opsx` manages their format). The toolchain is **pnpm** (`packageManager` pins the version); `markdownlint-cli2` is a pinned dev dependency installed to the git-ignored `node_modules/` — run `pnpm install` once if it's absent.
