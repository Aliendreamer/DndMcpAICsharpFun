# outbound-call-resilience Specification

## Purpose
How the app behaves when a service it calls fails or is slow. The services are Ollama, MinerU, the reranker, SearXNG,
the book extractor, the app's own MCP endpoint and Qdrant. Every outgoing HTTP call follows the same rules.

## Requirements

### Requirement: Transient failures are retried the same way everywhere

Every outgoing HTTP call SHALL be retried at most 2 more times when it fails transiently. Transient means a connection
error or an HTTP 5xx, 408 or 429 response. The waits SHALL be about 200 ms and then about 400 ms, with random jitter. Other
4xx responses SHALL NOT be retried. The same rule SHALL apply to every outgoing HTTP client.

#### Scenario: Ollama returns 500 once

- **WHEN** a chat model call to Ollama returns HTTP 500 and the next try succeeds
- **THEN** the chat answer is produced from the successful try
- **AND** no tool call of that turn runs twice

#### Scenario: Three failures in a row

- **WHEN** a call fails transiently on the first try and on both retries
- **THEN** the caller gets the failure after 3 tries in total

#### Scenario: Client error is not retried

- **WHEN** a call returns HTTP 400 or 404
- **THEN** it is not retried

### Requirement: A failing service is cut off for a while

Each outgoing HTTP client SHALL stop calling a service when at least half of at least 5 calls to it failed within
30 s. While stopped, calls SHALL fail at once for 30 s. After that, one call SHALL be let through to test the service.
The same settings SHALL apply to every client.

#### Scenario: MCP loopback is down

- **WHEN** the chat cannot reach its MCP endpoint repeatedly
- **THEN** the chat answers without tools instead of failing
- **AND** while the breaker is open it does not wait on new connection attempts

### Requirement: Long model calls are never cut by the resilience layer

The resilience layer SHALL NOT impose an overall time limit on a call. Each try SHALL keep the per-request timeout the
client had before this change: unlimited for embeddings, `Ollama:ChatTimeoutSeconds` for chat, and the configured
values for the MCP loopback, MinerU, the reranker, SearXNG and the book extractor. A try that hits its timeout SHALL NOT
be retried; the timeout reaches the caller.

#### Scenario: A five-minute chat answer

- **WHEN** a model call legitimately takes 5 minutes, within the chat timeout
- **THEN** it completes and is not retried

### Requirement: Retries and breaker openings are visible

Every retry and every breaker opening SHALL be logged at Warning level. The log SHALL name the client, the attempt and
the reason, such as the status code or exception type. Every retry and every breaker opening SHALL also be counted in
the app's metrics.

#### Scenario: Counting rescued 500s after an eval

- **WHEN** an eval run hits Ollama 500s
- **THEN** the metrics show how many retries happened
- **AND** the logs show which retries were followed by a success

### Requirement: Settings live in one configuration section

The retry and breaker numbers SHALL be configurable in one `Resilience` configuration section. The defaults given in
these requirements SHALL apply when the section is absent.

#### Scenario: No configuration

- **WHEN** the `Resilience` section is missing
- **THEN** the app behaves exactly as these requirements describe
