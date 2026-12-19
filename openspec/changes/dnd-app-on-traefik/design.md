# Design

## Decisions

- **Route.** Traefik router `dnd` on `Host(`dnd.pcc.localhost`)` (entrypoint `web`) points to the service `http://dndmcpaicsharpfun-app-1:5101`, the app container on the `devinfra` network. Traefik passes the Host header through, so the app builds `http://dnd.pcc.localhost/signin-oidc` itself. No forwarded-host handling is needed, and the scheme stays http.
- **Proxy alias.** The proxy also answers `dnd.pcc.localhost` on `devinfra`, like the other names.
- **`dnd-web` client** gains the following, as exact strings, not wildcards:
  - `redirectUris`: `http://dnd.pcc.localhost/signin-oidc`, `http://dnd.pcc.localhost/`, `http://localhost:5101/`
  - `webOrigins`: `http://dnd.pcc.localhost`
  - `post.logout.redirect.uris`: `http://dnd.pcc.localhost/signout-callback-oidc` and `http://dnd.pcc.localhost/`

  The changes go in the realm JSON, and the apply script sets them on the live realm idempotently, replacing the lists with the full set.
- **`Keycloak:AppBaseUrl`.** Default `http://localhost:5101/`; compose sets `Keycloak__AppBaseUrl=http://dnd.pcc.localhost/`. `SendUpdatePasswordEmailAsync` calls `PUT …/execute-actions-email?client_id=<ClientId>&redirect_uri=<AppBaseUrl>` with both values URL-encoded.
- **Cookies.** `.Dnd.Auth.Kc` is `Secure`, and browsers treat `*.localhost` as a secure context over http, so this needs a live check.
- **Rate limiting** partitions by client IP, so behind Traefik all users share the proxy's IP. That's accepted for dev; it's not a production path.
- **MCP** stays on `localhost:5101` (its audience and OAuth), unchanged.

## Approaches

1. **Chosen: Traefik route plus return URL.**
2. **Rejected: a fixed link in the theme's info page.** It hardcodes the address and shows on every info page.
