# book-deletion

## Purpose

Defines requirements for the admin endpoint that fully removes a book record, its PDF from disk, and all associated Qdrant vectors.

## Requirements

### Requirement: A book record can be deleted via the admin API
The system SHALL remove a book's database record, its file from disk, and all associated Qdrant vectors at `DELETE /admin/books/{id}`, returning HTTP 204 on success.

#### Scenario: Ingested book is fully deleted

- **WHEN** `DELETE /admin/books/{id}` is called for an ingested book
- **THEN** the system deletes all Qdrant vectors for that book, removes the file from disk, deletes the database record, and returns HTTP 204

#### Scenario: Book without a file hash is deleted without touching Qdrant

- **WHEN** `DELETE /admin/books/{id}` is called for a book whose record has no file hash
- **THEN** the system removes the file from disk and deletes the database record without issuing any Qdrant delete, and returns HTTP 204

#### Scenario: Delete of unknown id returns 404

- **WHEN** `DELETE /admin/books/{id}` is called with an id that does not exist
- **THEN** the system returns HTTP 404

#### Scenario: Delete of in-progress book returns 409

- **WHEN** `DELETE /admin/books/{id}` is called for a book with status `Processing`, or with queued or running work
- **THEN** the system returns HTTP 409 with a message indicating ingestion is in progress

### Requirement: Qdrant vectors are deleted by the book's file hash
The system SHALL delete a book's Qdrant points with a filter on the file hash stored in their payload, from the blocks and the entities collections.

#### Scenario: All vectors for an ingested book are removed

- **WHEN** `DeleteBlocksByHashAsync(fileHash)` is called on the vector store
- **THEN** every block point whose payload carries that file hash is deleted in one request

### Requirement: Delete ordering protects against partial cleanup
The system SHALL delete Qdrant vectors and the disk file before removing the database record, so that a mid-delete failure leaves the record intact and the operation can be retried.

#### Scenario: Failure before record delete leaves record intact

- **WHEN** Qdrant deletion or disk file removal fails during a delete operation
- **THEN** the database record is NOT deleted and the operation returns an error, allowing the administrator to retry
