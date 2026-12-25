# coverage-exclusions Specification

## Purpose
Which classes are left out of the test coverage figure.
## Requirements
### Requirement: Qdrant infrastructure classes are excluded from coverage
Qdrant classes SHALL have `[ExcludeFromCodeCoverage]` applied so they do not lower the reported coverage percentage.

#### Scenario: Qdrant classes carry the exclusion attribute

- **WHEN** coverage is collected
- **THEN** `QdrantVectorStoreService`, `QdrantSearchClientAdapter`, `QdrantCollectionInitializer`, and `QdrantHealthCheck` are not counted

### Requirement: DI-wiring and option classes are excluded from coverage
Extension and option classes that contain only DI registration or configuration record mappings SHALL have `[ExcludeFromCodeCoverage]` applied.

#### Scenario: DI-wiring classes carry the exclusion attribute

- **WHEN** coverage is collected
- **THEN** `ServiceCollectionExtensions`, `WebApplicationExtensions`, `OpenTelemetryOptions`, and `RegisterBookRequest` are not counted

