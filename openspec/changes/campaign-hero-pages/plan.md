# Campaign and hero pages Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: superpowers:subagent-driven-development. Steps use checkboxes.

**Goal:** Put the party and the character sheet first, with everything else in tabs, and fix two chat annoyances.

**Architecture:** One `PageTabs` component; each page holds its open tab in a field and renders one tab body at a time.
Existing handlers and repositories are reused unchanged. A static helper writes the class line.

**Tech Stack:** Blazor Server (.NET 11), plain CSS in `wwwroot/app.css`, xunit v3, AwesomeAssertions.

**Spec:** `openspec/changes/campaign-hero-pages/` (`design.md`, `specs/`). The owner approved all choices on 2026-12-11.

## Global Constraints

- Work on `main`. Stage files by name; never `Config/*`, `.vscode/*`, `.claude/*`, `.playwright-mcp/*`. Do not push.
- All reads and edits of tracked files go through Serena. Never run `git stash` or `git stash pop`.
- Existing colour, spacing and font tokens only. The display font stays on page `h1`s.
- Every class used in markup has a rule in `wwwroot/app.css` that works under each parent that renders it.
- No sideways scroll at 1280 or 390 px; the window never scrolls (`.main-content` does). Phone breakpoint: 820 px.
- Warnings are errors. New `.cs` files end without a trailing newline.
- Tests: `dotnet test --project DndMcpAICsharpFun.Tests`.

## Review Focus

- Hero with no class: the class line and cards read "No class yet", not "Lv 0" or a blank.
- Long campaign and hero names: they wrap and never widen the page at 390 px.
- A failed book change: the error shows and the boxes return to the saved state, as today.
- Switching tabs with an open note edit or add-hero form: typed text is still there on return (it lives in page fields).
- Opening an old version, then Edit: edit starts from the latest sheet, as today.

---

### Task 1: Class line, tabs and list cards

**Files:** Create `Features/Campaigns/HeroSummary.cs`, `CompanionUI/Components/PageTabs.razor`,
`DndMcpAICsharpFun.Tests/Campaigns/HeroSummaryTests.cs` (or beside the existing campaign tests). Modify
`CompanionUI/Pages/Heroes.razor`, `CompanionUI/Pages/Campaigns/Campaigns.razor`, `wwwroot/app.css`.

**Produces:**

- `public static class HeroSummary { public static string ClassLine(CharacterSheet? sheet); }`
- `<PageTabs Tabs="string[]" Active="string" ActiveChanged="EventCallback<string>" />`: a `div.page-tabs` of
  `button.page-tab` (type button); the open one has class `active` and `aria-current="true"`; the row wraps on a phone.
- CSS class `entity-card` (link card look: surface, border, radius, hover and focus-visible ring, `min-width: 0`,
  `overflow-wrap: anywhere`) and `page-head` (title left, action right, wraps).

- [ ] **Step 1: Failing tests.** `ClassLine`: null or empty `Classes` gives `No class yet`; one class
  `Rogue`/3 gives `Rogue 3`; two classes with a subclass on the second give `Rogue 3 / Fighter 1 (Champion)`.
- [ ] **Step 2: Run them and see them fail**, then implement `HeroSummary` and see them pass.
- [ ] **Step 3: `PageTabs`** as above.
- [ ] **Step 4: Heroes page.** Grid of `<a class="entity-card">` to `/campaigns/{c}/heroes/{h}`: name, class line,
  `HP current / max · AC n` (only when the hero has a class), campaign name. Empty state text unchanged.
- [ ] **Step 5: Campaigns page.** `page-head` with the title and "+ New Campaign" (hidden while the form is open). The
  card body becomes a link to `/campaigns/{id}`; Delete/Confirm/Cancel stay buttons outside the link. In the create
  form the book list sits in `<details>` (closed) with summary `Source books (n selected)`. The no-rulebooks warning
  and scope line stay outside it. Remove `GoToCampaign`/`Nav` if unused. Delete CSS rules nothing uses any more.
- [ ] **Step 6: Build (0 warnings), run `HeroSummaryTests`, commit** `feat(ui): campaign and hero cards`.

### Task 2: Campaign page

**Files:** Modify `CompanionUI/Pages/Campaigns/CampaignDetail.razor`, `wwwroot/app.css`.

**Consumes:** `PageTabs`, `HeroSummary.ClassLine`, `entity-card`, `page-head`.

- [ ] **Step 1: Header.** Back link, `page-head` with the name and the "▶ Run session" link, description, then a muted
  line `{Setting or "No setting"} · {2014|2024} rules`. Under it the existing no-rulebooks warning, outside the tabs.
- [ ] **Step 2: Tabs** `Party`, `Notes`, `Settings & books`; field `_tab = "Party"`. Party: hero cards as links (name,
  class line, HP/AC when it has a class), last cell "+ Add hero", which becomes the existing inline form. Notes: the
  existing notes markup. Settings & books: the existing setting, edition and book controls, the books error and the
  scope line. Handlers unchanged; drop `GoToHero` if unused.
- [ ] **Step 3: CSS.** Party grid stacks to one column at 820 px. `.campaign-detail > button` rules reached the old
  direct-child buttons; make sure moved buttons keep the secondary look. Remove dead rules.
- [ ] **Step 4: Build (0 warnings), commit** `feat(ui): campaign page with party first`.

### Task 3: Hero page

**Files:** Modify `CompanionUI/Pages/Campaigns/HeroDetail.razor`, `wwwroot/app.css`.

**Consumes:** `PageTabs`, `HeroSummary.ClassLine`, `page-head`.

- [ ] **Step 1: Header.** Back link, `page-head` with name and Edit, then `{class line} · {campaign name}`; keep the
  campaign loaded in `OnInitializedAsync` for its name.
- [ ] **Step 2: Tabs** `Sheet`, `Level up`, `Build review`, `History`; `_tab = "Sheet"`; not rendered in edit mode,
  which always shows the sheet. Level up and Build review keep their markup and handlers, and are left out of the tab
  list when `LatestSnapshot` is null. All sheet sections stay, in their current order, after the header.
- [ ] **Step 3: Behaviour.** `ViewSnapshotAsync` sets `_tab = "Sheet"`; the snapshot notice with "Back to current" moves
  to the top of the Sheet tab. `EnterEdit` sets `_tab = "Sheet"`. A successful `ConfirmSaveAsync` sets `_levelUp`,
  `_levelUpError`, `_critique` and `_critiqueError` to null. History rows become real buttons.
- [ ] **Step 4: CSS.** `.hero-detail button:not(.btn-primary):not(.btn-danger)` must also skip `.page-tab` and the
  history rows. View mode shows the six abilities in one row (three per row at 820 px) and combat numbers as tiles.
  `.edit-actions` is `position: sticky; bottom: 0` with a solid background.
- [ ] **Step 5: Build (0 warnings), commit** `feat(ui): hero page with the sheet first`.

### Task 4: Chat

**Files:** Modify `CompanionUI/Pages/Chat.razor`, `wwwroot/app.js`, `wwwroot/app.css`.

- [ ] **Step 1: app.js.** Add `window.scrollToLastAnswer = (elementId)`: sets the container's `scrollTop` so the last
  `.message.assistant` inside it starts at the container's top edge (use bounding rectangles, not `offsetTop`).
- [ ] **Step 2: Chat.razor.** A field `_showAnswer`, set when `SendAsync` returned true, makes the next
  `OnAfterRenderAsync` call `scrollToLastAnswer` instead of `scrollToBottom`; same `JSDisconnectedException` handling.
  Opening the page still goes to the bottom; sending still shows the player's message at the bottom.
- [ ] **Step 3: CSS.** Below 820 px `.input-row` wraps: the textarea takes a full line (`flex: 1 1 100%`), the web
  search toggle, Send and Clear share the next line.
- [ ] **Step 4: Build (0 warnings), commit** `fix(chat): show new answers from the top, message box fits a phone`.

### Task 5: Finish (controller)

- [ ] **Step 1:** Build, full test suite, `dotnet format --verify-no-changes --include` the touched `.cs` files.
- [ ] **Step 2:** Final review of the whole change on the top model; fix what it finds.
- [ ] **Step 3:** Rebuild the app. With a sample campaign and heroes, check every page at 1280 and 390 px, including the
  Review Focus lines; then delete the sample. The chat scroll check uses a real question only with the owner's go-ahead.
