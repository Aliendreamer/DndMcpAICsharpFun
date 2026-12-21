## 1. Data

- [x] 1.1 Add `environment` to the programmatic Monster fill list; test `ForProgrammatic(Monster)` contains it.
- [x] 1.2 Rebuild the app; `fill-fields` mm14 and mm24; check add-only diff; commit canonical; `ingest-entities` both.

## 2. Builder

- [x] 2.1 Monster source exposes each candidate's environments.
- [x] 2.2 Generator: optional environment filter; automatic shared environment (rules in design 2); result carries it.
- [x] 2.3 Candidate shuffle per build so Reroll differs; tests with a fake source.

## 3. Panel

- [x] 3.1 Environment select, environment shown in the result, Reroll button.
- [x] 3.2 Compact monster cards (count, CR, AC, HP, type; expand → chat card); inner scroll only.
- [x] 3.3 bUnit tests for the panel (cards render, reroll rebuilds, environment passed).

## 4. Check

- [x] 4.1 Full suite 6690/6690; live builder check (6 builds, each one shared terrain, via the service before the opt-in change); the panel's look in a browser is left to the owner.
