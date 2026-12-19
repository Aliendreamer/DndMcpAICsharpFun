## ADDED Requirements

### Requirement: The set-password email leads back to the app
The admin's set-password email SHALL carry the client `dnd-web` and the return address `Keycloak:AppBaseUrl`, which defaults to `http://localhost:5101/` and is `http://dnd.pcc.localhost/` in compose. After setting a password from it, the user SHALL have a way back to the app.

#### Scenario: Back to the app

- **WHEN** a new user sets their password from the admin's email
- **THEN** Keycloak's page offers a link back to the app, or goes there directly, at `Keycloak:AppBaseUrl`
