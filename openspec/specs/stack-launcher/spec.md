# stack-launcher Specification

## Purpose
The script that starts the containers for a chosen environment.
## Requirements
### Requirement: start.sh launches the Docker stack with environment selection
The system SHALL provide an executable `start.sh` at the project root that accepts exactly one argument (`Development` or `Production`) and starts that environment's compose file in the background, building the images first: `docker-compose.yml` for Development, `docker-compose.prod.yml` for Production. The compose file, not the shell, SHALL set `ASPNETCORE_ENVIRONMENT`.

#### Scenario: Script launches stack in Development mode

- **WHEN** `./start.sh Development` is executed
- **THEN** `docker compose up --build -d` runs and the app starts with `ASPNETCORE_ENVIRONMENT=Development`

#### Scenario: Script launches stack in Production mode

- **WHEN** `./start.sh Production` is executed
- **THEN** `docker compose -f docker-compose.prod.yml up --build -d` runs and the app starts with `ASPNETCORE_ENVIRONMENT=Production`

#### Scenario: Script fails with no argument

- **WHEN** `./start.sh` is called with no arguments
- **THEN** the script exits non-zero and prints usage instructions

#### Scenario: Script fails with invalid argument

- **WHEN** `./start.sh staging` or any value other than `Development` or `Production` is passed
- **THEN** the script exits non-zero and prints an error message listing valid values

