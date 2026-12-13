## MODIFIED Requirements

### Requirement: Admin access

The admin review page SHALL require an authorization policy that passes only for signed-in users holding the Keycloak realm role `dnd-admin` (read from the ID token's `roles` claim, which a realm mapper fills with the realm roles, at sign-in). Removing the role SHALL take effect at the user's next sign-in. The page SHALL live at `/admin/review` as the admin area's Review tab; `/review` SHALL redirect there.

#### Scenario: Non-admin blocked

- **WHEN** a signed-in user without the `dnd-admin` role opens `/admin/review`
- **THEN** access is denied

#### Scenario: Admin allowed

- **WHEN** a signed-in user with the `dnd-admin` role opens `/admin/review`
- **THEN** the page loads

#### Scenario: Old address redirects

- **WHEN** an admin opens `/review`
- **THEN** they land on `/admin/review`
