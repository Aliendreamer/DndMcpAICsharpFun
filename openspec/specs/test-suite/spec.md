# test-suite Specification

## Purpose
What the test project exists for and which classes its tests cover.
## Requirements
### Requirement: An xUnit test project exists and builds cleanly
The system SHALL include a `DndMcpAICsharpFun.Tests` project targeting `net11.0`, referenced in the solution file, with xUnit, NSubstitute, and AwesomeAssertions as NuGet dependencies.

#### Scenario: Test project compiles without errors

- **WHEN** `dotnet build` is run on the solution
- **THEN** both `DndMcpAICsharpFun` and `DndMcpAICsharpFun.Tests` build with 0 errors

#### Scenario: Tests can be discovered and run

- **WHEN** `dotnet test` is run
- **THEN** the test runner discovers all test classes and all tests pass

### Requirement: QdrantPayloadMapper is covered
The system SHALL have tests for `QdrantPayloadMapper.ToChunkMetadata` and `GetText`, verifying correct mapping from a `Value` dictionary to `ChunkMetadata`.

#### Scenario: Full payload maps to correct ChunkMetadata

- **WHEN** `ToChunkMetadata` is called with a payload containing source book, version, category, entity name, chapter, page number and chunk index
- **THEN** every field of the returned `ChunkMetadata` matches the payload values

#### Scenario: Missing optional EntityName maps to null

- **WHEN** the payload does not contain the `entity_name` key
- **THEN** `ChunkMetadata.EntityName` is `null`

#### Scenario: Unknown enum string maps to default

- **WHEN** the payload contains an unrecognised string for `version` or `category`
- **THEN** the corresponding property is the default enum value

### Requirement: AdminApiKeyMiddleware is covered
The system SHALL have tests for `AdminApiKeyMiddleware.InvokeAsync` covering the accept and reject paths.

#### Scenario: Valid key passes through to next middleware

- **WHEN** a request carries the correct `X-Admin-Api-Key` header value
- **THEN** the next middleware delegate is invoked and response status is not 401

#### Scenario: Missing key returns 401

- **WHEN** a request has no `X-Admin-Api-Key` header
- **THEN** the response status is 401 and the next delegate is not invoked

#### Scenario: Wrong key returns 401

- **WHEN** a request has an `X-Admin-Api-Key` header with an incorrect value
- **THEN** the response status is 401

### Requirement: RagRetrievalService is covered
The system SHALL have tests for `RagRetrievalService.SearchAsync` verifying that query, filter, topK, and score threshold parameters are forwarded correctly to Qdrant.

#### Scenario: Results are returned mapped from scored points

- **WHEN** `SearchAsync` is called and Qdrant returns scored points
- **THEN** the returned list contains `RetrievalResult` objects with text, metadata, and score matching the scored points

#### Scenario: TopK is capped at MaxTopK

- **WHEN** `SearchAsync` is called with `TopK` exceeding `MaxTopK`
- **THEN** the `limit` passed to Qdrant equals `MaxTopK`

