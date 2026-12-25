## Why

Every page fits a 390 px phone without sideways scrolling, but many are hard or impossible to use there. Measured on an emulated phone on
2026-12-25: a page keeps its header and buttons fixed and lets only the inner list scroll, so the list gets what is left. On the hero sheet that
is 341 px of 844, 137 px of 640, and 0 to 55 px with the phone on its side. On the Game table with the phone on its side the fighters get 9 px.
Buttons are often 35 to 40 px high (the number arrows 12 by 19), typed fields use 13.5 px text (an iPhone zooms in on anything under 16 px),
and the menu is eleven icons without words.

## What Changes

- One definition of a **compact screen** (narrow, or low as a phone on its side), used by every phone rule. Today only the width counts, so a
  phone on its side gets the desktop layout.
- On a compact screen **the page scrolls as one** and inner areas stop being squeezed. The window itself still does not scroll. The chat, the
  book reader and long pickers keep their own scrolling list.
- The **Game table** and the **hero page** get a short header, so play starts in the first screen.
- On touch screens every control is **at least 44 by 44 px**, typed fields use **16 px** text and no text is under **14 px**.
- The row of icons at the top goes away. A **Menu** button opens a **sidebar** with every page by name, one below the other.
- The **admin lists** (Users, Books) become one card per row on a compact screen.
- Nothing a player needs is shown only on hover.

No new colours, no new theme, no separate mobile app (roadmap 25 is a different thing). The desktop layout does not change.

## Capabilities

### New Capabilities

- `phone-layout`: what every page does on a compact or touch screen.

### Modified Capabilities

- `admin-area`: on a compact screen an admin page scrolls as one instead of only its list.

## Impact

Mostly `wwwroot/app.css`. Markup changes in `CompanionUI/Layout/MainLayout.razor` (menu), `CompanionUI/Pages/Campaigns/HeroDetail.razor`
(header actions), `CompanionUI/Pages/Campaigns/CampaignTable.razor` (header) and the two admin lists
(`CompanionUI/Pages/Admin/AdminUsers.razor`, `AdminBooks.razor`). No database, API or chat change.
