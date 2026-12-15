# Live campaign pages

## Context

Every page is a Blazor Server page, so the browser already holds Blazor's own SignalR connection. Nothing tells an open
page that another user saved something. The app runs as a single copy.

Two facts in today's code shape the design:

- **The database identity is ambient.** `DbSessionContext` keeps the current user in an `AsyncLocal`, set by
  `DbSessionCircuitHandler` for inbound circuit activity only. A direct callback from user A's save would run page B's
  reload with A's identity, and row-level security would return what A may read. The hub avoids this: the message goes
  out to B's browser and comes back as B's own activity.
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
| A. Notifier inside the app, delivered over Blazor's SignalR | Least code, one connection, no JavaScript | Blazor pages only; one copy of the app only |
| **B. Own SignalR hub beside Blazor's (owner picked, 2026-12-15)** | Also usable later by clients that are not Blazor pages (the mobile and desktop apps on the roadmap); several copies need only a SignalR backplane | Second connection per page, a JavaScript client, access checked for the hub as well |
| C. Postgres triggers with LISTEN/NOTIFY | No save can be forgotten, several copies work | Triggers on every table, a permanent connection to keep alive |

Claude had recommended A; the owner chose B.

## Decisions

1. **One hub, `/hubs/live`, signed-in users only** (the website's cookie). Cookies are `SameSite=Lax`, and the hub also
   refuses a connection whose `Origin` is not the app's own address. Nothing can be saved through the hub: its only
   methods are `JoinCampaign(id)` and `LeaveCampaign(id)`.
2. **Messages carry ids, never content.** `campaignChanged(campaignId, part, itemId?)` with part = Members, Settings,
   Party, Notes, Log, Combat, Bastions or Deleted, and `invitesChanged()` to one user. Announcing a Log, Notes or
   Combat change does reveal to the campaign's members and watchers that something changed, entries they can't read
   included. This gap is accepted. A Combat message leaves the fight's id out, since only the DMs may read fights.
3. **Groups.** Each connection is in its user's group from the start. `JoinCampaign` asks `CampaignAccess` and refuses
   a campaign the user can't see. Hub calls run in `DbSessionContext.RunAsUser` through a hub filter, because a long
   connection does not pass through `DbSessionMiddleware` for each call.
4. **Losing access also leaves the group.** The server keeps the list of open connections per campaign. On a Members,
   Settings or Deleted change it sends the message first, then checks each connection's user again and takes out those
   who can't see the campaign. A join checks access once more after joining, so a removal at that moment is caught.
   A disabled or deleted user's connections are closed within a minute, as their pages are.
5. **The browser listens and tells the page.** One script in `wwwroot` holds a single hub connection per browser tab,
   shared by the page and the menu, and calls the page through a `DotNetObjectReference` (as the book reader does).
   Those calls are inbound circuit activity, so `DbSessionCircuitHandler` already gives each reload the page's own
   user. No other user's identity is ever in play. The live check proves it with a DM and a player.
6. **The SignalR client is a file in the repo:** `@microsoft/signalr` 11.0.0 (`signalr.min.js`) copied into `wwwroot`,
   so the app still works offline and needs no CDN.
7. **Announce after the save commits, in the repository or service that saved,** and only when something changed. A
   failed announcement is logged and never fails the save. MCP and background writes pass through the same code, so
   they announce too. User purge, disable and soft delete announce for the campaigns they touch.
8. **Reconnecting.** The script reconnects by itself, with growing pauses. After a reconnect it joins again and the page
   reloads everything once, because messages sent in between are lost. While it is down the page works as it does today.
9. **Bursts are merged.** While a page is reloading a part, further messages for it cause one more reload, not many.
10. **Access is checked again by the page** on every Members, Settings and Deleted message. If the user can't see the
    campaign any more, the page goes to `/campaigns` with a message. If only the role changed, tabs and buttons follow
    the new role; a tab that is gone falls back as it does now.
11. **Unsaved work wins.** Lists refresh around an open form; the form's fields are left alone. On the hero page with
    the editor open, and the Bastion page in edit mode, the page shows "This hero changed while you were editing" with
    "Load the new version" (drops the edits) and "Keep editing". Saving afterwards stays allowed for a hero; the notice
    says it replaces the newer values. A Bastion keeps its version check.
12. **Menu count.** A small interactive component in the menu shows the number of pending invites, and nothing at zero.

## Risks / Trade-offs

- [A save forgets to announce] → one test per write method, against the real database, that the announcement is sent.
- [A message reaches someone without access] → hub tests with a stranger, a removed member and a campaign made private.
- [A hidden roll or Dms note leaks] → messages hold no content, and a two-user test reloads as the player after the DM
  saves.
- [The rate limiter blocks the hub] → the hub is not under the page request limit; joins are capped per connection.
- [A public campaign with many watchers] → each message is one reload per open page; merged bursts keep it bounded.

## Later

Sign-in for clients without the website's cookie (Keycloak tokens, as `/mcp` already accepts), and a backplane for
several copies of the app. Neither changes the messages.

## Left to the builder

Class, script and file names, the wording of short messages, and where the notice sits on the page.

## Corrected from the conversation

The earlier example "Alex changed this note while you were editing it" can't happen between people: only a note's author
may edit it. The real cases are the hero sheet and the Bastion, so the notice is built there.
