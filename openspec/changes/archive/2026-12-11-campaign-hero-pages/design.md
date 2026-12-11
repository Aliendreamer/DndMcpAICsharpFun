# Design: campaign and hero pages

## Context

The owner approved the direction on 2026-12-11: our theme and sidebar, party first on the campaign page, sheet first on
the hero page, everything else in tabs. Items marked **(call)** are Claude's proposals, not yet confirmed.

## Goals / Non-Goals

**Goals:** what is needed most is at the top; list cards look like one app; pages work at 1280 and 390 px wide.

**Non-goals:** new features, new colours, the game table, Scratchpad and Review (the next pieces of part 3).

## Approaches

1. **Tabs on each page (picked by the owner).** Short pages, nothing removed. Costs one click to reach settings.
2. **One long page in a better order.** No clicks, but still a long scroll on a phone.
3. **Separate pages per topic.** Linkable, but more page loads and more menu to learn.

## Decisions

- **One tab component**, `PageTabs`, used by both pages. The open tab is held by the page, not the address, so a reload
  returns to the first tab **(call)**. Each tab is a real button, reachable by keyboard.
- **Campaign page:** header with name, description, "setting · rules year" and "Run session". Tabs: Party, Notes,
  Settings & books. The "no rulebooks selected" warning stays under the header, so it is seen on every tab **(call)**.
- **Hero page:** header with name, class line and Edit. Tabs: Sheet, Level up, Build review, History. Edit mode hides
  the tabs, so a half-edited sheet cannot be left by accident, and keeps Save and Cancel in view **(call)**.
- **Opening an old version** in History switches to the Sheet tab, with a notice and "Back to current" at the top.
- **Saving a hero clears** the level-up plan and the build review, because both describe the older sheet **(call)**.
- **Lists:** campaign and hero cards are links. A hero card shows name, class line, HP, AC and campaign. "New campaign"
  sits beside the title, and the create form folds its book list away **(call)**.
- **Class line:** one helper, for example `Rogue 3 / Fighter 1 (Champion)`, or `No class yet`.
- **Chat:** the view moves to the *start* of a new answer, so a long one is read from its top **(call)**.

## Risks

- The page tests do not render pages, so the layout is checked in a browser at 1280 and 390 px, with a sample campaign
  that is deleted afterwards.
- The hero page styles every plain button alike; tab buttons must opt out of that rule.
