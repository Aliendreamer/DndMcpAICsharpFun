## MODIFIED Requirements

### Requirement: Admin section is admin-only

The app SHALL serve the admin section at `/admin/users`, `/admin/library`, `/admin/review`, `/admin/maintenance` and
`/admin/eval`, each behind the admin policy (realm role `dnd-admin`). `/admin` SHALL open the Users tab. A signed-in
user without the role SHALL be denied; an anonymous user SHALL be sent to sign in.

#### Scenario: Admin opens the section

- **WHEN** a signed-in admin opens `/admin`
- **THEN** the Users tab is shown with tab links to Books, Review, Maintenance and Eval, the active tab highlighted

#### Scenario: Non-admin is denied

- **WHEN** a signed-in user without `dnd-admin` opens any `/admin/...` page
- **THEN** access is denied and no admin data is rendered
