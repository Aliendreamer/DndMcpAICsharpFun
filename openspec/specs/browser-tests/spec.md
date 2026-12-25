# browser-tests Specification

## Purpose
One test in a real browser that proves sign-in, "Change password" and sign-out through Keycloak work together with our scripts and security headers. It is run by hand.

## Requirements

### Requirement: Run only on demand

The browser tests SHALL be a project of their own that compiles with the solution and runs only when started by name.
`dotnet test` of the solution or of the main test project SHALL NOT start a browser test, a browser or the app.

#### Scenario: A normal test run

- **WHEN** `dotnet test` is run at the repository root
- **THEN** only `DndMcpAICsharpFun.Tests` runs, and no browser starts

### Requirement: Nothing of the owner's is touched

A run SHALL use only its own app, database, Keycloak users, Qdrant and folders, and SHALL NOT read developer or
production settings. It SHALL refuse to start the app when the configuration names another address, or port 5101.

#### Scenario: A setting points outside

- **WHEN** the final configuration has a host that is neither loopback nor a container of the run
- **THEN** the run fails before the app starts and names the setting

### Requirement: The browser needs no PowerShell

A run SHALL install the headless Chromium it needs by itself, without `pwsh` and without root.

#### Scenario: First run

- **WHEN** no browser is installed for this Playwright version
- **THEN** the run installs it and goes on

### Requirement: Sign-in and sign-out work

A test SHALL sign a player in through Keycloak's page, see their campaign on a connected page, be refused on an admin
page, reach Keycloak's page through "Change password" and sign out.

#### Scenario: Signed out again

- **WHEN** the player signs out and opens the campaign's address
- **THEN** they are sent to Keycloak's sign-in page

### Requirement: A broken page fails

Every path SHALL fail on Blazor's error bar, an uncaught script error or a security-policy refusal in the browser
console.

#### Scenario: A blocked script

- **WHEN** the security policy refuses something a page loads
- **THEN** the path fails and shows the console line

### Requirement: A failure can be looked at

A failed path SHALL leave, per browser, a trace, a picture of the page and the console text in a git-ignored folder.
A passed path SHALL leave nothing.

#### Scenario: A failed step

- **WHEN** a path fails
- **THEN** the run's output names the folder with these files
