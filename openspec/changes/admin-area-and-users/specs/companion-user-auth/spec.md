## ADDED Requirements

### Requirement: Disabled and deleted accounts lose access at once

A website session whose user is Disabled or Deleted SHALL be rejected on its next request: the auth cookie SHALL be
validated against the user's status (checked at most once a minute per session) and refused, and a new sign-in for such
a user SHALL be refused even if Keycloak issued a token.

#### Scenario: Disabled while signed in

- **WHEN** `alice` is signed in and an admin disables her
- **THEN** within a minute her next page load sends her to sign in, and signing in is refused
