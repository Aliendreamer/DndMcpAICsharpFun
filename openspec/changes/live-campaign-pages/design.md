# Live campaign pages

## Context

Every page is a Blazor Server page, so the browser already holds a SignalR connection to the app. Nothing tells an open
page that another user saved something. The app runs as a single copy.

Two facts in today's code shape the design:

- **The database identity is ambient.** `DbSessionContext` keeps the current user in an `AsyncLocal`, set by
  `DbSessionCircuitHandler` for inbound circuit activity only. A callback raised from user A's save would run page B's
  reload with A's identity, and row-level security would return what A may read.
- **A hero save appends the whole sheet.** If the DM ends a fight while the player has the sheet open for editing, the
  player's later save silently puts the old HP back. A Bastion save already refuses a stale version.

## Goals / Non-Goals

**Goals:** other people's changes appear within about a second without a reload; nobody receives anything they could not
read by reloading; nobody loses typed text.

**Non-goals:** see the proposal. Merging two people's edits is also out.

**Failure even if it works:** a player briefly seeing a hidden roll or a DM note.

## Approaches

| Approach | For | Against |
| --- | --- | --- |
| **A. Notifier inside the app, delivered over Blazor's SignalR (owner picked, 2026-12-15)** | Least code, one connection, no JavaScript | One copy of the app only; each save must announce |
| B. Own SignalR hub beside Blazor's | Also serves clients that are not Blazor pages | Second connection, sign-in and access checked twice |
| C. Postgres triggers with LISTEN/NOTIFY | No save can be forgotten, several copies work | Triggers on every table, a permanent connection to keep alive |

A keeps both others possible: a hub can subscribe to the notifier, and Postgres could feed it.

## Decisions

1. **Announcements carry ids, never content.** `CampaignChanged(campaignId, part)` with part = Members, Settings,
   Party, Notes, Log, Combat, Bastions or Deleted, plus the hero or Bastion id where there is one; and
   `InvitesChanged(userId)`. The page reloads that part through the same repositories it uses today.
2. **Reloads run as the page's own user.** The notifier starts every callback without the publisher's execution context
   (`ExecutionContext.SuppressFlow`). The page subscription then reads the circuit's current authentication state and
   enters `RunAsUser` for that user before calling the page. With no signed-in user it does nothing. A page never
   subscribes to the notifier directly, only through this one class, and a test guards that.
3. **Announce after the save commits, in the repository or service that saved,** and only when something changed. A
   failing subscriber is logged and never fails the save. MCP and background writes pass through the same code, so
   they announce too. User purge, disable and soft delete announce for the campaigns they touch.
4. **Bursts are merged.** While a page is reloading a part, further announcements for it cause one more reload, not many.
5. **Access is checked again on every Members, Settings and Deleted announcement.** If the user can't see the campaign
   any more, the page goes to `/campaigns` with a message. If only the role changed, tabs and buttons follow the new
   role; a tab that is gone falls back as it does now.
6. **Unsaved work wins.** Lists refresh around an open form; the form's fields are left alone. On the hero page with
   the editor open, and the Bastion page in edit mode, the page shows "This hero changed while you were editing" with
   "Load the new version" (drops the edits) and "Keep editing". Saving afterwards stays allowed for a hero; the notice
   says it replaces the newer values. A Bastion keeps its version check.
7. **Menu count.** A small interactive component in the menu shows the number of pending invites, and nothing at zero.
8. **Dropped connections.** A short drop keeps the page on the server, so it catches up on reconnect. A longer one
   already ends in a reload.

## Risks / Trade-offs

- [A save forgets to announce] → one test per write method, against the real database, that the announcement is sent.
- [A callback runs as the wrong user] → tests with two users: a DM's hidden roll and Dms note never reach the player's
  reload, with the DM as publisher.
- [A public campaign with many watchers] → each announcement is one reload per open page; merged bursts keep it bounded.
- [A page is closed during a reload] → the subscription ends with the page, and late results are dropped.

## Left to the builder

Class and file names inside `Infrastructure/Live`, the wording of short messages, and where the notice sits on the page.

## Corrected from the conversation

The earlier example "Alex changed this note while you were editing it" can't happen between people: only a note's author
may edit it. The real cases are the hero sheet and the Bastion, so the notice is built there.
