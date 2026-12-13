## REMOVED Requirements

### Requirement: Extraction writes source field from registered source key
**Reason**: POST /admin/books/{id}/extract-entities is removed.
**Migration**: extract-programmatic sets source from the registered key.

### Requirement: Extraction derives edition from source key via registry
**Reason**: POST /admin/books/{id}/extract-entities is removed.
**Migration**: extract-programmatic derives edition from the registered key.

