# structured-logging Specification

## Purpose
What the app logs, in which form and where the log files are kept.

## Requirements

### Requirement: Serilog backend wiring
The system SHALL use Serilog as the sole logging provider, configured via `UseSerilog((ctx, cfg) => cfg.ReadFrom.Configuration(ctx.Configuration))` on the host builder. All existing `ILogger<T>` injection points SHALL continue to function without modification.

#### Scenario: App starts with Serilog

- **WHEN** the application starts
- **THEN** log output is routed through Serilog sinks (console and file) instead of the default provider

### Requirement: HTTP request logging middleware
The system SHALL log one structured log entry per HTTP request via `app.UseSerilogRequestLogging()`, including request method, path, response status code, and elapsed milliseconds as structured properties.

#### Scenario: Admin endpoint called

- **WHEN** a request is made to any admin endpoint
- **THEN** a single structured log line is emitted at Information level containing method, path, status code, and elapsed ms

### Requirement: Daily rotating file sink
The system SHALL write logs to a daily-rolling file at `logs/service.log` using CLEF (Compact Log Event Format). A new file SHALL start each day and when a file reaches 10 MB, and at most 10 files SHALL be kept, so the log takes about 100 MB at most.

#### Scenario: New day begins

- **WHEN** the date changes
- **THEN** a new log file is created and the oldest file beyond the 10-file limit is removed

#### Scenario: A busy day

- **WHEN** a log file reaches 10 MB
- **THEN** logging goes on in a new file and the oldest file beyond the 10-file limit is removed

### Requirement: Log enrichment
All log events SHALL be enriched with `MachineName` and `ThreadId` as structured properties via `FromLogContext`, `WithMachineName`, and `WithThreadId` enrichers.

#### Scenario: Log event emitted

- **WHEN** any log event is written
- **THEN** the event contains MachineName and ThreadId properties

### Requirement: DndMcpAICsharpFun namespace at Debug in development
In the Development environment, the `DndMcpAICsharpFun` namespace SHALL log at `Debug` level so per-page progress and Ollama timing detail are visible. All other third-party namespaces SHALL log at `Warning` or above.

#### Scenario: Per-page debug log in development

- **WHEN** the application runs in Development and processes a book page
- **THEN** Debug-level log messages from the `DndMcpAICsharpFun` namespace appear in the output

### Requirement: IngestionQueueWorker work item lifecycle logging
`IngestionQueueWorker` SHALL emit a structured log at Information level when a work item starts processing and when it completes, including the work type, book ID, and elapsed milliseconds on completion.

#### Scenario: Extract work item processed

- **WHEN** a work item of type Extract is dequeued and processed
- **THEN** a "started" log is emitted before processing and a "completed" log with elapsed ms is emitted after

### Requirement: IngestionOrchestrator operation lifecycle logging
`IngestionOrchestrator` SHALL emit structured logs for each pipeline operation (Ingest, Extract, IngestJson, Delete):

- Information on start with book ID and relevant metadata (file path, file count)
- Information on completion with result metrics (chunk count, page count, entity count) and elapsed ms
- Error on failure with the exception

#### Scenario: Extract operation fails

- **WHEN** `ExtractBookAsync` throws an unhandled exception
- **THEN** an Error log is emitted with the book ID and exception details

### Requirement: Per-page extraction progress logging
During LLM extraction, `IngestionOrchestrator` SHALL emit a Debug log before classifying each page and after completing extraction for each page, including page number and total page count.

#### Scenario: Page classification starts

- **WHEN** the orchestrator begins classifying page 47 of 200
- **THEN** a Debug log is emitted: "Classifying page 47/200 for book {BookId}"

#### Scenario: Page extraction completes

- **WHEN** extraction for page 47 completes
- **THEN** a Debug log is emitted: "Extracted page 47/200 for book {BookId}"

### Requirement: Ollama client operation logging
`OllamaLlmClassifier` and `OllamaLlmEntityExtractor` SHALL emit Debug logs on start and completion of each LLM call, including model name, page number, and on completion: category (classifier) or entity count (extractor), and elapsed ms.

#### Scenario: Classifier call completes

- **WHEN** `OllamaLlmClassifier` receives a response for page 5
- **THEN** a Debug log is emitted with model name, page number, classified category, and elapsed ms

### Requirement: Embedding and vector store operation logging
`OllamaEmbeddingService`, `EmbeddingIngestor`, and `QdrantVectorStoreService` SHALL emit Debug logs on start and completion of batch operations, including chunk/vector counts and elapsed ms on completion.

#### Scenario: Embedding batch completes

- **WHEN** `OllamaEmbeddingService` finishes embedding a batch of chunks
- **THEN** a Debug log is emitted with model name, chunk count, and elapsed ms

### Requirement: Log events are masked for secrets and personal data

The system SHALL mask secrets and personal data in every Serilog log event, before any sink, using
`Serilog.Enrichers.Sensitive` applied globally in the `UseSerilog` configuration. Masked text SHALL be `***MASKED***`.
The masks SHALL be: email addresses and credit card numbers (package defaults; the package's IBAN default SHALL be
removed, because it masks fragments of hex hashes and the app holds no bank data); personal MCP keys (`dndmcp_`
followed by key characters); the value of `Password=` (also `Pwd=`, `PSW=`) in connection strings; and any property named `ApiKey`,
`AdminApiKey`, `McpApiKey`, `Password` or `Token`. IP addresses SHALL NOT be masked. Exception text is not masked
(known gap).

#### Scenario: A personal key in a message is masked

- **WHEN** a log message contains `dndmcp_` followed by a key
- **THEN** the written event shows `***MASKED***` in place of the key

#### Scenario: An email is masked

- **WHEN** a log property value contains an email address
- **THEN** the written event shows `***MASKED***` in place of the address

#### Scenario: A connection string password is masked

- **WHEN** a logged value contains `Password=secret;`
- **THEN** the written event shows `Password=***MASKED***` and the rest of the connection string unchanged

#### Scenario: A sensitive property name is masked

- **WHEN** an event carries a property named `ApiKey` (or `AdminApiKey`, `McpApiKey`, `Password`, `Token`)
- **THEN** the property value is written as `***MASKED***` whatever its content

#### Scenario: Ordinary events are unchanged

- **WHEN** an event has no sensitive data, such as a request log line with a client IP, path and status
- **THEN** the written event is identical to what it was without masking

#### Scenario: A hex hash is not masked

- **WHEN** an event carries a cache key holding a hex hash with an IBAN-shaped run of letters and digits
- **THEN** the key is logged unchanged
