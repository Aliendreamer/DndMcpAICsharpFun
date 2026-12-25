# A few tests in a real browser

## Why

Roadmap 57. bUnit has no browser, `LiveHubTests` uses the .NET SignalR client, the script tests run under node and
`SecurityHeadersTests` only reads the header text. That sign-in, our scripts, the live connection and the security
headers work together is checked by hand.

## What Changes

- A new project, `DndMcpAICsharpFun.BrowserTests`, drives the real app in Chromium with Playwright.
- Four paths: sign in and out; a history entry seen live by a second user; a fight followed by a player; a dice roll.
- Run by hand only. Neither `dotnet test` of the solution nor of the test project starts it.
- It brings its own app, database, Keycloak users and Qdrant; it cannot point at the dev app or its data.

Not part of it: phone widths, a layout check, number fields and dialogs, the chat, maps, books, CI.

## Capabilities

### New Capabilities

- `browser-tests`: what the browser tests cover, what they may touch and how they are run.

### Modified Capabilities

None.

## Impact

- **New:** the project; packages `Microsoft.Playwright` and `Microsoft.AspNetCore.Mvc.Testing`; Chromium.
- **Changed:** the solution file, the app's `DefaultItemExcludes` and `InternalsVisibleTo`, `.dockerignore`, the test
  realm file (two users, one more return address), `CLAUDE.md`.
- **No change** to the app's behaviour, its endpoints or its database.
