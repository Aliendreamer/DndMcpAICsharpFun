# sign-in-pages Specification

## Purpose
TBD - created by archiving change keycloak-profile-theme-devinfra. Update Purpose after archive.

## Requirements

### Requirement: The realm asks only for username and email
The `Dnd` realm's user profile SHALL hold only the attributes `username` and `email`. It SHALL NOT define `firstName` or `lastName`, so no user is ever sent to the "Update account information" form for them.

#### Scenario: New user sets their temporary password

- **WHEN** an admin creates a user in Admin ▸ Users and the user signs in with the temporary password and sets a new one
- **THEN** Keycloak returns them to the app signed in, with no profile form in between

#### Scenario: Existing user without names

- **WHEN** a user created before this change (no first or last name) signs in
- **THEN** no profile form appears

### Requirement: Keycloak pages and emails look like the app
The `Dnd` realm SHALL use the login theme `dnd` and the email theme `dnd`, and no other realm SHALL use them. The login theme SHALL restyle Keycloak's standard forms with the app's colours and fonts inside a frame titled "DnD Companion". The email theme SHALL give the set-password and reset emails the app's name and one styled button. The account console SHALL stay unstyled and unlinked.

#### Scenario: Sign-in page

- **WHEN** a signed-out user opens the app
- **THEN** the Keycloak sign-in page shows "DnD Companion" on the app's dark background with the app's fonts

#### Scenario: Other realms keep their look

- **WHEN** someone opens the `Pcc` or `ControlCenter` realm's sign-in page
- **THEN** it looks as it did before

#### Scenario: Set-password email

- **WHEN** an admin creates a user
- **THEN** the email in Mailpit names DnD Companion and has one "Set your password" button whose link works

### Requirement: A signed-in player changes their own password
The app SHALL offer every signed-in user a "Change password" link that opens Keycloak's change-password page (`kc_action=UPDATE_PASSWORD`) and returns them, still signed in, to the page they came from, whether they finish or cancel. The app SHALL never receive the password. While viewing as another user the link SHALL be hidden and the endpoint SHALL refuse with the look-only message. Players SHALL NOT change their own email.

#### Scenario: Change password

- **WHEN** a signed-in player clicks "Change password", enters a new password twice, and submits
- **THEN** they land back on the page they came from, signed in, and their next sign-in needs the new password

#### Scenario: Cancel

- **WHEN** the player clicks Cancel on Keycloak's change-password page
- **THEN** they land back on the page they came from, signed in, with the password unchanged and no error page

#### Scenario: Viewing as another user

- **WHEN** an admin viewing as a player opens `/account/password`
- **THEN** nothing is changed, and the look-only message is shown

#### Scenario: Unsafe return address

- **WHEN** `/account/password?returnUrl=https://evil.example` is opened
- **THEN** the return address falls back to the app's home page

### Requirement: Forgot password works from the sign-in page
The `Dnd` realm SHALL keep "Forgot password?" on the sign-in page. The reset email SHALL use the `dnd` email theme, and the reset page the `dnd` login theme.

#### Scenario: Forgot password

- **WHEN** a user clicks "Forgot password?", enters their email, and follows the link from Mailpit
- **THEN** they set a new password on a themed page and land in the app signed in, with no profile form

### Requirement: The set-password email leads back to the app
The admin's set-password email SHALL carry the client `dnd-web` and the return address `Keycloak:AppBaseUrl`, which defaults to `http://localhost:5101/` and is `http://dnd.pcc.localhost/` in compose. After setting a password from it, the user SHALL have a way back to the app.

#### Scenario: Back to the app

- **WHEN** a new user sets their password from the admin's email
- **THEN** Keycloak's page offers a link back to the app, or goes there directly, at `Keycloak:AppBaseUrl`
