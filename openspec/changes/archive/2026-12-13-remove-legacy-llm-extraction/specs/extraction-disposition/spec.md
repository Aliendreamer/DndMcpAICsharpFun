## REMOVED Requirements

### Requirement: Declined candidates are recorded, not silently dropped
**Reason**: Recording model-chosen declines (the none branch) and writing .declined.json belong to the removed LLM path.
**Migration**: None; the programmatic extractor sets Declined directly on entities it keeps for audit.

### Requirement: Disposition is derived from grounding plus signals, not name and confidence alone
**Reason**: The grounding gate and model confidence signals are removed.
**Migration**: None; the programmatic path assigns Accepted or NeedsReview from its own checks.

### Requirement: Uncertain extractions are declined, not persisted as empty shells
**Reason**: Uncertain LLM output, errors.json and the errorsOnly retry are removed.
**Migration**: None.

## MODIFIED Requirements

### Requirement: Each extracted candidate carries a disposition

Every entity in a canonical file SHALL carry exactly one disposition: `Accepted` (typed, eligible for `dnd_entities`), `NeedsReview` (emitted but flagged for human review), or `Declined` (kept in canonical for audit, excluded from `dnd_entities`). The values `Ungrounded` and `Failed` SHALL remain readable in existing canonical files but SHALL NOT be newly produced. The disposition SHALL be persisted on the canonical-JSON entity record.

#### Scenario: Grounded, confident entity is Accepted

- **WHEN** the programmatic extractor emits an entity that passes its checks
- **THEN** its disposition is `Accepted`

#### Scenario: Ungrounded entity is NeedsReview

- **WHEN** the programmatic extractor emits an entity that fails one of its checks
- **THEN** its disposition is `NeedsReview`

#### Scenario: Judge-confirmed fabrication is Ungrounded

- **WHEN** an existing canonical entity carries the legacy disposition `Ungrounded` (set by the removed judge)
- **THEN** it is excluded from `dnd_entities` and its canonical record is retained for audit

#### Scenario: Backward compatibility for already-reviewed data

- **WHEN** an existing canonical entity has no `disposition` field (pre-change data)
- **THEN** it is treated as `Accepted` so prior human-reviewed output is not regressed
