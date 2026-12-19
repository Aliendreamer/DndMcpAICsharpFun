## ADDED Requirements

### Requirement: The app is also served through Traefik
devinfra's Traefik SHALL route `http://dnd.pcc.localhost` to the app container, and the proxy SHALL answer that name on the `devinfra` network. Signing in and out SHALL work from that address. `http://localhost:5101` SHALL keep working, and MCP SHALL stay on it.

#### Scenario: Sign in through Traefik

- **WHEN** a signed-out user opens `http://dnd.pcc.localhost/campaigns` and signs in
- **THEN** they land on `http://dnd.pcc.localhost/campaigns`, signed in, and live pages update

#### Scenario: Old address still works

- **WHEN** a user opens `http://localhost:5101`
- **THEN** sign-in works as before
