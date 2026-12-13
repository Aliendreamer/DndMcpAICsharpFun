## REMOVED Requirements

### Requirement: Emitted fields are validated against source prose before acceptance
**Reason**: The LLM grounding gate is removed.
**Migration**: None; the programmatic path reads fields from the book text directly.

### Requirement: Grounding is a tiered cascade that escalates only the residual
**Reason**: The grounding cascade and Qwen judge are removed.
**Migration**: None.

### Requirement: OCR noise does not cause false rejection
**Reason**: The Tier 0 fuzzy grounding comparison is removed.
**Migration**: None.

