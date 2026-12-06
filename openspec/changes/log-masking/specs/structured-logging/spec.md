## ADDED Requirements

### Requirement: Log events are masked for secrets and personal data

The system SHALL mask secrets and personal data in every Serilog log event, before any sink, using
`Serilog.Enrichers.Sensitive` applied globally in the `UseSerilog` configuration. Masked text SHALL be `***MASKED***`.
The masks SHALL be: email addresses, IBANs and credit card numbers (package defaults); personal MCP keys (`dndmcp_`
followed by key characters); the value of `Password=` in connection strings; and any property named `ApiKey`,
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
