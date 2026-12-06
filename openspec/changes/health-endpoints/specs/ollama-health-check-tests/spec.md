# Spec Delta

## MODIFIED Requirements

### Requirement: OllamaHealthCheck reports Unhealthy when Ollama is unreachable

`OllamaHealthCheck.CheckHealthAsync` SHALL return `HealthCheckResult.Degraded` with description "Ollama is unreachable"
when `ListLocalModelsAsync` throws any exception, because the app still serves everything but chat and embeddings
without Ollama.

#### Scenario: ListLocalModelsAsync throws exception

- **WHEN** `CheckHealthAsync` is called and `ListLocalModelsAsync` throws an `HttpRequestException`
- **THEN** the result status is `HealthStatus.Degraded`
- **AND** the result description is "Ollama is unreachable"
- **AND** the thrown exception is attached to the result
