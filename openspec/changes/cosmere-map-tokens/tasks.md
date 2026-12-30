# Tasks

## 1. Saved places

- [x] 1.1 Places and sizes in `FightState`, moved through `CosmereFightService`; verify with service tests of who may move, a new
  service reading the same places, and an old state that still reads, seen failing first
- [x] 1.2 Waiting places that hidden fighters don't shift; verify with a pure test of hide, reveal and join, seen failing first

## 2. The page

- [x] 2.1 Errors in `MapTokenLayer` shown and caught; verify with a component test of a refused save
- [x] 2.2 Drag offset, "Full size" and 44 px targets in `map-tokens.js` and `app.css`; verify in the browser at desktop and phone size
- [x] 2.3 Keyboard: a token one may move takes focus and the arrows move it; verify in the browser

## 3. Words

- [x] 3.1 The help page's Game table part and the rule in `CLAUDE.md`; remove the "TRY-OUT" comments; `pnpm lint:md` passes
