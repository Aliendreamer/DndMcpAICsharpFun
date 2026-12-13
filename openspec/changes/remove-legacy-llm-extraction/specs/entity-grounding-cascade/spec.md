## REMOVED Requirements

### Requirement: Shared grounding cascade returns a graded verdict
**Reason**: The grounding cascade (tier0/tier1/Qwen judge) is removed.
**Migration**: None; the programmatic path does not use it.

### Requirement: Tier 1 embedding grounding is scoped and escalation-only
**Reason**: The grounding cascade is removed.
**Migration**: None.

### Requirement: Tier 2 judge is opt-in and asks about field support
**Reason**: The Qwen judge is removed.
**Migration**: None.

### Requirement: Verdict drives promotion, flagging, or no-op with a name gate
**Reason**: The grounding cascade is removed.
**Migration**: Resolve flagged entities on the Review page.

### Requirement: Per-book backlog re-grounding endpoint
**Reason**: POST /admin/books/{id}/reground-entities and RegroundService are removed.
**Migration**: Resolve flagged entities on the Review page, or re-run extract-programmatic.

