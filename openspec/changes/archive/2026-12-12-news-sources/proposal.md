# Proposal: news from several sites

## Why

The owner wants D&D news from more than D&D Beyond (2026-12-12): EN World, Wargamer, Bell of Lost Souls and Polygon,
shown as one band per site on a page that fits the screen and never scrolls.

## What Changes

- `/news` reads a configured list of feeds; each band shows the site name (linking to its news page) and as many of
  its latest headlines as fit. The window and the page never scroll; headlines that do not fit are hidden whole.
- Each site is cached on its own for 3 hours with fail-safe; a site with nothing to show is left out with a short note.
- Bell of Lost Souls keeps only D&D posts (title filter); every link must be on its own site's domain.

## Capabilities

### Modified Capabilities

- `news-page`: several sources, banded one-screen layout.

## Impact

- `Features/News/*`, `Extensions/NewsExtensions.cs`, `CompanionUI/Pages/News.razor`, `wwwroot/app.css`, tests.
- No database change, no background job, no HTTP route, no GPU, no chat change.

> 2026-12-12 after the browser check: the owner removed Polygon (blocks automated readers) and Bell of Lost Souls
> (mostly Warhammer; one D&D post got through the filter). Defaults are D&D Beyond, EN World and Wargamer.
