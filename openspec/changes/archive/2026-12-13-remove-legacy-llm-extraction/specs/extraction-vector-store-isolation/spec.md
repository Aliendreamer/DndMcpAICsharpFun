## REMOVED Requirements

### Requirement: Entity extraction SHALL NOT write to either Qdrant collection
**Reason**: POST /admin/books/{id}/extract-entities is removed.
**Migration**: extract-programmatic ingests its Accepted entities itself; ingest-blocks and ingest-entities remain the other writers.

