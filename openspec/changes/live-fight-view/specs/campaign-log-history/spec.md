## MODIFIED Requirements

### Requirement: Ending a combat drops a combat breadcrumb entry

When a combat is ended, the system SHALL persist a `Combat`-kind `CampaignLogEntry` for that campaign
summarizing the fight (combat name, round count, combatant summary), so the timeline records that the
fight happened. The breadcrumb SHALL be saved revealed (not hidden) and SHALL be ownership-scoped like
every other log entry. Because every member can read it, the combatant summary SHALL use the names for players, SHALL
leave out fighters still hidden, and SHALL hold no monster HP.

#### Scenario: Ending a combat records a breadcrumb

- **WHEN** a combat is ended for a campaign
- **THEN** a `Combat` log entry SHALL be persisted for that campaign and SHALL appear in the campaign log

#### Scenario: A fight with secrets ends

- **WHEN** a fight ends with a renamed monster and a fighter that was never revealed
- **THEN** the entry holds the name for players, no monster HP, and neither the hidden fighter nor a count including it
