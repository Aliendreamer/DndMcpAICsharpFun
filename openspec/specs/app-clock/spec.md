# app-clock Specification

## Purpose
Gives the app one replaceable source of wall-clock time, so every time-driven behaviour and every stored timestamp can
be tested at an exact moment.

## Requirements

### Requirement: App code MUST take wall-clock time from the injected clock

Every place in the host's code (API, MCP server, Blazor UI, domain and persistence) that needs the current time SHALL get
it from the single clock registered with the host, which in production is the system clock. App code MUST NOT read
`DateTime.UtcNow`, `DateTime.Now`, `DateTime.Today`, `DateTimeOffset.UtcNow` or `DateTimeOffset.Now` directly. Developer
tools under `Tools/` and test code are exempt.

#### Scenario: A direct clock read is rejected

- **WHEN** app code outside `Tools/` contains a direct read of `DateTime.UtcNow`
- **THEN** the test suite MUST fail, naming the file and line

#### Scenario: Production uses the system clock

- **WHEN** the host starts normally
- **THEN** stored timestamps MUST be the current UTC time, as before this change

### Requirement: Stored timestamps MUST come from the clock and be UTC

Every created, updated, used, ended, ingested or decided timestamp the app stores SHALL be the clock's current time at
the moment of the write, in UTC. A record MUST NOT be stored with an unset (default) timestamp.

#### Scenario: A note is created at a fixed time

- **WHEN** the clock reads 2026-01-02T03:04:05Z and a note is created
- **THEN** the stored note's created and updated times MUST both be 2026-01-02T03:04:05Z with UTC kind

### Requirement: Time-driven behaviour MUST follow the clock

The personal MCP key "last used" refresh, the named-entity lookup cache age, and the chat rate-limit window SHALL be
measured against the injected clock, with their current intervals unchanged.

#### Scenario: Key last-used refresh waits for the interval

- **WHEN** a personal key was last touched less than the touch interval ago by the clock and is used again
- **THEN** its last-used time MUST NOT be rewritten; once the clock passes the interval, the next use MUST rewrite it

#### Scenario: Entity lookup cache expires by the clock

- **WHEN** the clock advances past the lookup cache's maximum age
- **THEN** the next lookup MUST rebuild the cache
