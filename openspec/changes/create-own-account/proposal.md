# Create your own account

## Why

Only an admin can make an account today. A new player who opens the sign-in page can't get in (owner, 2026-12-26).

## What Changes

- **"Create account"** on the sign-in page: user name, email, password.
- **The email must be confirmed** before the first sign-in, because campaigns invite people by their exact email.
- **Admins still make, disable and delete accounts** as before. A new account has no admin rights.

## Capabilities

### New Capabilities

- `self-registration`: making an own account from the sign-in page.

### Modified Capabilities

None.

## Impact

- **Devinfra (`scriptsRepo`):** the `Dnd` realm's settings and theme, and the script that applies them to the running
  Keycloak.
- **This app:** what the first sign-in does with a name or email that is already here.
