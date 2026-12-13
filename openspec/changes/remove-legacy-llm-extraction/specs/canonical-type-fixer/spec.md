## REMOVED Requirements

### Requirement: Fix-types admin endpoint
**Reason**: POST /admin/canonical/fix-types and the type fixer service are removed.
**Migration**: Re-run POST /admin/books/{id}/extract-programmatic, or hand-correct books/canonical JSON.

### Requirement: Internal cross-reference rewriting
**Reason**: The type fixer service is removed.
**Migration**: None.

