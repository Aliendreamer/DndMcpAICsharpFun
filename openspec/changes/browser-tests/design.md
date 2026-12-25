# Design

## Context

- `PostgresServer`, `KeptContainers` and `KeycloakFixture` in the test project already start Postgres and Keycloak.
- The app will not start without Qdrant, and reads `Config/appsettings.json` before the environment variables.
  That file has `Kestrel:Endpoints:Http` on port 5101 and a log file under `logs/`.
- Not proven: sign-in on `http://localhost` with the app's `Secure` cookies and the app inside the test process.

## Goals and non-goals

- Goal: prove the joints no other test covers, in four paths.
- Goal: a run can never read or change the owner's app, database, Keycloak or Qdrant.
- Non-goal: testing rules again, layout, speed.

## Decisions

**D1. The app runs in the test process.** `WebApplicationFactory<Program>` with `UseKestrel` on port 5199. Kestrel's
configured endpoint wins over that, so `Kestrel__Endpoints__Http__Url` is set to `http://localhost:5199` too. *Other
way:* start the published app as a process: more faithful, but slower and seeding needs its own wiring.

**D2. Not a test project for `dotnet test`.** The project is in the solution, so it keeps compiling, with
`IsTestProject` and `IsTestingPlatformApplication` false. It is run with `dotnet run --project
DndMcpAICsharpFun.BrowserTests`. Task 1 proves that `dotnet test` at the root and on the test project start none of
it; if the solution run does, the project leaves the solution file. The repository has no CI. *Other way:* `Explicit`
tests: a run with nothing to execute may end as a failure.

**D3. The browser is installed by the fixture, without `pwsh`:**
`Microsoft.Playwright.Program.Main(["install", "--only-shell", "chromium"])`, which does nothing when it is there. No
`--with-deps` (needs root): a missing system library fails the run and is named. Plain `Microsoft.Playwright`, not the
`Xunit.v3` package, which names an xunit 1.0 and we are on 4.0.

**D4. Only what the run made itself.** The environment name is `BrowserTests`, so no developer settings file is read.
Environment variables give every address and key: a database copy from the run's `PostgresServer`, the test
Keycloak, a new Qdrant, temporary folders for books, cookie keys and logs, and `http://127.0.0.1:1` for every other
service. Before the app starts, `SettingsGuard` reads the final configuration and refuses any URL or host that is not
loopback or one of the run's containers, and any mention of port 5101. The two model download URLs are exempt, the
reranker being off. The browser context aborts every request to another origin than the app and the test Keycloak.

**D5. Own users and data.** The test realm gets `browser-dm` and `browser-player` (no admin) and the return addresses
of port 5199. Changing the realm file makes a new kept Keycloak container once. Campaigns, members and heroes are
made through the app's repositories in the run's database, after each user signed in once.

**D6. Qdrant** is a new, empty container per run (`qdrant/qdrant:v1.20.4`, as `QdrantFixture`), removed afterwards.
The compose Qdrant is never addressed.

**D7. A failed path leaves something to look at** in `DndMcpAICsharpFun.BrowserTests/TestResults/<path>/`
(git-ignored by `TestResults/`): for each browser a `trace.zip`, a full-page picture and the console text. A passed
path leaves nothing. A trace is opened on <https://trace.playwright.dev>, which reads it in the browser itself.

**D8. Every path also fails** on Blazor's error bar, an uncaught script error or a security-policy refusal in the
console.

## Risks

- Sign-in may not work on plain http. Task 1 finds out first; if it does not, work stops and the owner is told.
- A project that is not a test project may still be picked up, or `dotnet run` may not run xunit v3 as expected.
  Task 1 checks both.
- The linked fixture files tie the two projects: a change there can break the browser build, which compiles with the
  solution.
