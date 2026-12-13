## REMOVED Requirements

### Requirement: A stat-block field-label name SHALL be rejected as a non-entity
**Reason**: IsEntityLikeName gated LLM candidates only and is removed.
**Migration**: None.

### Requirement: A sidebar or section heading SHALL be rejected as a non-entity
**Reason**: IsEntityLikeName is removed.
**Migration**: None.

### Requirement: Real entity names SHALL still be admitted (no recall regression)
**Reason**: IsEntityLikeName is removed.
**Migration**: None.

### Requirement: The name-gate regression fixture SHALL run without external services
**Reason**: The fixture tests IsEntityLikeName, which is removed.
**Migration**: None.

### Requirement: A magic-item stat line used as a name SHALL be rejected as a non-entity
**Reason**: IsEntityLikeName is removed.
**Migration**: None.

### Requirement: The magic-item name fixture SHALL run without external services
**Reason**: The fixture tests IsEntityLikeName, which is removed.
**Migration**: None.

