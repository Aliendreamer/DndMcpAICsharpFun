# Proposal

## Why

A user the app creates sets their temporary password and then hits Keycloak's "Update account information" form, which demands a first and last name the app never uses. The Keycloak pages look like stock Keycloak, not like the app. Players cannot change their own password while signed in. And the shared infra (Keycloak, Postgres, Qdrant, Ollama …) has moved from PersonalCommandCenter to the `devinfra` stack in `~/projects/scriptsRepo/docker`, but this app still runs on the old one.

## What Changes

- The `Dnd` realm's user profile holds only **username and email**. First and last name are gone, so the name form never appears.
- A Keycloak login and email theme `dnd` makes sign-in, set/change password, forgot password, the error pages and the two emails look like the app. It uses Keycloak's own pages restyled with our CSS, a custom page frame, and our own email text. It is used by the `Dnd` realm only.
- A **"Change password"** link in the app's sidebar opens Keycloak's change-password page (themed) and returns to where the player was. Players can't change their email; an admin still does that.
- The app moves to the `devinfra` stack:
  - The `dnd-app-role-init` step is added to devinfra.
  - All live data is copied once: Postgres (app database and Keycloak), Qdrant and Ollama. The PersonalCommandCenter volumes stay untouched as a backup, and nothing is re-ingested.
  - The app's compose files join the `devinfra` network.
  - The docs and skills name devinfra.
- An idempotent apply script sets the profile, the themes and the existing admin settings on the live realm, because realm import skips a realm that already exists.

## Capabilities

### New Capabilities

- `sign-in-pages`: what the realm asks of a user (profile), how the Keycloak pages and emails look, and how a signed-in player changes their own password.
- `shared-infra-stack`: which infra stack the app runs on, what it needs from it, and how the data moved there.

### Modified Capabilities

(none — `companion-user-auth` requirements still hold; only its infra location in the docs changes)

## Impact

- This repo:
  - a new `GET /account/password` endpoint, with its `.http` and Insomnia entries
  - a sidebar link in `CompanionUI/Layout/MainLayout.razor`
  - `docker-compose.yml` and `docker-compose.prod.yml`: network and comments
  - `CLAUDE.md`, `README.md`, `.mcp.json` (the postgres-mcp container name), the dev-flow skill, the Serena memory `operations/running_the_stack`, and roadmap 17
- `~/projects/scriptsRepo/docker`:
  - `keycloak/Dnd-realm.json`: profile and themes
  - a new `keycloak-themes/dnd/` folder, mounted into the Keycloak container
  - a new `keycloak/apply-dnd-realm.sh`
  - a new `dnd-app-role-init` service in `compose.yaml`, with `postgres/dnd-app-role.sql` and `DND_APP_PASSWORD` in `config.conf`
  - a new one-time data copy script
- **Live operation:** both stacks stop for a few minutes while the volumes are copied. The PersonalCommandCenter stack is not started again afterwards.
