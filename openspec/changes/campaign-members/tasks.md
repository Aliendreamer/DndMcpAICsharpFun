## 1. Database foundation

- [ ] 1.1 Two logins (owner for migrations/Respawn, `dnd_app` at runtime), current-user accessor, connection interceptor
  (`app.user_id`, `app.is_admin`, `app.mode`), explicit system mode for background work; PCC script + test fixture
- [ ] 1.2 `CampaignMembers`, `Campaign.IsPublic`/`ArchivedAt`, `Note.Visibility`; migration with Owner rows backfilled
- [ ] 1.3 Row-level security policies for the campaign-scoped and user-private tables; policy test suite (role × table ×
  action) as `dnd_app`

## 2. App gate and repositories

- [ ] 2.1 `CampaignAccess` gate (roles, public viewer, admin read, archived) with tests mirroring the policies
- [ ] 2.2 Repositories reshaped behind the gate (campaigns, heroes, Bastions, notes, log, combats); hidden rows read as
  not found
- [ ] 2.3 MCP tools and chat: `campaignId` / `heroSnapshotId` through the gate; `prep_session` Owner/Co-DM only

## 3. Members, invites, visibility

- [ ] 3.1 Invite by exact email, accept/decline, leave, remove, role change (with hero/Bastion return rules)
- [ ] 3.2 Public/private switch, Public campaigns list, warnings and notice
- [ ] 3.3 Note visibility (Private / DMs / Everyone)

## 4. Pages

- [ ] 4.1 Campaigns page: My campaigns, Invites, Public campaigns
- [ ] 4.2 Campaign page: Members tab, role-aware tabs, archived banner; hero/Bastion move-in lists

## 5. Lifecycle

- [ ] 5.1 Purge: archive owned campaigns, remove memberships, delete empty archived campaigns; admin delete after a year
- [ ] 5.2 Owner-edit guards (edition, Bastions switch)

## 6. Docs and checks

- [ ] 6.1 README, CLAUDE.md (persistence + campaigns), `.http`/insomnia if routes change; markdown lint
- [ ] 6.2 Full suite green, PCC role created, app rebuilt, live check with three accounts (owner, player, stranger)
