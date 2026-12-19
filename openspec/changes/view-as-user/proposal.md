# Proposal

## Why

When a player reports that something looks wrong, an admin has no way to see the app as that player sees it: their
campaigns, heroes, live fight, dice box and chat, filtered by the same privacy rules. Roadmap 0q asks for a look-only
"view as user" so the admin can check what a user sees without ever acting as them.

## What Changes

- Admin ▸ Users gets a **View as** button per user. Pressing it switches the admin's browser to a session as that user,
  marked as an admin's look-only view, and opens the user's Campaigns page.
- While viewing, the whole app sees the chosen user: pages, the database's row filtering, the live fight, the dice box
  and the chat. A banner on every page says "Viewing as <user> — look only · Exit".
- **Look only:** every change is refused, with a "look only" message. The database also refuses every write for that
  session, so a missed button cannot change anything. Buttons stay visible so pages look like the user's.
- The chat answers as the user (their history, heroes, notes), but nothing is saved and tools that would change
  something fail.
- Admin pages are closed while viewing, even when the user is an admin.
- A view ends on **Exit** (back to Admin ▸ Users as the admin, no password while the admin's Keycloak session lives) or
  after **30 minutes**.
- Anyone can be viewed except yourself, deleted accounts and users without a Keycloak account (the eval service user).
  Disabled accounts can be viewed.
- Every view is recorded (admin, user, start, end, why it ended) and written to the app log. Admin ▸ Users lists
  recent views.
- The viewed user is told: on their next visit a notice says "An admin viewed your account (look only) on <date>" until
  they dismiss it. It does not name the admin.

## Capabilities

### New Capabilities

- `admin-view-as-user`: an admin's look-only view of the app as another user — starting and ending a view, what is
  refused while viewing, the record of views, and the notice to the viewed user.

### Modified Capabilities

(none — the existing sign-in, chat, fight and dice requirements are unchanged for normal sessions; the view-mode
behaviour lives in the new capability)

## Impact

- Sign-in: the local cookie principal (`Features/Auth/KeycloakSignIn`), cookie validation and the circuit revalidation
  learn a viewing principal.
- Database session: `DbSessionContext` / `DbSessionInterceptor` gain a read-only flag; a new table for view records
  with row-level security, plus a migration.
- Refusals in `FightService`, `RollService`, `DndChatService` (no saving, no notes rewrite) and the MCP access page.
- UI: Admin ▸ Users (button, recent views), a banner in the layout, the user's notice.
- New HTTP endpoints to start and exit a view (`DndMcpAICsharpFun.http` and `dnd-mcp-api.insomnia.json` updated).
