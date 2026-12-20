## MODIFIED Requirements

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
