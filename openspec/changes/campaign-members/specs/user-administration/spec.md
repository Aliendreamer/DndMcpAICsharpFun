## MODIFIED Requirements

### Requirement: Purge after six months

A background job SHALL run daily and, for every Deleted account whose purge date has passed, delete every row the user
owns (heroes, Bastions, chat turns, notes, campaign memberships, MCP keys and any other per-user data) and the user row,
and delete the Keycloak account. Each campaign the user owns SHALL instead be archived: it SHALL stay, read-only, with
its party, shared notes, log, Bastions and the other members' heroes and Bastions frozen inside it, and only the
owner's DMs and Private notes SHALL be deleted. The same daily job SHALL delete an archived campaign once it has no
members left. A failure for one account SHALL be logged and SHALL NOT stop the others; the failed account is retried
the next day.

#### Scenario: Purge due account

- **WHEN** the job runs after `bob`'s purge date
- **THEN** `bob`'s data and local row are gone, each campaign `bob` owned is archived, and Keycloak no longer has `bob`

#### Scenario: Not yet due

- **WHEN** the job runs before an account's purge date
- **THEN** that account and its data are untouched
