## REMOVED Requirements

### Requirement: Still-declined candidates SHALL be automatically recovered as grounded Rule/Lore entities
**Reason**: Decline recovery ran only inside LLM extract-entities, which is removed.
**Migration**: None; the programmatic path does not produce declines of this kind.

### Requirement: A section or category heading SHALL be rejected before the recovery LLM call
**Reason**: The recovery LLM call and its heading guard are removed.
**Migration**: None.

### Requirement: Guarded rejections SHALL be logged
**Reason**: The recovery heading guard is removed.
**Migration**: None.

