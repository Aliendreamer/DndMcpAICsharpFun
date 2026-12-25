# Phone-friendly Pages Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: superpowers:subagent-driven-development, task by task. Steps use checkbox (`- [ ]`) syntax.

**Goal:** Every page is usable on a phone, play first. The desktop does not change.

**Architecture:** One compact-screen media query for layout, `pointer: coarse` for sizes, all in `wwwroot/app.css`. A small script for the sidebar. Little markup.

**Spec:** `design.md` and `specs/` beside this file; "Decided by the owner" wins. Measured problems are in the tables of `design.md`.

## Global Constraints

- Serena for every tracked file (`replace_content`: literal mode, parameter `repl`); never sed, python or heredoc. Read `git diff` of each file before a commit.
- **Compact** = `@media (max-width: 820px), (max-height: 500px)`. **Desktop** = `@media (min-width: 821px) and (min-height: 501px)`. **Touch** = `@media (pointer: coarse)`.
  No other layout width is added. The `max-width` 480, 900, 1000, 1200, 1560 and `max-height` 780, 900 blocks stay as they are.
- No new colour, theme or library. CSP (`Extensions/SecurityHeaders.cs`) is `script-src 'self'`: a script is a file in `wwwroot`, no inline script or `on...=` attribute.
- On the desktop nothing moves: new controls and texts are `display: none` outside compact.
- Tests by CLAUDE.md "Rules for a new test": none for CSS, wording or markup order. Failing test first, its output in the report. Only the tests of what changed.
- Another agent may be in the tree: never `git stash`, never `git add -A` (add by name), never touch `openspec/changes/code-documentation-site/`,
  never read or stage `Config/appsettings.Production.json` or `.env`. Commits on `main`, ending `Co-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>`.
- Line numbers are as of commit `6db1356e`; after an earlier task, find the rule by its selector.

## Browser checks (every task)

Rebuild the app image (CSS and scripts are baked in), sign in with temporary users as `.claude/skills/dev-flow/ui-gates.md` says, and delete them and all test data after.
Use your own browser context (the Playwright browser may be shared). **Phone contexts need `hasTouch: true, isMobile: true`**, or `pointer: coarse` does not match.
Sizes: **P** 390x844, **S** 360x640, **L** 844x390, **K** 390x400 (keyboard), all touch; **D** 1280x800, no touch.

Measure with `evaluate`, visible elements only, and report the numbers:

- **M1 sideways:** `documentElement` and `.main-content` have `scrollWidth - clientWidth` = 0. **M2 window:** `scrollingElement.scrollHeight <= innerHeight` (all sizes).
- **M3 targets:** `button, a.btn, a.page-tab, summary, select, textarea, input` (a tick box counts by its `label`) under 44x44: 0. Links inside running text do not count.
- **M4 fields:** inputs, selects, textareas with computed font size under 16px: 0. **M5 text:** elements with own text and font size under 14px: 0.
- **M6 squeezed:** elements with `overflow-y` auto/scroll, `scrollHeight > clientHeight` and `clientHeight < 200`, except `.main-content`: 0.
- **D0 desktop unchanged:** BEFORE the first edit of a task save `getBoundingClientRect` of `.sidebar, h1, button, input, select, .page-tab, .card` on the task's routes;
  after, the same list: 0 rects differ by more than 1px.

## Review Focus

- A page with fit-to-screen on the desktop still has it at D (only lists scroll). Sticky tabs still stick (an ancestor with `overflow` other than `visible` breaks them).
- The running fight: live reload keeps the scroll place, and a typed initiative leaves the fight where it was in both layouts.
- The sidebar never leaves the page `inert`: after a link, Back, a resize to desktop.
- Player and viewer see the same Game table and hero rules as before (nothing new is shown to them).

---

### Task 1: The shared rules

**Files:** `wwwroot/app.css`, `wwwroot/app.js`, `DndMcpAICsharpFun.Tests/Live/Js/initiative-scroll.test.cjs`.

- [ ] Change only the query line of each block, **in place** (the cascade order stays, so the desktop cannot change). `max-width: 820px` becomes Compact at lines
  373, 503, 626, 737, 1300, 1469, 2075, 2319, 2403, 2570, 2657, 2770. `min-width: 821px` becomes Desktop at 492, 1752, 2615; line 498 and 824 get `and (min-height: 501px)`.
  Put a comment at the top of the file naming the three queries.
- [ ] `app.js`, `window.bookReader`: its `matchMedia` gets the Compact query (CSS 2319 hides the second page, the script turns by one).
- [ ] `app.js`, the initiative `change` handler: on a low screen the page scrolls, not the list. Take `list` when `list.scrollHeight > list.clientHeight`,
  else `list.closest(".main-content")`, and hold that one's `scrollTop`. Test: the list does not overflow, the row moves, `.main-content` keeps its place; the old tests stay green.
- [ ] One new Compact block **at the end of the file**, "the page scrolls as one": `flex: none; min-height: 0; max-height: none; overflow: visible` for `.hero-detail`,
  `.hero-summary`, `.tab-grid`, `.sheet-columns`, `.sheet-col`, `.sim-layout`, `.sim-choices`, `.sim-dice`, `.hero-create`, `.hero-create-layout`, `.hero-create-form`,
  `.hero-create-step`, `.builds-page`, `.builds-layout`, `.builds-list`, `.builds-detail`, `.builds-form`, `.scratch-page`, `.scratch-layout--build`, `.scratch-card`,
  `.scratch-tabpanel`, `#panel-library .scratch-library`, `.enc-lib-list`, `.maps-page`, `.campaign-maps` (and its `> .map-list`), `.maps-tab`, `.campaigns-page`,
  `.campaigns-body`, the `.campaign-detail:has(...)` rule (1364), the tab rules 1368 and 1372, `.news-page`, `.news-bands` and the band rules 1486-1500, `.review-page`,
  `.review-layout`, `.review-list`, `.review-entity`, `.admin-page`, `.admin-body`, `.admin-body--eval`, `.quality-page`, `.quality-main`, `.quality-left`,
  `.quality-table-wrap`, `.quality-side`. Copy each desktop selector exactly so the override has its specificity. `.quality-table-scroll` keeps `overflow-x: auto`.
- [ ] Same block: the short capped lists let go too (`max-height: none; overflow: visible`): `.loadout-list`, `.loadout-picks`, `.reward-list`, `.encounter-monsters`,
  `.person-controls`, `.start-enc-party`, `.levelup-dropped ul`, `.party-heroes`, `.enc-proposals`, `.encounter-sim-log`, `.encounter-estimate-notes`, `.rest-gains`,
  `.party-rest-heroes`, `.party-rest-list`, `.party-rest-line`, `.aura-list`, `.admin-recent-views .recent-views-list`.
- [ ] Long pickers keep their own list: `.pick-list`, `.monster-picker-list`, the list at line 2372 get `max-height: max(200px, 50dvh)` (the `max` keeps the spec's
  200px below 400px of height). `.messages`, `.reader-body` and the book reader stay. Both `<Virtualize>` pickers must keep a scrolling parent.
- [ ] Sticky: `.hero-detail > .page-tabs`, `.campaign-detail > .page-tabs`, `.admin-page > .page-tabs` and the Bastion page's tabs get `position: sticky; top: 0;
  z-index: 5; background: var(--ink)`. `.look-only-bar` gets `position: sticky; top: 0; z-index: 6` (a refusal far down a long page must be seen).
- [ ] Text, Compact: `:root { --fs-xs: 14px; --fs-sm: 15px; }`; `input, select, textarea { font-size: 16px }` with enough specificity for the chat box and every field;
  fix each hard-coded size under 14px that M5 finds (arrows and drawings are not text).
- [ ] Sizes, Touch block at the end: `min-height: 44px !important; min-width: 44px !important` on `.btn`, `button`, `.page-tab`, `summary`, `select`, text-like inputs,
  `textarea`, `.pick-row`, `.source-chip`, `.log-delete`, `label:has(> input[type=checkbox], > input[type=radio])`. `!important` because this is a floor that
  no component rule (36px, 40px, several classes) may lower. Excluded: `.sidebar-nav a` (Task 4: eleven would not fit), `.num-arrows button` and `.info-tip-btn` (own rules).
  `.info-tip-btn`, breadcrumb links and chips keep their drawing and grow the hit area with a centred 44x44 `::after`.
- [ ] Number arrows, Touch: side by side, down left (`.num-arrows, .die-arrows { flex-direction: row-reverse; width: 90px }`, buttons 44x44), the input gets 92px of
  right padding and its width grows by that, the compact variant (2788-2795) included; widen the initiative column of `.c-line` (also in the 480 block), `.pf-act .num-field`
  and `.enc-field .num-field` to match. `NumberArrows.razor` and `num-field.js` are unchanged.
- [ ] Checks: at P, S, L, K on `/`, `/library` + one book, `/builds`, `/campaigns` + one campaign's every tab, `/heroes`, `/bastions`, `/maps`, `/encounter-builder`,
  `/news`, `/mcp-access`, `/admin/*`: M1, M2 = pass; M3, M4, M5, M6 = 0 (the top bar, the Game table and the hero header are later tasks). L: an arrow is 44x44.
  D0 on the same routes. Run `node --test DndMcpAICsharpFun.Tests/Live/Js/`. Commit.

### Task 2: Game table

**Files:** `wwwroot/app.css`; `CompanionUI/Pages/Campaigns/CampaignTable.razor` (29-39) and `CompanionUI/Components/InitiativeTracker.razor` (45-53) only if CSS can't do it.
CSS of the table: 1589-1640, 1712-1757, 1830-1867, 2075-2100, 2552-2617.

- [ ] Compact head: `.table-head > .breadcrumbs { display: none }`; `.table-head > .join-session, > .attendance` become `flex: 0 1 auto` so title, session name,
  "End session" and avatars wrap as one line; `.fight-head` keeps name, round and "Next turn" in the first row ("Show players everything" may wrap below).
- [ ] Which scrolls: let go (as in Task 1) `.campaign-table`, `.table-layout`, `.table-main`, `.table-fight`, `.table-map`, `.table-map-panel`, `.initiative-tracker`,
  `.combatant-list`, `.pf-list`, `.fight-empty`, `.start-enc-list`, `.table-pane`, `.dice-section`, `.dice-scroll`, `.dice-history`, `.end-review-list`, `.fight-history-list`,
  in **two** places: `@media (max-height: 500px)` always; `@media (max-width: 820px) and (min-height: 501px)` only under
  `.campaign-table:not(:has(.table-layout[data-tab="Fight"] :is(.combatant-list, .pf-list)))`, so on an upright phone a running fight's list stays the one scroller.
- [ ] Low screen: `.table-side { display: contents }` (its box holds only the tabs there, so sticky could not work inside it; `order: -1` moves to `.table-side .page-tabs`),
  tabs sticky `top: 0; z-index: 5`, `.fight-head` sticky `top: 44px; z-index: 4; background: var(--surface)`. No ancestor of either may keep `overflow: hidden`.
- [ ] Dice, Compact: `.pane-dice .dice-felt { height: 140px }`.
- [ ] Checks with a running fight of 4 fighters. P and S: tabs, "Next turn" and the current fighter's name have `bottom <= innerHeight` without scrolling; fight list
  `clientHeight >= 200` (S) and no other scroller. L: scroll to the current fighter, tabs and "Next turn" stay in view, the whole row with "Hit" and "Heal" is between
  the fight head and the screen's bottom; every fighter reachable. K: the amount field and its button can both be scrolled into view. Dice at P and S: all die buttons and
  "Roll" in the first screen. M1-M6 on Fight, Dice, Hero, Map, Log, start area, party rest, end review.
- [ ] Live, two users (player, then viewer) beside the DM at P and L: the DM's "Next turn" and damage arrive, the reader's scroll place does not jump to the top;
  the DM types an initiative that moves the row: the view stays (`.main-content.scrollTop` differs by 0 at L). "View as" at P: the banner and a refused change's bar show.
- [ ] D0 on the table (Fight, Map, every tool), M2 and fight list still scrolling at D. Commit.

### Task 3: Hero page

**Files:** `CompanionUI/Pages/Campaigns/HeroDetail.razor` (toolbar 118-188, build line 78-107), `HeroPageModel.cs`, `wwwroot/app.css`;
tests `DndMcpAICsharpFun.Tests/Components/HeroPageModelTests.cs`, `HeroPageTests.cs`.

- [ ] "More" is a **button with a class, not `<details>`** (design said `<details>`; a closed one hides its content on the desktop too). In the toolbar, after Edit:
  `<button type="button" class="btn btn--ghost hero-more" aria-expanded="...">More</button>`, shown when `HeroPageModel.HasMoreActions` (not editing and at least one of
  the buttons below would be drawn). State `_moreOpen` in the razor, reset when the hero changes; open sets `more-open` on `.hero-detail`.
- [ ] Rare actions get the class `hero-more-item`: Delete, `.hero-move`, Copy to campaign, Give magic item, "Link a build", and `HeroMarkButtons` inside
  `<div class="hero-more-item hero-more-wrap">`. "Edit", "Save Character", "Cancel", "Unlink" and the locked-in-fight line stay out. Panels they open stay where they are.
- [ ] CSS: `.btn.hero-more { display: none }` and `.hero-more-wrap { display: contents }` (plain `.hero-more` loses to `button.btn`); Compact:
  `.btn.hero-more { display: inline-flex }`, `.hero-detail:not(.more-open) .hero-more-item { display: none }`. Check the long `.hero-detail button:not(...)` rule (761) does not win.
- [ ] Tests: model, `HasMoreActions` false for a viewer of another's hero and true for the owner (one test, both rows); page, "More" flips `aria-expanded` and `more-open`.
  Existing tests find buttons by text and keep working, since hidden buttons stay in the page. Run `--filter-class "*HeroPage*"`.
- [ ] Checks: P, a campaign hero and a practice hero: tabs, hit points and "Damage" have `bottom <= 844` without scrolling. P and S with "More" open: all actions
  reachable, delete and "Mark dead" confirms fit (M1 = pass). S, L, K: the header scrolls away, tabs stick, M6 = 0 on Sheet, Summary, Level up (a planned level),
  Simulate, History, Edit, Give magic item, and a short rest asked and running. K: a focused edit field and "Save Character" can both be scrolled into view.
  M3-M5 = 0 on each. Also the Game table's Hero tool. D0: the hero page's rects unchanged at D, and no "More" button. Commit.

### Task 4: Menu and sidebar

**Files:** `CompanionUI/Layout/MainLayout.razor` (9-38), `CompanionUI/Components/Icon.razor` (add `menu`), new `wwwroot/menu.js`, `CompanionUI/Components/App.razor`
(load it after `dialog.js`), `wwwroot/app.css` (492-556), new `DndMcpAICsharpFun.Tests/Live/Js/menu.test.cjs`, new `Components/MainLayoutTests.cs`.

**Why a script:** `MainLayout` is static (render modes are per page), so a C# click handler there never runs; a script also works before the circuit connects.

- [ ] Markup: before the nav, `<header class="menu-bar">` with `<button type="button" class="menu-button" data-menu="open" aria-controls="app-menu" aria-expanded="false">`
  (icon, "Menu", and `<InviteCount />` so invites stay visible) and `<span class="menu-brand">DnD Companion</span>`; then `<div class="menu-backdrop" data-menu="close">`.
  The nav gets `id="app-menu" tabindex="-1" aria-label="Menu"` and `<button type="button" class="menu-close" data-menu="close">Close</button>`. The link list is not copied.
- [ ] `menu.js`: delegated clicks on `[data-menu]`. Open: `.app-layout` gets `menu-open`; `.main-content` and `.menu-bar` get `inert` (no taps, no focus, no library);
  the nav gets `role="dialog" aria-modal="true"`, so `dialog.js` keeps Tab inside; `aria-expanded="true"`; focus the close button. Close undoes all of it and focuses
  `.menu-button`. It closes on the close button, the backdrop, Escape, and **going to a page**: a click on an `a` inside the nav (also the current page),
  `Blazor.addEventListener("enhancedload", ...)` and `popstate`; these three do not take the focus back (the new page's `h1` gets it). A `matchMedia` change to
  Desktop closes it too, or the desktop would stay `inert`. Enhanced navigation rewrites the server's attributes, which is why closing must be idempotent.
- [ ] CSS: `.menu-bar, .menu-backdrop, .menu-close { display: none }` (with enough specificity). Compact: delete the whole top-bar block (503-556, icons only) and write:
  bar as a flex row; `.sidebar` `position: fixed; inset: 0 auto 0 0; width: min(280px, 85vw); overflow-y: auto; z-index: 60; transform: translateX(-100%);
  visibility: hidden; transition: transform .2s, visibility .2s`; `.menu-open .sidebar` shown; backdrop `position: fixed; inset: 0; z-index: 55` while open;
  links with labels, one below the other, `min-height: 44px`. Reduced motion is already covered by line 46.
- [ ] Node tests (fake document as in `dialog.test.cjs`): opening sets `inert` and `aria-expanded`; button, backdrop and Escape each close and focus "Menu";
  a link click and `enhancedload` close; a change to desktop closes. bUnit: the layout offers no `/admin` link to a user without the role and does to an admin.
- [ ] Checks P, S, L: top bar holds only Menu and the name, one row, under 60px high; open: all pages by name, username, "Change password", "Logout", each >= 44px,
  the sidebar scrolls at L; 20 Tabs keep the focus out of `.main-content`; all four closes, then `inert` count = 0; Maps from the menu opens Maps with it closed;
  Back while open. No CSP error in the console. D: D0 on the sidebar, no Menu button, window resized from P with the menu open: `inert` count 0. Commit.

### Task 5: Long forms, admin lists, hover

**Files:** `wwwroot/app.css`; `CompanionUI/Pages/Admin/AdminUsers.razor` (70-132), `AdminBooks.razor` (72-132); `CompanionUI/Components/InfoTip.razor`;
`InitiativeTracker.razor` (49), `PartyTab.razor` (149), `LevelUpWizard.razor` (97), `Chip.razor`, `SpellLoadoutsPanel.razor` (47), `EvalHistoryPanel.razor` (102),
`EncounterPanel.razor` (192, 300).

- [ ] `data-label` on every `td` of the two admin tables (the column's `th` text). Compact: `thead` visually hidden (as `.sr-only`), `.admin-table tr` a card,
  `td` a row "label | value" with `td::before { content: attr(data-label) }`, names wrap by words, `.builds-actions` and confirms wrap, no ellipsis on `.admin-state`.
  Eval's run table scrolls sideways inside its own box only.
- [ ] Text only on hover: where the `title` says more than the screen, add it as `<span class="compact-only">` (`display: none`; Compact `inline`): the fight's
  "show all" explanation, "Played by", the two eval badges, the marked chip, the gone spell, the reason "Comment" is off, the attack numbers. The admin state and the
  build line show whole on compact, so need no copy. Icon buttons already have `aria-label` and stay.
- [ ] `InfoTip`: the button gets `tabindex="0"` (Safari then focuses it on a tap); Touch: `.info-tip-btn:focus + .info-tip-text { display: block }`; Compact:
  `.info-tip-text` max-width `min(260px, 80vw)`.
- [ ] `/heroes/new` (practice and campaign) and the encounter builder: "Create hero" and "Save" are reached by scrolling the one page; no nested checklist under 200px.
- [ ] Tests: no new ones (wording and CSS). Run `--filter-class "*Admin*"`, `"*Eval*"`, `"*LevelComponent*"`, `"*EncounterPanel*"`, `"*SpellLoadouts*"`, `"*PartyTab*"`.
- [ ] Checks P, S, L: Users and Books: 0 cells with text narrower than its longest word, every action button inside the screen (M1 = pass), M3 = 0, one page scroll;
  each admin dialog fits or scrolls itself. A tap on an "i" shows its text fully on screen. M1-M6 on `/heroes/new` and the builder with a monster and a reward. K: the
  builder's name field and "Save". D0 on the two admin pages, the hero sheet and the builder. Commit.

### Task 6: Finish

**Files:** `CLAUDE.md`, `openspec/changes/phone-friendly-pages/tasks.md`.

- [ ] Every route of `design.md`'s table again at P, S, L, K, D: M1, M2 pass, M3-M6 = 0, as DM, player and viewer where they differ; list each exception with its number.
- [ ] `grep -n "@media" wwwroot/app.css`: every layout query is Compact, Desktop or one of the listed untouched ones.
- [ ] CLAUDE.md, under Architecture: the three queries; the page scrolls on compact and which areas keep their own scroll; the `!important` 44px floor; a new page goes in
  the one menu; a new fit-to-screen container must let go on compact; a hover `title` needs visible text too. `pnpm lint:md` = 0 errors. Tick `tasks.md`.
- [ ] `dotnet build` (0 warnings), `node --test DndMcpAICsharpFun.Tests/Live/Js/`, the whole `dotnet test --project DndMcpAICsharpFun.Tests` once,
  `dotnet format DndMcpAICsharpFun.slnx --verify-no-changes --include` the touched files. Commit.
- [ ] Tell the owner the app is live, and that a real phone, real keyboard and iPhone zoom are still unproven.
