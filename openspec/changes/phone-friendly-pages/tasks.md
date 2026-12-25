## 1. Shared rules (`wwwroot/app.css`)

- [ ] 1.1 The compact-screen query replaces the 820 px blocks; the desktop blocks get the matching height condition
- [ ] 1.2 The page scrolls as one: the fit-to-screen containers let go on a compact screen; sticky tabs; long pickers capped at 50dvh
- [ ] 1.3 Touch sizes under `pointer: coarse`, number arrows included; 16 px fields; 14 px smallest text

## 2. Play first

- [ ] 2.1 Game table: short header, sticky tabs and "Next turn" on a low screen, dice and "Roll" in one screen (`CampaignTable.razor`)
- [ ] 2.2 Hero page: the "More" disclosure (`HeroDetail.razor`); "Now", rests, level-up and Simulate checked at all sizes
- [ ] 2.3 Live check of a fight with a second user as player and as viewer

## 3. The rest

- [ ] 3.1 "Menu" button and sidebar in `MainLayout.razor`: opens, closes four ways, focus stays inside and comes back
- [ ] 3.2 New hero and Encounter builder: long forms checked, "Create hero" and "Save" reachable
- [ ] 3.3 Users and Books as cards (`AdminUsers.razor`, `AdminBooks.razor`)
- [ ] 3.4 Hover-only text and `InfoTip` on tap

## 4. Finish

- [ ] 4.1 Every route again at 390x844, 360x640, 844x390 and 1280 wide
- [ ] 4.2 CLAUDE.md gets the phone rules; lint
- [ ] 4.3 Owner told; they try it on a real phone if one can reach the app
