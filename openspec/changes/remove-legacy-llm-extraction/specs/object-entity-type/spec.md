## REMOVED Requirements

### Requirement: Object type is not 5etools-gated
**Reason**: The rule described how the LLM extractor treated `Object` candidates (not declined for lack of a 5etools monster match). The LLM extractor and its decline audit were deleted; no remaining extraction path produces `Object` entities, so the requirement no longer describes any behavior.
**Migration**: None. The `Object` entity type, its `ObjectFields` schema and its canonical-text renderer are unchanged.
