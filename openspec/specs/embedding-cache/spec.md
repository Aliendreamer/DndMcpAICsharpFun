# embedding-cache Specification

## Purpose
Avoid re-embedding the same query text: repeated searches and the query router reuse an embedding already computed for
the same text and embedding model, so they skip a round trip to the GPU.

## Requirements

### Requirement: Query-time embeddings are cached
Embeddings computed for search queries and query routing SHALL be cached, keyed by the embedding model and the exact
input text, and a later request for the same model and text SHALL return the cached vector without calling the model.

#### Scenario: The same question twice
- **WHEN** two searches embed the identical query text with the same embedding model
- **THEN** the embedding model is called once and both searches get the same vector

#### Scenario: Different model
- **WHEN** the configured embedding model changes
- **THEN** cached vectors for the old model are never returned for the new one

### Requirement: Ingestion embeddings bypass the cache
Bulk embedding during book ingestion and re-grounding SHALL NOT read or fill the query cache.

#### Scenario: Re-ingesting a book
- **WHEN** a book is re-ingested
- **THEN** every block and entity is embedded by the model and the cache size does not grow from it

### Requirement: The cache is bounded and failure-safe
The cache SHALL have a configured maximum size and entry lifetime, and a cache failure SHALL fall back to calling the
embedding model rather than failing the search.

#### Scenario: Cache full
- **WHEN** the cache reaches its size limit
- **THEN** older entries are evicted and searches keep working

#### Scenario: Cache error
- **WHEN** reading the cache throws
- **THEN** the query is embedded by the model and the search returns normally
