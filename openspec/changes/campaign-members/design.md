# Campaign members — design (part 1 of 2)

## Intent

Today every campaign, hero, Bastion, note and log entry belongs to one account, and every page and repository call
checks "is this yours?". The owner wants real players at a DM's table: the campaign's creator invites other users of the
app (accounts made under Admin ▸ Users) and gives each a role, players bring their own heroes and Bastions, and public
campaigns can be watched by anyone signed in. This is part 1. Part 2, the **shared live Game table**, is its own change
built on top of this one (its rules are recorded at the end so nothing is lost).

## Goals

- Roles per campaign: **Owner (DM)**, **Co-DM**, **Player**, **Viewer**. One role per person per campaign; only the
  owner changes roles.
- Invites: the owner enters a user's exact email and a role; the invite appears on that user's Campaigns page with
  Accept / Decline; nothing of the campaign is visible to them until they accept.
- **Public / private** per campaign (default private). Any signed-in user can find public campaigns in a "Public
  campaigns" list and watch them read-only as a Viewer without an invite. Private campaigns are visible to members only.
- Players bring their **own** heroes (by moving a practice hero into the campaign) and Bastions (2024 campaigns with
  Bastions on). They stay owned by the player.
- Notes get a visibility: **Private**, **DMs** or **Everyone** (see decisions after the builder check).
- Access is enforced twice: an app gate (`CampaignAccess`) for pages, chat and MCP, and **Postgres row-level security
  as the source of truth**.

## Non-goals

- The live, shared Game table (part 2).
- Ownership transfer, invite links / email invites, chat between members.
- Changing heroes and Bastions that are not in any campaign (practice heroes stay owner-only).

## Anti-goals

- Any user seeing a private campaign, a DM-only note, another player's private data, or any data of a campaign they are
  not in (except public campaigns, read-only) — through any page, chat, MCP tool or API. This is the failure that makes
  the feature worse than not having it.
- Rules that differ between the app gate and the database.

## Decisions (owner, 2026-12-14)

| Topic | Decision |
| --- | --- |
| Who manages | The campaign's creator is its Owner; only the Owner invites, changes roles, removes members, edits settings/books/visibility, deletes the campaign. The Owner cannot leave (deletes instead). |
| Roles | Owner, Co-DM, Player, Viewer. |
| Co-DM | Sees everything; changes party, notes, Bastion turns, Game table; not settings, invites, roles or delete. |
| Player | Sees party (all heroes), shared notes, Game table log; changes only their own hero, own Bastion, own notes. |
| Viewer | Read-only: party, heroes, shared notes; never DM-only notes, Settings or Members. |
| Public | Any signed-in user can open a public campaign read-only as a Viewer, from a "Public campaigns" list, without an invite. |
| Private | Visible only to members. |
| Invite | By exact email + role; Accept / Decline on the invitee's Campaigns page; invisible until accepted. |
| Leave / remove | A member can leave; the Owner can remove anyone but themselves. Their heroes and Bastions go back to them as practice heroes / unassigned Bastions. |
| Notes | Each note: DM only (default) or Everyone in the campaign. Owner and Co-DM see all; others only shared. |
| Bastions | A player brings their own Bastion like a hero; Owner/Co-DM see all in full, players see others' read-only and run turns only for their own; viewers read-only. |
| Chat / MCP | Player and Co-DM may use the campaign (`campaignId`) in chat and MCP for edition and books; tools that change campaign data follow the role; Viewers cannot use a campaign in chat. |
| Disabled user | Keeps memberships, can't sign in. |
| Soft-deleted user | Hidden from member lists; restore brings them back. |
| Hard-deleted member | Memberships removed; their heroes and Bastions leave the campaigns with the account. |
| Hard-deleted Owner | The campaign **stays and becomes read-only (archived)**: party, shared notes, log, Bastions and the **members' heroes and Bastions are frozen** — no one can change or take them out. Banner: "Archived — its DM's account was removed." Remaining members keep their view; a public campaign stays watchable. DM-only notes go with the owner. No automatic hand-over. |
| Enforcement | App gate **and** Postgres row-level security; the database is the source of truth. |

## Approaches

- **A. One membership table + one access gate (chosen, with B).** `CampaignMembers` (campaign, user, role, status) and
  a `CampaignAccess` service that answers "what may this user do in this campaign?" for pages, repositories, chat and
  MCP. One place to get right and test.
- **B. Postgres row-level security (chosen, with A).** Policies on the campaign-scoped tables decide which rows the
  connected user can read and write. The owner wants the database as the source of truth, so a bug in the app cannot
  leak rows.
- **C. Per-page checks (rejected).** Chat, MCP and the API bypass pages; leaks.

## How it works

### Data

- `CampaignMembers(CampaignId, UserId, Role, Status, InvitedAt, RespondedAt)`; Status: Invited, Accepted (Declined and
  removed rows are deleted). Unique (CampaignId, UserId). The Owner is also a row (Role Owner, Accepted) so policies have
  one shape; `Campaign.UserId` stays the owner and the two are kept in step.
- `Campaign.IsPublic` (bool, default false), `Campaign.ArchivedAt` (nullable; set when the owner is hard-deleted).
- `Note.Visibility` (DmOnly default, Everyone). Existing notes become DmOnly.
- Enums (Role, Status, Visibility) are stored as strings and parsed once at the data boundary (no magic strings).

### App gate

- `CampaignAccess.ForAsync(campaignId, userId) → CampaignRole?` plus helpers `CanSee`, `CanEdit(kind)`, `IsFrozen`.
  A public campaign gives a non-member `Viewer`. An archived campaign makes every write false.
- Every campaign-scoped repository method stops filtering on `UserId == me` alone and asks the gate (or a query that
  joins `CampaignMembers`) — and the database policy enforces the same rule underneath.
- MCP tools that accept `campaignId` resolve it through the gate: Player/Co-DM/Owner may use it; Viewer may not.

### Database (row-level security)

- The app connects as a **non-owner role** (`dnd_app`); migrations and the schema stay owned by the existing role
  (table owners bypass RLS). The `dnd_app` role is created once in the PCC Postgres (documented, scripted).
- Every connection the app opens sets `app.user_id` (and `app.mode`) via an EF Core connection interceptor, from an
  ambient current-user accessor that works for HTTP requests (API, MCP) and Blazor circuits. Pooled connections are
  reset on open, never trusted from a previous user.
- Background work (user purge, eval runner, seeding, ingestion, review reindex) runs in an explicit **system mode**
  (`app.mode = 'system'`) that the policies allow; entering it is a named, logged call, never a default.
- Policies on: Campaigns, CampaignMembers, Heroes (campaign heroes via membership; practice heroes owner-only),
  HeroSnapshots, Bastions (+ BastionHeroes, BastionTurns), Notes, CampaignLogEntries, Combats, Combatants. Tables not
  campaign- or user-scoped (books, entities, BM25, builds, eval, reading positions) are untouched; user-private tables
  (ChatTurns, ChatNotes, McpApiKeys, BookReadingPositions) get owner-only policies.
- The rules live in C# (gate) and SQL (policies); a test suite runs every role × table × action against a real Postgres
  (Testcontainers) through both and fails when they disagree.

### Pages

- Campaigns page: "My campaigns", "Invites" (Accept / Decline), "Public campaigns".
- Campaign page: a **Members** tab (Owner only edits; Co-DM sees), visibility switch in Settings (Owner), archived
  banner; each tab hides or disables what the role can't do.
- Notes: visibility selector per note.
- Hero move-into-campaign lists campaigns where the user is a Player/Co-DM/Owner of the same edition.
- Every page keeps `<SignedOutGuard />`; disabled/removed members lose access within a minute (same mechanism as
  disabled users today).

### Account lifecycle

- `UserPurgeWorker` (hard delete): for each campaign the user owns → set `ArchivedAt`, delete the owner's DM-only notes,
  keep everything else; for memberships elsewhere → delete the membership and the user's heroes/Bastions in those
  campaigns (they go with the account).
- Soft delete: memberships kept, hidden from lists; restore shows them again.

## Constraints

- .NET 11, EF Core + Npgsql, `IDbContextFactory<AppDbContext>` short-lived contexts (Blazor-safe); warnings as errors;
  Serena for code edits; FusionCache for any cache; pages fit one screen.
- Postgres 18 in the PersonalCommandCenter stack; persistence tests use Testcontainers `postgres:18-alpine` + Respawn
  (Respawn and migrations must run as the owner role, tests of policies as `dnd_app`).
- Any HTTP endpoint change updates `DndMcpAICsharpFun.http` and `dnd-mcp-api.insomnia.json`.

## Part 2 (recorded, separate change): shared live Game table

Owner and Co-DM run the fight (turns, monsters, encounters, any HP). Players see the order and whose turn it is, roll
their own dice into the log, and change only their own hero's HP and conditions. Monster HP shows only to the DM;
others see unhurt / wounded / bloodied / near death. Viewers of public campaigns watch read-only. Encounter prep stays
DM-only until added. Changes appear on every open screen within a second via an in-memory campaign event hub over the
existing Blazor connection (single host, no extra infrastructure).

## Decisions after the builder check (owner, 2026-12-14)

1. **Public campaigns expose heroes.** A hero in a public campaign is visible to every signed-in user (full sheet).
   Players are warned before they accept an invite to a public campaign, and members see a notice when a campaign is
   made public. Public viewers see party, heroes, Bastions and shared notes — not the member list.
2. **Note visibility has three values:** Private (author only), DMs (author + Owner + Co-DM), Everyone (all members and,
   if public, viewers). Anyone may set any value on their own notes. Default: DMs for Owner/Co-DM, Private for Players.
   The Owner does not see a Co-DM's Private notes.
3. **Admins (`dnd-admin`) can see every campaign, read-only** (support). In the database this is a read-only policy
   branch for an admin connection flag set from the role claim; admins get no write access to campaign data.
4. **Archived campaigns:** members may leave (their frozen hero stays inside). Only an admin may delete an archived
   campaign, and only after it has been archived for more than a year.
5. **Invites by exact email.** The owner types an email address; an exact match on an active account (not disabled,
   deleted or a service account) gives the invite; there is no browsable or searchable user list. Member lists show the
   current username.

## Controller's calls after the builder check

- **Permission matrix** (writes always false in an archived campaign; Viewer = public non-member or Viewer role):

| Table | Owner | Co-DM | Player | Viewer | Admin |
| --- | --- | --- | --- | --- | --- |
| Campaign (settings, books, visibility, delete) | read/write | read | read | read (public) | read |
| CampaignMembers | read/write | read | read own row | — | read |
| Heroes in campaign | read; write own | read; write own and the Owner's heroes (never another Player's) | read; write own | read | read |
| Bastions (+heroes, turns) | read; write own | read; turns for all | read; write own | read | read |
| Notes | by visibility; write own | by visibility; write own | by visibility; write own | Everyone only | read all |
| Log entries | read/write | read/write | read; add own dice rolls | read | read |
| Combats/Combatants, encounters | read/write | read/write | — (part 2) | — (part 2) | read |
| Practice heroes, own Bastions, chat, MCP keys, reading positions | owner only | owner only | owner only | — | — |

- **MCP / chat:** `prep_session` is Owner/Co-DM only. Encounter tools may use the party's levels for any member but a
  Viewer. A `heroSnapshotId` must be the caller's own hero, or any hero in the caller's campaign for Owner/Co-DM. The
  shared `Mcp:ApiKey` has no campaign access. The `eval` user is an ordinary user.
- **Leaving / removal / role change to Viewer:** the member's heroes return to them as practice heroes, they leave any
  running combat, and links from other members' Bastions to those heroes are removed. Shared notes and log lines of a
  deleted member stay and show "former member".
- **Owner edits:** the edition can't change while other members' heroes are in the campaign; Bastions can't be switched
  off while members' Bastions are in it.
- **Database roles:** a second login for the runtime role (`Postgres__AppUser`, `Postgres__AppPassword`); migrations
  and Respawn use the owner login. `dnd_app` is created by a script in the PCC stack and by the test fixture. All
  persistence tests run as `dnd_app`.
- **Session context:** set per connection open by the interceptor (also on retries); a row hidden by a policy reads as
  "not found" in repositories. RLS guards query bugs; code that sets the wrong user is out of its scope (accepted).
- **No role cache:** the gate reads the role on each use, so removal takes effect at once (an open page shows stale data
  until its next load).
- **Invites:** re-inviting a pending invitee updates the role; a declined invitee can be invited again; inviting a member
  is a role change; deleting a campaign deletes its invites.
- **Part 2 note:** a player changing only their own hero's HP/conditions on the live table goes through one narrow
  database function, because row policies can't limit columns.
- **Purge:** `UserPurgeService` keeps covering every UserId entity (its coverage test gets `CampaignMembers`); a daily
  check also removes an archived campaign once its last member is gone.

## Left to the builder

- Exact page layouts within the one-screen rule; the current-user accessor mechanism for circuits vs requests; the
  policy SQL; migration ordering; how existing repository methods are reshaped behind the gate.
