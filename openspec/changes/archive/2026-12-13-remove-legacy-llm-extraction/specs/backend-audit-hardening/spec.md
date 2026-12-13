## REMOVED Requirements

### Requirement: Decline-recovery SHALL be resume-complete
**Reason**: Decline recovery and checkpoint resume are removed.
**Migration**: None.

### Requirement: Entity ids SHALL derive from the entity's actual type
**Reason**: ForceType resolution belongs to the removed LLM resolver.
**Migration**: None.

### Requirement: Duplicate extraction enqueues SHALL be rejected
**Reason**: It governed extract-entities, which is removed; the rule is restated for the remaining queued jobs.
**Migration**: See the ADDED requirement "Duplicate ingestion enqueues SHALL be rejected".

### Requirement: Destructive re-extraction SHALL keep a backup
**Reason**: The force=true extract-entities route and sidecar writers are removed.
**Migration**: None; extract-programmatic replaces the canonical only on success.

## ADDED Requirements

### Requirement: Duplicate ingestion enqueues SHALL be rejected

The ingestion queue SHALL reject enqueueing a book that is already queued or in flight for the same kind of work; the endpoint that tried to enqueue it SHALL return 409.

#### Scenario: Double-submit of an ingestion job

- **WHEN** an ingestion job (for example `ingest-blocks` or `ingest-entities`) is requested for a book that already has the same job queued or running
- **THEN** the second request gets 409 and no duplicate job is enqueued
