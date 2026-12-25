# Tasks

## 1. Database

- [x] 1.1 Status, unique index, request table with row-level security, mark on the membership; heroes there today. Tests: who reads a request.
- [x] 1.2 The guard trigger and the functions. Tests: every role against every action; two heroes at once; archived; running fight; take out, then add.
- [x] 1.3 The end of a fight marks a hero at 0 dead. Tests: 0, 1, a hero that left the fight, after a restart.

## 2. The party

- [x] 2.1 `GetPartyAsync` and every place that means the party. Tests: fight with and without a session, party rest, rolls; the guard test.
- [x] 2.2 The new hero takes the old one's place in the open session; joining without a choice. Tests: place taken over; record kept.
- [x] 2.3 Dead: no rests and no changes of the current state; alive again: hit points and exhaustion. Tests: one table of cases.

## 3. Pages

- [x] 3.1 Party tab: active heroes, "Change hero", the DM's requests, "Former heroes". Tests: who sees which button; a refusal.
- [x] 3.2 Hero page and Game table: "Mark dead" and "Mark alive" for the DMs, the "Dead" sign. Test: who sees them.
- [x] 3.3 New hero and copy: a free place or a request. Tests: both ways; the place was taken meanwhile.
- [x] 3.4 The fight's end review says who will be dead. Test: follows the typed number.

## 4. Finish

- [x] 4.1 CLAUDE.md and README.
- [ ] 4.2 Rebuild the app, look at it in the browser, tell the owner; full test suite; commit; archive.
