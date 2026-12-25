# browser-tests

## ADDED Requirements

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
page and sign out.

#### Scenario: Signed out again

- **WHEN** the player signs out and opens the campaign's address
- **THEN** they are sent to Keycloak's sign-in page

### Requirement: Another person's save appears

A test SHALL have a DM and a player on the same campaign and check that what the DM adds to the history appears on the
player's open page.

#### Scenario: A new history entry

- **WHEN** the DM saves a history entry
- **THEN** the player's page shows it without a reload

### Requirement: A player follows a fight

A test SHALL have the DM start a fight and damage the player's hero, and check the player's open Game table.

#### Scenario: A hit

- **WHEN** the DM takes hit points from the hero
- **THEN** the player's page shows the new number without a reload

### Requirement: A roll is drawn and shared

A test SHALL have the player roll on the Game table and check that dice are drawn and that the DM's open page shows
the roll.

#### Scenario: One roll

- **WHEN** the player rolls a d20
- **THEN** their page draws the die and shows the total, and the DM's page shows the same total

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
