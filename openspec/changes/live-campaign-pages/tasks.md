## 1. Hub and browser script

- [x] 1.1 Hub with sign-in, origin and campaign checks, user identity per call, joins capped; tests with stranger
- [x] 1.2 Announcer used by the saves; connections leave the group when access is lost, and close when a user is disabled
- [x] 1.3 SignalR client file and one script per tab: join, reconnect and catch up
- [x] 1.4 `.http` and insomnia entries for the negotiate request

## 2. Announce after saves

- [x] 2.1 Campaign, member, hero, note and log writes; a test per write method
- [x] 2.2 Combat and Bastion writes (turns included); a test per write method
- [x] 2.3 User purge, disable and soft delete announce for the campaigns they touch

## 3. Pages

- [x] 3.1 Campaign page and Campaigns page, with lost access and role changes
- [x] 3.2 Game table: log, role changes, and two open trackers in step
- [x] 3.3 Hero page and Bastion page, with the "changed while you were editing" notice
- [x] 3.4 Invite count in the menu

## 4. Finish

- [x] 4.1 Full suite green, zero warnings, app rebuilt, CLAUDE.md and README updated and linted
- [x] 4.2 Live check with three accounts (DM, player, stranger) in separate browsers; accounts removed afterwards
