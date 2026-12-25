# A few tests in a real browser

## Why

Roadmap 57. bUnit has no browser, `LiveHubTests` uses the .NET SignalR client, the script tests run under node and
`SecurityHeadersTests` only reads the header text. That sign-in, our scripts, the live connection and the security
headers work together is checked by hand.

## What Changes

- A new project, `DndMcpAICsharpFun.BrowserTests`, drives the real app in Chromium with Playwright.
- One path: sign in, open a campaign, be refused on an admin page, "Change password", sign out.
- Run by hand only. Neither `dotnet test` of the solution nor of the test project starts it.
- It brings its own app, database, Keycloak users and Qdrant; it cannot point at the dev app or its data.

Not part of it (owner, 2026-12-25: the sign-in test is enough): live updates, a followed fight and a dice roll between two
users, which other tests cover; phone widths, a layout check, number fields and dialogs, the chat, maps, books, CI.

## Capabilities

### New Capabilities

- `browser-tests`: what the browser tests cover, what they may touch and how they are run.

### Modified Capabilities

None.

## Impact

- **New:** the project; packages `Microsoft.Playwright` and `Microsoft.AspNetCore.Mvc.Testing`; Chromium.
- **Changed:** the solution file, the app's `DefaultItemExcludes` and `InternalsVisibleTo`, `.dockerignore`, the test
  realm file (two users, one more return address), `CLAUDE.md`.
- **Fixed on the way:** "Logout" and "Change password" did nothing, because Blazor fetched them and the security policy
  blocked the redirect to Keycloak.
