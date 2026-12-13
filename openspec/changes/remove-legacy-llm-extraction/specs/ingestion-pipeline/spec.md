## REMOVED Requirements

### Requirement: The ingestion queue worker SHALL dispatch entity-extraction and entity-ingestion work items
**Reason**: The ExtractEntities work item is removed; the rule is restated without it.
**Migration**: See the ADDED requirement "The ingestion queue worker SHALL dispatch entity-ingestion work items".

## MODIFIED Requirements

### Requirement: Ingestion record status SHALL track entity-extraction and entity-ingestion progress

The system SHALL keep `IngestionStatus` values that distinguish entity-extraction and entity-ingestion phases from block-ingestion phases: `EntitiesExtracted`, `EntitiesIngesting`, `EntitiesIngested` and `EntitiesFailed`. The `EntitiesExtracting` value SHALL NOT exist. A database migration SHALL move any record still stored with status `EntitiesExtracting` to a non-transient status before the value is dropped. Block-ingestion statuses SHALL remain unchanged.

#### Scenario: Successful extraction transitions to EntitiesExtracted

- **WHEN** a programmatic entity extraction job completes successfully
- **THEN** the record's status becomes `EntitiesExtracted`

#### Scenario: Failed extraction transitions to EntitiesFailed

- **WHEN** an entity extraction job fails
- **THEN** the record's status becomes `EntitiesFailed` and an error message is persisted on the record

#### Scenario: A stuck legacy status is migrated

- **WHEN** the migration runs against a record stored as `EntitiesExtracting`
- **THEN** the record is moved to a non-transient status and the book loads without a status-parse error

## ADDED Requirements

### Requirement: The ingestion queue worker SHALL dispatch entity-ingestion work items

The `IngestionQueueWorker` SHALL dispatch `IngestEntities` work items to `IEntityIngestionOrchestrator.IngestEntitiesAsync`, in addition to the existing `IngestBlocks` dispatch. There SHALL be no `ExtractEntities` work item type; programmatic extraction runs on its own queue lane, not on this worker.

#### Scenario: IngestEntities item is dispatched to the entity ingestor

- **WHEN** an `IngestionWorkItem(IngestEntities, BookId: 5)` is dequeued
- **THEN** the worker invokes `IEntityIngestionOrchestrator.IngestEntitiesAsync(5, ...)` and does not invoke any block-related orchestrator

#### Scenario: Existing IngestBlocks dispatch is unchanged

- **WHEN** an `IngestionWorkItem(IngestBlocks, BookId: 5)` is dequeued
- **THEN** the worker still invokes `IBlockIngestionOrchestrator.IngestBlocksAsync(5, ...)`
