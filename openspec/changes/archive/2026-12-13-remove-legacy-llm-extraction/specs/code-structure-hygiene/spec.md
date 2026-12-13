## REMOVED Requirements

### Requirement: The extraction orchestrator is decomposed
**Reason**: `EntityExtractionOrchestrator` and its scanner, per-candidate loop and errors-only strategy were deleted with the legacy LLM extraction pipeline, so there is nothing left to decompose.
**Migration**: None. Programmatic extraction lives under `Features/Ingestion/Programmatic/` and is covered by its own specs.
