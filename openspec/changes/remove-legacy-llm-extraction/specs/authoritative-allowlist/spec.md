## REMOVED Requirements

### Requirement: Official-book determination
**Reason**: The allowlist gate existed only in the removed LLM candidate resolver.
**Migration**: None; the programmatic path has no allowlist gate.

### Requirement: Gated entity types
**Reason**: The gated set was used only by the removed LLM resolver.
**Migration**: None; the programmatic path does not use it.

### Requirement: Decline a non-matching official candidate of a gated type
**Reason**: The decline gate guarded LLM extraction calls, which are removed.
**Migration**: None; the programmatic path does not produce it.

### Requirement: Declined records output file
**Reason**: Writing <book-slug>.declined.json is removed with the LLM path.
**Migration**: None; extract-programmatic deletes old .declined.json files.

