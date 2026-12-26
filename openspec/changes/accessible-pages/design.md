# Design

## Decisions

**D1. axe in the browser we have.** `Deque.AxeCore.Playwright` runs axe-core in the Playwright browser of
`DndMcpAICsharpFun.BrowserTests`, which starts its own app, database and Keycloak and signs in its own users. bUnit has no
browser, so axe can't run there, and Blazor has no checker of its own.

**D2. The rules** are WCAG 2.0, 2.1 and 2.2, levels A and AA. A rule is switched off only with its reason in the code.

**D3. What is opened.** Every page of the menu, a campaign with each of its tabs, the Game table with a running fight, a hero
with each tab, the help page and the Keycloak sign-in page; as the DM, with seeded data, at desktop width. The phone width is
opened for the campaign, the table and the hero only.

**D4. One list, then fixes.** The first run writes every fault, grouped by rule and by shared component, to one file. Most
come from a few shared places (colours, the menu, buttons with only a sign), so they are fixed there and not page by page.
One run afterwards proves it. No other measuring.

**D5. Later changes.** The check stays a class of the browser tests, so it runs only when the owner asks.

## Risks

- axe finds only part of all faults. Focus order, focus after a dialog and live messages are tried by keyboard once.
- Contrast fixes change colours the owner knows. They change as little as the rule needs.
