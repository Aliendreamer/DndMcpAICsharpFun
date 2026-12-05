# Spec Delta

## ADDED Requirements

### Requirement: Re-extraction needs force

`POST /admin/books/{id}/extract-programmatic` SHALL return 409 Conflict without queuing a run when the book's
canonical file `<CanonicalDirectory>/<slug>.json` already exists, unless the request passes `force=true`. With
`force=true`, or when no canonical file exists, the endpoint SHALL queue the run as before. The check SHALL happen when
the request is handled, before the run is queued.

#### Scenario: Existing canonical file refused

- **WHEN** `mm14.json` exists and the endpoint is called for mm14 without `force`
- **THEN** the response is 409 Conflict naming `force=true`, and no run is queued

#### Scenario: Forced re-extraction allowed

- **WHEN** `mm14.json` exists and the endpoint is called for mm14 with `force=true`
- **THEN** the response is 202 Accepted and the run is queued

#### Scenario: First extraction allowed

- **WHEN** the book has no canonical file and the endpoint is called without `force`
- **THEN** the response is 202 Accepted and the run is queued
