# Pages everyone can use

## Why

Nobody has checked the pages for people who use a screen reader, only the keyboard, or need strong contrast (owner,
2026-12-26). In JavaScript projects axe finds such faults; Blazor pages can use the same axe, because it checks the finished
page in the browser.

## What Changes

- **A check with axe** over the app's pages, in the browser test project that exists, run by hand.
- **The faults it finds are fixed**, and a small number of things axe can't see are tried once by keyboard.

## Capabilities

### New Capabilities

- `accessible-pages`: what the pages must meet, and how it is checked.

### Modified Capabilities

None.

## Impact

- **Code:** `DndMcpAICsharpFun.BrowserTests`, pages, components and `wwwroot/app.css`.
- **Package:** `Deque.AxeCore.Playwright` (Deque's own), browser tests only. The app itself gets nothing new.
