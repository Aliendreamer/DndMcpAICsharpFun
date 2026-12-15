## 1. Hub and browser script

- [ ] 1.1 Hub with sign-in, origin and campaign checks, user identity per call, joins capped; tests with stranger
- [ ] 1.2 Announcer used by the saves; connections leave the group when access is lost, and close when a user is disabled
- [ ] 1.3 SignalR client file and one script per tab: join, reconnect and catch up; two-user identity test
- [ ] 1.4 `.http` and insomnia entries for the negotiate request

## 2. Announce after saves

- [ ] 2.1 Campaign, member, hero, note and log writes; a test per write method
- [ ] 2.2 Combat and Bastion writes (turns included); a test per write method
- [ ] 2.3 User purge, disable and soft delete announce for the campaigns they touch

## 3. Pages

- [ ] 3.1 Campaign page and Campaigns page, with lost access and role changes
- [ ] 3.2 Game table: log, role changes, and two open trackers in step
- [ ] 3.3 Hero page and Bastion page, with the "changed while you were editing" notice
- [ ] 3.4 Invite count in the menu

## 4. Finish

- [ ] 4.1 Full suite green, zero warnings, app rebuilt, CLAUDE.md and README updated and linted
- [ ] 4.2 Live check with three accounts (DM, player, stranger) in separate browsers; accounts removed afterwards
