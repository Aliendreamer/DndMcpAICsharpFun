## REMOVED Requirements

### Requirement: Single source of truth for content and name signatures
**Reason**: ExtractionSignatures served only the removed LLM candidate pipeline.
**Migration**: None.

### Requirement: Entity-like name quality check
**Reason**: IsEntityLikeName served only the removed LLM candidate pipeline.
**Migration**: None.

### Requirement: Deterministic per-candidate type resolution before the union
**Reason**: DeterministicTypeResolver and the union are removed.
**Migration**: None.

### Requirement: Name resolution prefers the candidate's prior type on a cross-type collision
**Reason**: DeterministicTypeResolver is removed.
**Migration**: None.

