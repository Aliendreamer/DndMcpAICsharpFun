## REMOVED Requirements

### Requirement: CanonicalNameNormalizerService normalizes entity names
**Reason**: CanonicalNameNormalizerService is removed with POST /admin/canonical/normalize.
**Migration**: Use Tools/CanonicalNameCleanup, or fix names in books/canonical JSON by hand.

### Requirement: POST /admin/canonical/normalize endpoint
**Reason**: The route is removed.
**Migration**: Use Tools/CanonicalNameCleanup, or fix names in books/canonical JSON by hand.
