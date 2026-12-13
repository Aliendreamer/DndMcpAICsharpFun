## REMOVED Requirements

### Requirement: The ingestion queue worker SHALL dispatch entity-extraction and entity-ingestion work items
**Reason**: The ExtractEntities work item is removed; the rule is restated without it.
**Migration**: See the ADDED requirement "The ingestion queue worker SHALL dispatch entity-ingestion work items".

### Requirement: Ingestion record status SHALL track entity-extraction and entity-ingestion progress
**Reason**: The LLM extraction statuses (`EntitiesExtracting`, `EntitiesExtracted`, `EntitiesFailed`) were only ever set by the deleted LLM orchestrator; programmatic extraction never changes the status.
**Migration**: See the ADDED requirement "Ingestion record status SHALL track entity-ingestion progress".

## ADDED Requirements

### Requirement: Ingestion record status SHALL track entity-ingestion progress

The system SHALL keep `IngestionStatus` values that distinguish entity-ingestion from block-ingestion phases: `EntitiesIngesting` and `EntitiesIngested`. The values `EntitiesExtracting`, `EntitiesExtracted` and `EntitiesFailed` SHALL NOT exist, because programmatic extraction never changes a record's status. A database migration SHALL move any record still stored with a removed status to `JsonIngested` before the values are dropped. Block-ingestion statuses SHALL remain unchanged.

#### Scenario: Entity ingestion advances the status

- **WHEN** an entity-ingestion job for a book completes successfully
- **THEN** the record's status becomes `EntitiesIngested` and its entity count is stored

#### Scenario: Programmatic extraction leaves the status alone

- **WHEN** a programmatic extraction run completes or fails
- **THEN** the record's status is unchanged

#### Scenario: A stuck legacy status is migrated

- **WHEN** the migrations run against a record stored as `EntitiesExtracting`, `EntitiesExtracted` or `EntitiesFailed`
- **THEN** the record is moved to `JsonIngested` and the book loads without a status-parse error

### Requirement: The ingestion queue worker SHALL dispatch entity-ingestion work items

The `IngestionQueueWorker` SHALL dispatch `IngestEntities` work items to `IEntityIngestionOrchestrator.IngestEntitiesAsync`, in addition to the existing `IngestBlocks` dispatch. There SHALL be no `ExtractEntities` work item type; programmatic extraction runs on its own queue lane, not on this worker.

#### Scenario: IngestEntities item is dispatched to the entity ingestor

- **WHEN** an `IngestionWorkItem(IngestEntities, BookId: 5)` is dequeued
- **THEN** the worker invokes `IEntityIngestionOrchestrator.IngestEntitiesAsync(5, ...)` and does not invoke any block-related orchestrator

#### Scenario: Existing IngestBlocks dispatch is unchanged

- **WHEN** an `IngestionWorkItem(IngestBlocks, BookId: 5)` is dequeued
- **THEN** the worker still invokes `IBlockIngestionOrchestrator.IngestBlocksAsync(5, ...)`
