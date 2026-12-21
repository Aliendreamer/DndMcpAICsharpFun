## 1. Data

- [ ] 1.1 Add `environment` to the programmatic Monster fill list; test `ForProgrammatic(Monster)` contains it.
- [ ] 1.2 Rebuild the app; `fill-fields` mm14 and mm24; check add-only diff; commit canonical; `ingest-entities` both.

## 2. Builder

- [ ] 2.1 Monster source exposes each candidate's environments.
- [ ] 2.2 Generator: optional environment filter; automatic shared environment (rules in design 2); result carries it.
- [ ] 2.3 Candidate shuffle per build so Reroll differs; tests with a fake source.

## 3. Panel

- [ ] 3.1 Environment select, environment shown in the result, Reroll button.
- [ ] 3.2 Compact monster cards (count, CR, AC, HP, type; expand → chat card); inner scroll only.
- [ ] 3.3 bUnit tests for the panel (cards render, reroll rebuilds, environment passed).

## 4. Check

- [ ] 4.1 Full suite; live: build "4 × level 5, Medium, 2024" on /scratch through the service — one terrain, cards.
