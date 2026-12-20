# ai-telemetry Specification

## Purpose
Make every chat-model and embedding call observable — how long it took, which tools it called, how many tokens it used,
and whether it failed — in the shared tracing and metrics stack, without leaking player text by default.

## Requirements

### Requirement: Chat-model calls are traced
Every chat-model request the app makes (companion chat, eval turns, conversation notes, LLM extraction) SHALL produce a
trace span that records the model name, the duration, input and output token counts when the model reports them, and an
error status when the call fails. Each tool the model calls SHALL appear as a child span named after the tool.

#### Scenario: A chat turn with a tool call
- **WHEN** a player asks a question and the model calls `search_entities` once before answering
- **THEN** the trace for that request contains a chat span with the model name and token counts, and a child span for
  the `search_entities` call

#### Scenario: A failed model call
- **WHEN** Ollama returns an error for a chat request
- **THEN** the chat span is marked as an error and carries the error type

### Requirement: Embedding calls are traced
Every embedding request that reaches the model SHALL produce a trace span recording the operation, the embedding model and the duration; a request answered from the query cache SHALL produce no model span.

#### Scenario: A retrieval query embeds the question
- **WHEN** a search tool embeds the player's query
- **THEN** an embedding span with the embedding model name appears in that request's trace, and repeating the same query adds no embedding span

### Requirement: Traces are exported to the shared collector
The app SHALL export traces and metrics over OTLP to an endpoint taken from configuration, alongside incoming-request and
outgoing-HTTP spans, so a chat request appears as one trace from the HTTP request down to the model and tool calls.
Telemetry SHALL stay off entirely when the existing `OpenTelemetry:Enabled` setting is false, and the Prometheus
`/metrics` endpoint SHALL keep working.

#### Scenario: Collector configured
- **WHEN** the app runs with telemetry enabled and an OTLP endpoint configured
- **THEN** a chat request is visible in Tempo as one trace containing the request, model and tool spans

#### Scenario: Telemetry disabled
- **WHEN** `OpenTelemetry:Enabled` is false
- **THEN** no traces or metrics are exported and chat works unchanged

### Requirement: Player text stays out of telemetry by default
Prompt text, answer text and tool arguments/results SHALL NOT be recorded in spans or telemetry logs unless an explicit
configuration switch enables sensitive data; the switch SHALL default to off in code and in appsettings. The local
development compose MAY turn it on so the local Langfuse shows the text.

#### Scenario: Default configuration
- **WHEN** a player sends "my rogue Tess is level 3" with default settings
- **THEN** no span attribute or exported telemetry log contains that text

#### Scenario: Dev compose
- **WHEN** the app runs from `docker-compose.yml`
- **THEN** `OpenTelemetry__AiSensitiveData` is `true` and model, answer and tool text reach the local collector

### Requirement: Model calls can be logged for debugging
Chat-model and embedding calls SHALL be loggable at Debug level (request/response summaries) through the normal logging
configuration, and SHALL log nothing extra at the default level.

#### Scenario: Default log level
- **WHEN** the app runs with its default log levels
- **THEN** no per-call chat or embedding debug lines are written
