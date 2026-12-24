# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

A D&D-themed ASP.NET Core app on .NET 11.0. A **single host** (port 5101) serves the ingestion/RAG **API**, the **MCP server** (`/mcp`) and the **Blazor Server UI** (auth, campaigns, heroes, chat). There is no separate companion project.

## Commands

Standard `dotnet build` / `run` / `watch run` / `test` apply (API + MCP + UI on <http://localhost:5101>). For the chat-quality eval (`Tools/ModelEval`, Admin ▸ Eval), use the `model-eval` skill.

## Architecture

- **Program.cs** — composition root (API, MCP server, Blazor UI with auth, rate limiting and chat)
- **CompanionUI/Components/** — Blazor components; **wwwroot/** (repo root) — their static assets, served as static web assets
- **Infrastructure/Persistence/** — `AppDbContext` (EF Core on **PostgreSQL**), the single context for all tables
- **Config/** — `appsettings.json`, `appsettings.{Development,Production}.json` (git-crypt): the only source of settings and secrets. The compose files set only `ASPNETCORE_ENVIRONMENT` and mount `./Config` read-only (a change needs a restart, not a rebuild); there is no `.env`.

### Persistence

One `AppDbContext` on PostgreSQL (Npgsql), connection from the `Postgres` section (`postgres` service in the container; tests use their own Testcontainer). Repositories use `IDbContextFactory<AppDbContext>` for short-lived, Blazor-safe contexts. EF migrations run at startup (`MigrateDatabaseAsync`) and seed an `eval` service user (no Keycloak subject, used by `/admin/eval/turn`). `HeroSnapshot.CharacterSheet` is a JSON column; chat turns are `ChatTurn` rows per signed-in user.

**Two logins and row-level security.** Migrations run on the owner login; the app connects as the non-owner `dnd_app` (`Postgres:AppUser`, same password unless `Postgres:AppPassword`), created by devinfra's `dnd-app-role-init` (profile `dnd`). It must not be a superuser, bypass RLS or belong to a group role — `DbRoleGuard` refuses to start otherwise. FORCE RLS decides which campaign, hero, history, note, log, combat, Bastion, aura, hero state, spell loadout, saved encounter, campaign encounter and session rows each user may read or change; the database is the source of truth, and `CampaignAccess` (`Features/Campaigns/Access`) asks the same questions in C# so pages hide what a user can't use. The current user reaches Postgres through `DbSessionContext` (`RunAsUser`), set by `DbSessionMiddleware` (HTTP, MCP) and `DbSessionCircuitHandler` (Blazor). Work that must see every row (purge, cleanup, admin delete, the fight's background save and journal cleanup) enters `EnterSystemMode(reason)`, which is logged. Rules that touch other people's rows (invites, leave, remove, role change, moving a hero out, deleting a campaign) are checked `SECURITY DEFINER` functions. Database tests run as `dnd_app`, so RLS is exercised in every test.

**Read-only viewing session.** While an admin views as a user, every connection runs as the target user with `default_transaction_read_only` on (system mode included). A write fails with 25006 → `LookOnlyException`; `FightService`, `RollService` and the chat refuse or skip saving. The only exception is `ViewAsRepository.EndAsync(allowWrite: true)`, and a test enforces that. `ViewAsSessions` is admin-only under RLS; the viewed user reads their notice through `SECURITY DEFINER` functions.

**Campaign members.** The creator is the Owner; they invite users by **exact email** as Co-DM, Player or Viewer (20 invite attempts an hour). Invitees accept or decline on the Campaigns page; each player brings **their own** heroes and Bastions ("+ Add hero" / "+ Add Bastion"). A public campaign is readable by every signed-in user as a Viewer; notes, the member list (the "Players" tab) and the players' usernames on the hero cards stay hidden. **History** (DM-written session entries) is written by the Owner and Co-DMs and read by everyone who can open the campaign; **notes** are private sticky notes of their writer (Owner, Co-DM or Player; no one else reads them, except that an admin's look-only view of a user shows that user's notes, by decision). When an owner is hard-deleted, their campaigns with other members become archived and frozen; an admin may delete one after a year archived, and the daily purge removes archived campaigns with no members.

**Sessions.** A campaign's journal (Sessions tab, `Features/Campaigns/Sessions`): `CampaignSessions` (at most one open), a nullable `SessionId` on history entries, notes and log entries, and `CampaignSessionEncounters`. The Owner and Co-DMs of a live campaign write; everyone who can open it reads, encounter links DMs only. A trigger files a row added without a session in the open one, unless that session was quiet for 12 hours (`SessionRepository.QuietTime`; only what happened before the first such quiet counts). Foreign keys are (campaign, session); deleting a session clears the links and deletes nothing else. Writes go through `SessionRepository` (a text saved with its session takes a `SessionPick`), announced as `CampaignPart.Sessions`. **Rule:** a new source of events gets its `SessionId` from that trigger and is read in `SessionJournal` as the user, so its own row-level security decides.

**Who is in the session.** `CampaignSessionPlayers` (`Joined`, `NotToday`, `Left`, `TakenOut`; no row = not answered) and `CampaignSessionHeroes` say who joined a session and with which heroes; a hero is in it while its owner is `Joined`, and an ended session keeps its rows. Members and admins read them (a watcher of a public campaign does not). `AttendanceRepository` writes them only through `SECURITY DEFINER` functions (`app_session_*`), which check the caller: a player joins with their own heroes, the Owner and Co-DMs take people and heroes out and put them in, and running a session joins the DM. Joining takes the user out of the open sessions of other campaigns. The database judges the 12 hours with its own `now()`, so a test of attendance runs its clock at real time. **Rule:** what takes "the party" asks `AttendanceRepository.HeroIdsAsync` (null = no session, so all heroes): starting a fight, "+ Party" and the party rest's first ticks do. Heroes who come in during a fight join it (`IFightLateHeroes`), and only those, so a hero the DM removed stays away. **Online** (`Features/Live/CampaignPresence.cs`) is only the colour of the dot: who has a page of the campaign open, in memory, never a "View as"; pages are told 5 seconds after someone went, so a reload does not flicker. Both are announced as `CampaignPart.Attendance`.

**Live updates.** Open pages follow other people's saves through our SignalR hub (`/hubs/live`, `Features/Live`): a repository or service announces after its commit with `ILiveAnnouncer` (`CampaignChanged` / `InvitesChanged`), `LiveWorker` sends it to the campaign's or user's group, `wwwroot/live.js` hands it to `LiveUpdates.razor`, and the page reads that part again as its own user. Messages carry ids and a kind, never content. **Rule: a new write to campaign, hero, history, note, log, combat, member, Bastion, aura, hero state, spell loadout, campaign encounter, session or map data must announce after it commits**: write it through `CampaignWriter` (`Features/Campaigns/Writes`), which turns a database refusal into a result and announces once after the commit (`CampaignWriteGuardTests` blocks new hand-written copies). A page must never replace unsaved text or edits (`EditNotice`; `@key` on lists that can reorder). Start a reload only from the component callback, never from a timer or `Task.Run` (no database user there). Queue and groups are in memory: **one copy of the app** only. Script tests: `node --test DndMcpAICsharpFun.Tests/Live/Js/`.

**Buttons that save.** **Rule:** a button that saves uses `UiAction` (`CompanionUI/Live`; message line `ActionMessage.razor`): it ignores a second press, shows the refusal or failure and unlocks. `SaveActionGuardTests` blocks new hand-written busy flags. A typed value, select or tick box that saves on its own is never ignored: it saves at once or waits its turn.

**Encounter library.** `SavedEncounters` belong to one user (owner-only RLS, 200 each, 30 monster lines); `CampaignEncounters` are copies kept in a campaign (`EncounterLibraryRepository`, `Features/Encounters`): added by the Owner or a Co-DM of a live campaign from an encounter they own, read and removed by Owner/Co-DM only (players and viewers never see them), never edited, and unchanged when the source is edited or deleted (the link is cleared; announced as `CampaignPart.Encounters`). The Scratchpad saves and loads them; the campaign page's Encounters tab lists a campaign's copies as "Not used" or "Defeated". **One fight is one encounter:** `FightService.StartEncounterAsync` writes the fight, its monsters and the party in one transaction, and nothing adds an encounter to a running fight. A 2024 budget is a maximum (the rating is the smallest budget that covers the monsters), a 2014 threshold is where a band starts; lists rate 2024 rows anew (`ListedRating`). "Defeated" is not stored on the copy: it is `Combats.Defeated` of an ended fight with that `CampaignEncounterId`, set in the end review and cleared by "Set to not used".

**Maps.** Each user's own maps are on `/maps` (`MapLibrary.razor`); a campaign links them on its Maps tab (`MapsTab.razor`, link `?tab=Maps`; `MapPicker` adds) and the Game table's Map tab shows one (`Features/Maps`). Rows are `Maps` (the library) and `CampaignMaps` (the link: visible, on table); pictures are never in the database but in devinfra's SeaweedFS (bucket `dnd-maps`, section `MapGeneration`, the one object for all map settings; empty = maps not available). RLS: a library map is its owner's, and others read it only through a link they may read; the Owner and Co-DMs link their own maps and change links; everyone else, **admins included, reads only maps visible in that campaign**; one map per campaign is on the table. 200 maps a library, 100 a campaign. A member who goes (leaving, removal, Viewer) takes their maps out. **Rule:** a new map or a deletion goes through `IMapService` (it orders picture and row), and a picture reaches a browser only through its two routes (`/maps/{id}/image`, `/campaigns/{id}/maps/{mapId}/image`), which read the row as the user first. Link writes, renames and deletions announce `Maps` to each campaign concerned. Every upload is decoded and written again as WebP (`MapImages`). `MapImageCleanupWorker` removes week-old pictures that no row names, so a bucket belongs to one database only. Never log a map's name or picture key.

**Drawn maps.** `Features/Maps/Generation`: `MapGenerator` draws one map at a time through ComfyUI (devinfra group `image`, `MapGeneration:BaseUrl`; empty = no prompt on the `/maps` page, where drawing lives). ComfyUI and Ollama share the 8 GB card, so `GpuTurn` (`Infrastructure/Ollama`) holds back new Ollama requests, unloads every model, and opens again whatever happens; a drawing takes 3 minutes at most and is refused during an eval. **Rule:** an HTTP client that makes Ollama load a model has `GpuTurnHandler` before `AddDndResilience`; health checks never wait. The picture stays in memory until **Keep**. Never store or log the description, nor an answer of ComfyUI (its errors repeat it).

**The running fight.** Akka.NET actors (`Features/Combat/Live/`, `Extensions/AkkaExtensions.cs`): `TablesActor`, one `TableActor` per campaign, one persistent `FightActor` per running fight; no cluster, so **one copy of the app** only. The fight actor is the live copy; each change is journaled (Postgres schema `akka`) before it is confirmed, and the `Combats`/`Combatants` rows follow in the background within about a second (system mode), finished before a fight ends. After a restart a fight comes back from the journal, or from the rows; journals of finished fights are removed at startup. **Rule:** pages read and change a running fight only through `FightService`, which checks the role on every call; nothing else writes those rows. **Rule:** what players and viewers get is made by `PlayerFightViews.For` in C# (players have no rights on the fight tables); a new fighter field is secret until added to `PlayerFightView` on purpose. Never log a fight's state, commands or events. `FightRules` holds the rules as pure functions; a new column that changes during a fight must also go into `SyncFightAsync`. Undo (`UndoHp`) takes back the DM's last hit or heal and is refused once the fighter's HP is no longer what that step left.

**Table rolls.** The Game table's dice box (`CompanionUI/Components/DiceBox.razor`, rules in `CompanionUI/Live/DiceBoxRules.cs`) rolls through the campaign's `TableActor` (`rolls` child `RollsActor`, one message at a time). **Rule:** pages roll, allow a reroll and reroll only through `RollService`, which checks the role and the caller's own hero on every call; faces come only from the server (`CryptoRandomSource`). Each roll's final result is one `Roll` log entry (a reroll updates it), announced as `CampaignPart.Rolls`. Bonuses come from `Features/Dice/RollBonuses` (pure); when an input can't be read the roll says "bonus unknown" — never guess. Reroll allowances are in memory only (lost on restart and after the actor's 30-minute idle stop, by design); the actor tells pages which rolls it can still allow. A live reload replaces the box and the history, never the picker's state.

**Hero page.** `HeroDetail.razor` only draws: every rule is in `HeroPageModel` and `HeroEditor` (`CompanionUI/Pages/Campaigns`), every read and write goes through `IHeroPageSource`. **Rule:** the model has no Blazor types and never navigates (it returns a `HeroPageStep`), and after every await it checks that the same hero is still open. Test new rules on the model with the fake source (`HeroPageModel*Tests`).

**Hero's current state.** What a hero has used up (current and temporary hit points, used slots, Pact Magic slots, spent Hit Dice, exhaustion) is one `HeroStates` row per hero (`Features/Campaigns/State`), made by a trigger with the first version. The hero's owner and the campaign's Owner and Co-DMs change it on the hero page's "Now" panel; a running fight holds the hit points, and its end writes them there without a new version. **Rule:** a page that shows a hero's HP asks `IFightHeroHp` too, so it shows the fight's number while the hero is in one. **Rule:** maximums come from the sheet and are never stored; a change is one `HeroStep` through `HeroStateRepository`, whose limits are pure functions in `HeroStateRules`. The sheet's `CurrentHitPoints` is only a copy written at save time and `UsedSpellSlots` is unused: read `Hero.State` (`CurrentHpGuardTests`). An unknown Hit Die is named, never guessed.

**Exhaustion.** The level is on `HeroStates` only; what it does (2014 and 2024) is worked out by `ExhaustionRules` (`Features/Campaigns/State`, pure) and never stored on the hero. **Rule:** a page or rule that needs a hero's maximum or speed asks `ExhaustionRules`, not the sheet. A roll with exactly one d20 takes the level the server reads at that moment (`RollService`). A fighter keeps the maximum its hero joined with (`HeroMaxHp`): a 2014 level halves or restores that one, never the sheet's of now, because only the DM sets a fighter's maximum. The Game table's "Hero" tab and the hero page share `HeroNowModel`.

**Rests.** `Features/Campaigns/Rests`: `RestRules` (pure) says what a short or long rest gives in 2014 and 2024; the preview and the rest are the same call. `RestRepository` holds the hero's `HeroStates` row, rolls the Hit Dice on the server and writes one `Rest` log entry per finished rest in the same transaction. A short rest stays open (`HeroStates.ShortRest`) until it is finished or cancelled, and a trigger closes it when its hero joins a fight; nobody rests in a fight, and no party rest starts while the campaign has one. The Owner and Co-DMs rest the party on the Game table's Fight area while no fight runs (`PartyRestCard`). **Rule:** a long rest carries the `UpdatedAt` the page showed (`StateStamp`), so everything that changes what a hero has used up, or its sheet, must move it. A hero's fighter takes its HP from the locked state row, never from an earlier read.

**Feature uses.** Counters of limited features (Rage, Second Wind, Ki …) come from the list `featureUses` in `books/canonical/phb14.json` and `phb24.json` (each entry quotes the sentence of the book that says it) and reach Postgres as `FeatureUses` rows through "Rebuild rule tables". `FeatureUseRules` (`Features/Campaigns/State`, pure) works out a hero's counters and maximums from the sheet; `HeroStates` keeps only what is spent (`UsedFeatures`) and the hero's own counters (`OwnCounters`, at most 20). **Rule:** no code names a feature and no number is guessed: a new or corrected counter is an entry in the book file (`notFor` names the species variants that replace a trait), checked by `FeatureUseBookTests` and `FeatureUseRecordingTests` (record again with `UPDATE_RECORDING=1` only for a wanted change and read its diff). A feature without a clear number is listed as "count not in the books".

**Armour class, speed, initiative.** `SheetNumberRules` (`Features/Resolution`, pure) works them out, with Defense, Draconic Resilience, Monk speed and Alert. A number typed by hand is kept as a difference (`ArmorClassAdjustment`, `SpeedAdjustment`, `InitiativeAdjustment`), so it survives a level-up or an armour change.

**Copying a hero.** "Copy to campaign" on the hero page (`HeroRepository.CopyToCampaignAsync`) makes a new hero from a saved version in another campaign of the same edition: only the hero's owner may, the copy starts with a fresh `HeroStates` row (full HP, everything unspent), and the original is not touched. The build link is copied; versions, loadouts, Bastion links and auras are not.

**Level-up choices.** `LevelUpEngine` (`Features/LevelUp`) plans a level and replays a hero's history; each kind of pick is one class in `Features/LevelUp/Choices` (when it is due, what a new answer may not be, what it does to the sheet), listed in order in `LevelChoices.All`. **Rule:** a new kind is a new class there with its key in `ChoiceKeys` and a case in `LevelChoiceContractTests`; keys are stored in saved heroes, so never change one. Never ask with a guessed number: when the books have no count, give a note. The app rolls a level's hit die on the server, once per level (`LevelStep.HpRolled`); it is never typed. `LevelPlanRecordingTests` compares every class at levels 1 to 20 with a recorded file; record again (`UPDATE_RECORDING=1`) only for a wanted change and read its diff.

**Chat tools.** Each of the 14 companion tools is one class in `Features/Chat/Tools` (`ICompanionTool`), offered to the chat and the MCP server alike. **Rule:** a new tool is a new class there, registered in `AddCompanionTools()`, whose order is the order the model sees. The user comes from `CompanionToolContext`, never from a parameter. `CompanionToolRecordingTests` compares names, texts, parameters and order with a recorded file; change it only on purpose, because that changes the chat's behaviour and needs an eval run the owner agreed to.

### Tests

Tests use a **real Postgres** Testcontainer and the auth tests a **Keycloak** one (realm `Dnd`), so **Docker must be running**. There is no SQLite anywhere. Blazor components are tested with bUnit under `DndMcpAICsharpFun.Tests/Components/`. The whole suite is one run (`dotnet test --project DndMcpAICsharpFun.Tests`); never split it into several programs.

**When to run what.** While working, run only the tests of what changed (`--filter-class "*Name*"`). The whole suite runs once, right before a commit of code; a commit of only docs or specs needs none.

**Containers that stay.** Postgres and Keycloak keep running after a run (`KeptContainers`, label `dnd-tests`, about 1 GB of memory), so only the first run after a restart waits for them; other settings, realm files or migrations are noticed by a fingerprint. Start over with `docker rm -f $(docker ps -aq --filter label=dnd-tests)`.

**One database server.** `PostgresServer` migrates one template (again only when a migration changed), and each class with `[Collection("postgres")]` and `PostgresFixture` borrows a copy of it, emptied before every test, so classes run side by side. A test that changes a database login goes in the collection `postgres-roles`; a query on the server's own tables filters on its own database.

**Rules for a new test.** We write tests to cover our logic, never for a number or for the sake of it. A test must be able to fail for a reason a user would notice.

- Test a rule once, at the lowest place that has it: a pure function before a repository, a repository before a page. A page test covers only what a page can break (who sees it, a second press, a refused save, unsaved text).
- A table of values is one test that checks every row inside an `AssertionScope`, not one test per row.
- No tests for exact wording, CSS, markup order, getters, defaults or registrations.
- `UiAction` is tested once (`Live/UiActionTests`): no page repeats its second press, failure or look-only test unless the page adds a rule of its own.
- Before deleting a test, check that its logic is covered elsewhere: compare coverage before and after, and put back what only it covered.
- No tests for a one-off migration once it is live: a changed migration already runs them all from the start.
- Start a database, an actor system or a page only when the rule needs it, and never wait for a fixed time.
- Always keep a test for who may read or change what, lost data, rules and numbers from the books, the fight's restart, and every bug fixed.

> The chat model's provider is chosen by `ChatModel:Provider` (`Ollama` by default; `OpenAI` = any OpenAI-compatible server such as Strata, with `ChatModel:BaseUrl`, `Model`, `ApiKey`; unset keys fall back to `Ollama:*`); embeddings and ingestion always stay on Ollama.
>
> The chat is an MCP **client** of this host's own MCP server over loopback (`McpClient:Url`), initialised lazily to avoid a startup deadlock. `Mcp:ApiKey` and `McpClient:ApiKey` must match.

### Sign-in

Keycloak is the only sign-in: realm `Dnd` in the devinfra stack (`~/projects/scriptsRepo/docker`), public address `http://localhost:8180/realms/Dnd` (localhost so MCP clients can sign in over plain http). The container reaches it through `Keycloak:BackchannelUrl` (`http://keycloak.pcc.localhost`) (devinfra's Traefik answers `*.pcc.localhost` as network aliases; `host-gateway` does not work). Admin = realm role `dnd-admin`. The `dnd-web` client secret is `Keycloak:ClientSecret` in appsettings (empty fails startup).

Accounts are managed in the app under **Admin ▸ Users** (`/admin/users`): create (Keycloak emails a set-password link back to `Keycloak:AppBaseUrl`), disable/enable, reset email or temporary password, admin role, soft delete with a purge 6 months later (`UserPurgeWorker`), restore. The app uses Keycloak's admin API with the `dnd-web` service account. Disabled and deleted users lose web, open-circuit and MCP access within a minute; a removed admin role ends that person's open pages and views as fast (`AdminRoleMembers`; the role must be given directly, not through a Keycloak group). "Change password" goes to Keycloak (`kc_action=UPDATE_PASSWORD`); the app never sees a password. Realm mail goes to Mailpit (`http://mailpit.pcc.localhost`); the realm uses the `dnd` theme. The app is also at `http://dnd.pcc.localhost` (MCP stays on `localhost:5101`). On a realm imported before the service account existed, run `docker/keycloak/apply-dnd-realm.sh` in `~/projects/scriptsRepo` once; if the devinfra volume already holds the `Dnd` realm, import skips it, so set its `frontendUrl` to `http://localhost:8180` by hand.

**View as.** An admin starts a look-only view of a user from **Admin ▸ Users** (`POST /view-as/{userId}`, `POST /view-as/exit`; both check antiforgery in the handler). The viewing cookie carries the target's ids, no roles, and `view_by`, `view_id`, `view_until`. A view ends after 30 minutes, on Exit, or when the admin is no longer active, the target is deleted or the record has ended. Each view is recorded; the user sees "An admin viewed your account (look only) on <date>" until dismissed. The UI shows a banner with Exit, and a "Look only" bar with Continue when a change is refused.

### Chat-quality eval in the app

**Admin ▸ Eval** (`/admin/eval`, admin-only; `/quality` redirects there) shows the history and starts/cancels runs. Runs live in Postgres (`EvalRuns`/`EvalCaseResults`); the runner core `Features/Eval/Runner` is shared with `Tools/ModelEval`; compose mounts `./Tools/ModelEval:/app/eval:ro` (`Eval__CasesDir`/`Eval__ReportsDir`). One run per question, the configured chat model, one run at a time; old JSON reports import once and on demand.

### MCP access and personal keys

Personal keys are made and revoked on `/mcp-access`: `dndmcp_...`, shown once, sent as `X-Mcp-Api-Key` to `http://localhost:5101/mcp`, acting as their user; revoking takes effect on the next request. `/mcp` also accepts a realm access token (`Authorization: Bearer`, audience `http://localhost:5101/mcp`) and advertises `/.well-known/oauth-protected-resource`; Claude Code signs in with `claude mcp add --transport http dnd http://localhost:5101/mcp` then `/mcp`. Self-registered clients get `offline_access` (lasts until 30 days unused). The shared `Mcp:ApiKey` sees the six lookup tools (`search_dnd`, `search_entities`, `list_entities`, `get_entity`, `search_lore`, `search_web`); a personal key also sees the 14 companion tools.

`edition` is exactly `"2014"` or `"2024"`: required on the core-book tools (a `campaignId` you run or play in, or a `heroSnapshotId`'s campaign, can supply it), optional on `ask_setting_lore`, `search_lore`, `get_entity`, `search_web` and `plan_downtime`. An explicit `edition` wins over the campaign's; missing or invalid is a tool error. Examples: `DndMcpAICsharpFun.http`.

### Key project settings

Build configuration is centralized at the repo root — edit there, not in csproj files:

- `Directory.Build.props` — `net11.0`, nullable, implicit usings, **warnings-as-errors** for every project
- `Directory.Packages.props` — ALL NuGet versions (Central Package Management); `PackageReference`s are version-less
- `Directory.Build.targets` — shared test stack for projects with `<IsTestProject>true</IsTestProject>`
- `Build/GenerateCanonicalSchemas.targets` — regenerates `Schemas/canonical/*.schema.json` via `Tools/SchemaGenerator`; incremental (delete `obj/canonical-schemas.stamp` to force, `SkipCanonicalSchemaGen=true` to bypass)

### Structured Entity Extraction

Qdrant holds `dnd_blocks` (prose chunks) and `dnd_entities` (typed records: Class, Monster, Spell, …, each embedded from its `canonicalText`). `books/canonical/<book-slug>.json` is the hand-correctable source of truth for entities. For adding or re-ingesting a book, extraction routes, sidecars and the **always-pass-`fivetoolsSourceKey`** rule, use the `book-ingestion` skill.

## Observability

Provided by the shared **devinfra** stack in `~/projects/scriptsRepo/docker` (`obs` profile): Prometheus, Grafana, Tempo and the OTel collector live there. UIs via its Traefik at `*.pcc.localhost`:

| Service | URL | Notes |
| --- | --- | --- |
| Grafana | <http://grafana.pcc.localhost> | Dashboards incl. this app's .NET-runtime, Qdrant and Ollama boards |
| Prometheus | <http://prometheus.pcc.localhost> | Scrapes the app via the OTel collector |
| pgAdmin | <http://pgadmin.pcc.localhost> | Browse/query the Postgres tables |
| Qdrant UI | <http://qdrant.pcc.localhost/dashboard> | Vector collection browser |
| Langfuse | <http://langfuse.pcc.localhost> | One trace per chat and eval question (`obs` + `llmtrace`); admin "Open trace" links; eval runs as experiments; 30-day retention |

> `/metrics` is guarded by the admin API key (`AdminApiKeyMiddleware` covers `/admin` and `/metrics`): scrapers send `X-Admin-Api-Key`. `OpenTelemetry:Enabled: false` disables it.

**Langfuse from Claude Code.** `.mcp.json` has a `langfuse` HTTP server whose `headersHelper` builds the auth header from devinfra's `docker/config.conf` on each connect (dev only; nothing secret committed; runs after the trust dialog). Read tools (`list`, `get`, `query`, `render`, `load`) need no prompt; writes prompt. v4 `events_only` refuses the dataset-run tools — use `listExperiments`.

## API Contracts

`DndMcpAICsharpFun.http` is the authoritative runnable reference for all API endpoints.

**Rule:** when you touch any HTTP endpoint (`MapGet`, `MapPost`, `MapPut`, `MapDelete`) — adding, renaming, removing, or changing its contract (auth headers such as `X-Admin-Api-Key`, query parameters, request/response shape) — update `DndMcpAICsharpFun.http` in the same commit. Every route needs an example that matches its current auth and parameters.

**Rule:** `dnd-mcp-api.insomnia.json` (Insomnia v4, imported into Yaak via **File → Import**) must match the `.http` file in the same commit.

## Markdown docs

Hand-authored markdown (`README.md`, `CLAUDE.md`, `docs/`) must pass markdownlint with **zero errors**.

**Rule:** after writing or editing one, run the `/lint-md` skill, or `pnpm lint:md:fix` then `pnpm lint:md` (must report `0 error(s)`), before committing. Config: `.markdownlint-cli2.jsonc` (openspec specs excluded). Run `pnpm install` once if `node_modules/` is missing.
