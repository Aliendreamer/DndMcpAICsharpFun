## MODIFIED Requirements

### Requirement: Session prep composes a campaign-scoped grounded packet

The system SHALL compose a session-prep packet for a campaign in which the caller is the Owner or a Co-DM by combining
the shipped encounter, NPC, and setting-lore surfaces: an encounter built for the campaign's party (themed, at the
requested difficulty), an NPC generated for a caller-chosen archetype, and setting lore hooks derived from the theme and
scoped to the campaign's setting. Each sub-result SHALL retain its own grounding (the encounter's math, the NPC's real
stat block or re-pick roster, the cited lore passages). The campaign access check (`CampaignAccess`: Owner or Co-DM)
SHALL be enforced before any prep work such that a campaign in which the caller is not Owner or Co-DM — a Player, a
Viewer, a public watcher, an admin or a non-member — is rejected.

#### Scenario: Prep returns the three grounded pieces for an owned campaign

- **WHEN** session prep is requested by the campaign's Owner or a Co-DM, with a theme and an NPC archetype
- **THEN** it SHALL return a packet containing the built encounter, the generated NPC, and the setting lore hooks, each carrying its own grounded result

#### Scenario: A foreign campaign is rejected before any prep

- **WHEN** session prep is requested for a campaign in which the caller is a Player, a Viewer or not a member
- **THEN** the request SHALL be rejected (unauthorized) and SHALL NOT compose a packet or reveal that campaign's party or setting

#### Scenario: Lore hooks are derived from the theme and setting-scoped

- **WHEN** the packet's lore hooks are produced
- **THEN** they SHALL come from a question derived from the theme, scoped to the campaign's setting; a campaign with no setting SHALL yield unscoped hooks (drawn from the corpus at large, not restricted to a setting) while the encounter and NPC are still returned
