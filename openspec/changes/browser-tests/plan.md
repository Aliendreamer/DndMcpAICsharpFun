# Browser Tests Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: superpowers:subagent-driven-development, task by task.

**Goal:** Four paths through the real app in Chromium, run by hand.

**Spec:** `design.md` and `specs/` beside this file. They decide when this plan is unclear.

## Global Constraints

- Serena for every tracked code file; never sed, python or heredoc on code. New `.cs` files end without a newline.
- Warnings are errors. No `git stash`, no `git add -A`. Never read `Config/appsettings.Production.json` or `.env`.
- Never stop, restart or call the owner's app (5101) or the compose containers.
- No fixed waits: wait for an element or a text. Select by role, label or text; add a `data-testid` only where none
  of those is stable.
- Commits on `main` with the session's attribution line. No push.

## Task 1: Proof that sign-in works

**Files**

- Create `DndMcpAICsharpFun.BrowserTests/DndMcpAICsharpFun.BrowserTests.csproj`: `IsTestProject` false,
  `IsTestingPlatformApplication` false, references `Microsoft.Playwright` (1.66.1), `Microsoft.AspNetCore.Mvc.Testing`,
  `xunit.v3`, `AwesomeAssertions`, `Testcontainers.PostgreSql`, `.Keycloak`, `.Qdrant`; links from the test project
  `Persistence/PostgresServer.cs`, `Persistence/PostgresFixture.cs`, `Persistence/TestDb.cs`,
  `Infrastructure/KeptContainers.cs`, `Infrastructure/KeycloakFixture.cs`, `TestPaths.cs` and `Fixtures/keycloak/*.json`.
- Create `BrowserApp.cs` (class `BrowserApp : IAsyncLifetime`: containers, settings, factory, browser),
  `SettingsGuard.cs` (`SettingsGuard.Check(IConfiguration, IReadOnlyCollection<string> ownHosts)`),
  `SignInPathTests.cs` (test `A_player_signs_in_sees_the_campaign_and_signs_out`).
- Modify `Directory.Packages.props`, `DndMcpAICsharpFun.slnx`, `DndMcpAICsharpFun.csproj` (`DefaultItemExcludes` gets
  `DndMcpAICsharpFun.BrowserTests/**`, `InternalsVisibleTo` gets the new project), `.dockerignore`,
  `DndMcpAICsharpFun.Tests/Fixtures/keycloak/Dnd-test-realm.json` (users `browser-dm`, `browser-player`, password =
  name, with email and names; `dnd-web` gets `http://localhost:5199` in `redirectUris`, `webOrigins` and
  `post.logout.redirect.uris`).

**Settings `BrowserApp` sets** (environment variables, before the factory starts): `ASPNETCORE_ENVIRONMENT`
= `BrowserTests`; `Kestrel__Endpoints__Http__Url`; `Postgres__Host/Port/Database/Username/Password`,
`Postgres__AppUser` and `AppPassword` = `dnd_app`; `Qdrant__Host/Port`; `Keycloak__Authority`, `ClientSecret`,
`AppBaseUrl`, `McpAudience`, empty `BackchannelUrl`; `Mcp__ApiKey` = `McpClient__ApiKey`, `McpClient__Url`,
`Admin__ApiKey`; `Reranker__Enabled`, `OpenTelemetry__Enabled`, `Langfuse__Enabled` false; `Ollama__BaseUrl`,
`SearXNG__Url`, `BookExtractor__ServiceUrl` = `http://127.0.0.1:1`; empty `MapGeneration__ServiceUrl` and `BaseUrl`;
temporary folders for `Ingestion__BooksPath`, both `CanonicalDirectory`, `DataProtection__KeysPath` and the Serilog
file path; a high `RateLimit__RequestsPerMinute`. The factory also calls `UseStaticWebAssets`.

**Steps**

- [ ] Project and `BrowserApp`; `SettingsGuard` with one test that a foreign host and port 5101 are refused.
- [ ] Path 1 through Keycloak's own form; the campaign is made with `CampaignRepository` and the player added with
      `CampaignMemberService` after their first sign-in.
- [ ] `dotnet run --project DndMcpAICsharpFun.BrowserTests` passes.
- [ ] `dotnet test` at the root and `--project DndMcpAICsharpFun.Tests` start nothing of it (else: out of the
      solution file, design D2).
- [ ] **Stop and report** if sign-in does not work on `http://localhost`: what the browser showed, no workaround.
- [ ] Commit `test(browser): sign-in path in a real browser`.

## Task 2: The other three paths

**Files:** create `BrowserSession.cs` (class `BrowserSession`: one context per user, `SignInAsync`, the console and
error-bar check, trace and picture on failure), `LiveHistoryPathTests.cs`, `FightPathTests.cs`, `DiceRollPathTests.cs`;
move path 1 onto `BrowserSession`.

**Read first:** `CompanionUI/Pages/Campaigns/HistoryTab.razor`, `CampaignTable.razor`,
`CompanionUI/Components/InitiativeTracker.razor`, `DiceBox.razor`.

- [ ] Path 2: DM and player open `?tab=History`; the DM saves an entry; the player's page shows it.
- [ ] Path 3: a hero of the player; the DM starts the fight and damages it on the Game table; the player's panel follows.
- [ ] Path 4: the player rolls a d20; die drawn, total shown on both pages.
- [ ] Make one path fail on purpose once, see the trace, picture and console file, undo.
- [ ] Commit `test(browser): live history, a fight and a dice roll`.

## Task 3: Docs and finish

**Files:** `CLAUDE.md` ("Tests").

- [ ] Say how to run it and when (after a change to sign-in, `wwwroot` scripts, live updates or the Game table, and
      before a release), and change the one-run sentence to: "never split it into several programs; the one exception
      is `DndMcpAICsharpFun.BrowserTests`, run by hand".
- [ ] `pnpm lint:md`; browser run; whole main suite; `openspec archive browser-tests -y`; commit.
