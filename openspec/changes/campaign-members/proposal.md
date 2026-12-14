## Why

Every campaign, hero, Bastion and note belongs to one account, so a DM can't have real players at the table in the
app. The owner wants the campaign's creator to invite other users with roles, players to bring their own heroes and
Bastions, public campaigns anyone signed in can watch, and the database to be the source of truth for who sees what.

## What Changes

- Campaign roles Owner, Co-DM, Player, Viewer; invites by exact email with Accept / Decline; leave and remove.
- Public / private campaigns; a "Public campaigns" list; public viewers watch read-only.
- Players move their own heroes and Bastions into a campaign; they stay theirs.
- Notes get Private / DMs / Everyone visibility.
- Archived campaigns: when the owner is hard-deleted, the campaign and everything in it freezes; admins can delete one
  after a year.
- Admins can read every campaign (no writes).
- One `CampaignAccess` gate for pages, chat and MCP, **and Postgres row-level security** under it; the app connects as a
  non-owner role `dnd_app` with the signed-in user set on each connection; background work runs in an explicit system
  mode.
- **BREAKING (ops):** a second Postgres login (`Postgres__AppUser`/`Postgres__AppPassword`) and the `dnd_app` role must
  exist in the PCC Postgres before the app starts.

## Capabilities

### New Capabilities

- `campaign-members`: roles, invites, public/private, note visibility, archived campaigns, access gate and row-level
  security.

### Modified Capabilities

- Existing campaign, hero, Bastion, notes, log, combat, practice-hero, MCP and user-administration specs whose
  requirements say "own campaign" / owner-only are updated where they contradict the matrix in design.md (deltas added
  by the plan, headers copied verbatim).

## Impact

- Persistence: `AppDbContext`, new `CampaignMembers`, migrations with RLS policies, a connection interceptor, current-user
  accessor, system mode, DI for two logins, Testcontainers fixture runs as `dnd_app`.
- Every campaign-scoped repository and page; MCP tools that take `campaignId` or `heroSnapshotId`; `UserPurgeService`;
  docs (README, CLAUDE.md persistence section, `.http` if any route changes).
