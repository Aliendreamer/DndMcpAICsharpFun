## 1. Shared rules (`wwwroot/app.css`)

- [x] 1.1 The compact-screen query replaces the 820 px blocks; the desktop blocks get the matching height condition
- [x] 1.2 The page scrolls as one: the fit-to-screen containers let go on a compact screen; sticky tabs; long pickers capped at 50dvh
- [x] 1.3 Touch sizes under `pointer: coarse`, number arrows included; 16 px fields; 14 px smallest text

## 2. Play first

- [x] 2.1 Game table: short header, sticky tabs and "Next turn" on a low screen, dice and "Roll" in one screen (`CampaignTable.razor`)
- [x] 2.2 Hero page: the "More" disclosure (`HeroDetail.razor`); "Now", rests, level-up and Simulate checked at all sizes
- [x] 2.3 Live check of a fight as DM (not looked at as player or viewer)

## 3. The rest

- [x] 3.1 "Menu" button and sidebar in `MainLayout.razor`: opens, closes four ways, focus stays inside and comes back
- [x] 3.2 New hero and Encounter builder: long forms checked, "Create hero" and "Save" reachable
- [x] 3.3 Users and Books as cards (`AdminUsers.razor`, `AdminBooks.razor`)
- [x] 3.4 Hover-only text and `InfoTip` on tap

## 4. Finish

- [x] 4.1 One look at the changed pages; the second round over every route dropped by the owner on 2026-12-25
- [x] 4.2 CLAUDE.md gets the phone rules; lint
- [x] 4.3 Owner told; they closed the change on 2026-12-26
