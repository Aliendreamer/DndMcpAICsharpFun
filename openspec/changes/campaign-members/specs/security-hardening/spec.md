## MODIFIED Requirements

### Requirement: Character-scoped MCP tools authorize by caller identity

MCP tools that read user-owned data (hero snapshots, character sheets) SHALL resolve only data the calling user may
use — their own heroes, or any hero in a campaign where they are the Owner or a Co-DM — not an arbitrary id supplied by
the caller. A request for any other snapshot id SHALL be denied or return no data, and the database's row-level
security SHALL return no row for it. (SEC-08)

#### Scenario: Cross-tenant snapshot access is denied
- **WHEN** `resolve_character_feature` is invoked with a `heroSnapshotId` owned by a different user that is not in a campaign where the caller is Owner or Co-DM
- **THEN** it returns no character data (authorization failure), not the other user's facts

### Requirement: Character-scoped resolution authorizes by caller identity

Character-scoped resolution SHALL authorize by the calling user's identity. `resolve_character_feature`
(or its replacement) SHALL resolve only hero snapshots the signed-in user may use — their own hero, or any hero in a
campaign where they are the Owner or a Co-DM — verified through `CampaignAccess` over the snapshot → hero → campaign →
member chain, and SHALL deny or return no data for any other snapshot id. (SEC-08)

#### Scenario: Owner resolves their own snapshot
- **WHEN** a signed-in user resolves a feature for a snapshot they own
- **THEN** the resolution succeeds

#### Scenario: Cross-tenant snapshot id is denied
- **WHEN** a caller requests a snapshot id owned by a different user that is not in a campaign where the caller is Owner or Co-DM
- **THEN** the resolution returns no character data (authorization failure), not the other user's facts

#### Scenario: Iterating ids does not leak data
- **WHEN** a caller iterates arbitrary snapshot ids
- **THEN** only snapshots they own, or heroes of campaigns where they are Owner or Co-DM, resolve; all others are denied
