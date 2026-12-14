## MODIFIED Requirements

### Requirement: Per-user encounter tools with campaign-scoped party resolution

The system SHALL expose two per-user chat tools, `rate_encounter` and `build_encounter`, that close
over the authenticated session user id and never accept a user or campaign id as a trusted argument
across the shared-key boundary. When a `campaignId` is given, the party SHALL be resolved from that
campaign's heroes' levels only after `CampaignAccess` confirms the caller is the campaign's Owner, a Co-DM or a
Player; a campaign in which the caller is only a Viewer (including a public watcher) or not a member SHALL be
rejected. An explicit `partyLevels` argument SHALL override the campaign
party for hypothetical parties. When neither `campaignId` nor `partyLevels` is supplied, the tool
SHALL return a clear error rather than guess.

The `rate_encounter` tool SHALL accept its monsters as structured `{name, quantity}` pairs. Each pair
SHALL be resolved once and contribute `quantity` copies of the resolved monster to the rated set; a
quantity that is absent or not positive SHALL be treated as one, and the per-pair copy count SHALL be
clamped to a fixed safety maximum so a single pair cannot balloon the rated set. The `build_encounter`
tool SHALL echo its result grouped by monster with counts (e.g. "8× Goblin") rather than listing each
repeated monster separately.

#### Scenario: Party resolved from the caller's own campaign

- **WHEN** `build_encounter` is called with a `campaignId` of a campaign in which the caller is Owner, Co-DM or Player
- **THEN** the party SHALL be the levels of that campaign's heroes

#### Scenario: Another user's campaign is rejected

- **WHEN** a tool is called with a `campaignId` of a campaign in which the caller is not a member, or is only a Viewer
- **THEN** the call SHALL be rejected (unauthorized) and SHALL NOT reveal that campaign's party

#### Scenario: Explicit party overrides the campaign

- **WHEN** `partyLevels` is supplied
- **THEN** the encounter SHALL be computed for that explicit party regardless of any campaign

#### Scenario: Missing party is an explicit error

- **WHEN** neither `campaignId` nor `partyLevels` is supplied
- **THEN** the tool SHALL return a clear error asking for a party, not a guessed default

#### Scenario: Rate accepts monster quantities

- **WHEN** `rate_encounter` is called with a `{name, quantity}` pair such as `{ "goblin", 8 }`
- **THEN** the rated set SHALL contain eight copies of the resolved goblin and be assessed with the count-based math

#### Scenario: Non-positive quantity defaults to one

- **WHEN** a `{name, quantity}` pair has a zero or negative quantity
- **THEN** the pair SHALL contribute exactly one copy of the resolved monster

#### Scenario: Excessive quantity is clamped

- **WHEN** a `{name, quantity}` pair requests more copies than the safety maximum
- **THEN** the contributed copies SHALL be clamped to that maximum rather than expanding without bound
