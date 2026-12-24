## ADDED Requirements

### Requirement: Eval routes act only as the eval user

`POST /admin/eval/turn` and `POST /admin/eval/tool` SHALL run as the seeded eval user. A user id in the request SHALL have no effect.

#### Scenario: Someone else's id is sent

- **WHEN** a caller with the admin key sends the id of another user
- **THEN** the turn runs as the eval user and reads nothing of that user
