# Tasks

Database tests need Docker: the owner runs those. Each test is seen failing before the fix where it can run here.

## 1. Rests and injuries

- [x] 1.1 Count no dead hero in `Helps`; verify with a unit test
- [x] 1.2 Refuse an injury roll when the shown count differs, and a second effect; verify with `HeroCare` tests
- [x] 1.3 Lock the helper and check inside the step; verify with a test of two rests at once

## 2. Migration

- [x] 2.1 Trigger for a hero leaving a campaign; verify with a repository test of rest, healed and open injuries
- [x] 2.2 Hero-place functions count a running Cosmere fight; verify with a repository test of mark and change
- [x] 2.3 Show the refusals on the Cosmere pages and update the help page (rests, injuries, fights); verify by reading both

## 3. Late joiners

- [x] 3.1 Add late heroes to a running Cosmere fight; verify with a test of a join and of a removed hero

## 4. Values that save on their own

- [x] 4.1 Stakes tick and scene numbers wait their turn; verify with a component test of two quick changes
