# Design

## Context

See proposal.md for why. The page today:

- `LoadHeroAsync` (first load, a new hero id) and `ReadHeroAsync` (live reload) read almost the same things in two ways. The first
  works out who may edit on its own; the second path uses `HeroPageRules.CanEditHero`, which holds the same rule.
- Late answers are dropped by comparing `_loadedHeroId` after every await and by `LatestRead` tickets.
- `HeroPageRules`, `HeroLiveAccess`, `HeroPagePlan`, `PageLifetime` and `EditNotice` already hold some rules as plain, tested code.
- `CampaignDetailModel` with `ICampaignDetailSource` is the house style for this: a model per page, a source that wraps
  the services, and tests with a fake source.

## Goals / Non-Goals

**Goals:** every decision of the page can be tested without drawing it; one read path; one rule for rights; the same page for the user.

**Non-Goals:** a smaller count of lines for its own sake; new components; changing `LevelUpWizard` or `SpellLoadoutsPanel`; a shared base class for page models.

## Decisions

1. **`HeroPageModel`** in `CompanionUI/Pages/Campaigns`, created by the page once the user is known, as `CampaignDetailModel` is.
   It gets an `IHeroPageSource`, the user id and a log. It has no Blazor types.
2. **`IHeroPageSource`** wraps the 13 services behind what the page needs (read a hero with its side data, save a
   sheet, delete, move, spell text, edit options, recompute, critique, build link). `HeroPageSource` is registered as
   scoped. *Alternative:* the model takes the services itself; rejected, because then its tests need 13 stand-ins.
3. **One read:** `ReadAsync(heroId)` returns the hero, edition, access, old sheets, build status, Bastion links and campaign name, or
   null. First load and live reload both use it. A failed convenience read (Bastion links, move targets) leaves its part empty and is logged.
4. **One rule for rights:** `HeroPageRules.CanEditHero` decides for both paths. `CanSeeSheets` is the hero's owner or
   someone who may prepare sessions, as today.
5. **The model never navigates.** Methods that end in another address return it (`HeroPageStep.Stay` or `GoTo(address,
   forceLoad)`), and the page navigates if `PageLifetime` still allows it. *Alternative:* pass the navigation manager in; rejected,
   because the leaving rules are easier to test as a value.
6. **Late answers** are dropped inside the model, by one ticket per kind of read (hero, spell, review), replacing the
   comparisons spread over the page.
7. **The page keeps** the markup, route and query parameters, the `LiveUpdates` wiring, and the references to
   the wizard and the loadouts panel. The model tells it when to restart or reload them.
8. **Model methods run only from component callbacks**, as the page's do now, because the database user exists only there.
9. **One area per commit:** reading and rights; tabs and old sheets; live updates; spell popup; editor and saving;
   delete, move, build link and review. The page works after each.
10. **Saving buttons:** if `shared-save-action` is built first, the areas moved here use its action object and
    `HeroDetail` leaves that change's list. If not, today's code moves as it is.

## Risks / Trade-offs

- [A large move with no visible result] → build it together with the next change to the hero page, for example the
  manual armour class correction, if the owner chooses it.
- [Live-update timing breaks quietly] → the live rules move with their existing tests first; new model tests cover a
  reload during edit, during save and after leaving the campaign before the page's code is removed.
- [Merging the two read paths changes the order of reads] → access is read before the hero on a live access change, as
  the comment in `OnLiveAsync` explains; a test pins it.

## Migration Plan

No data. Each area is its own commit and can be reverted alone.

## Open Questions

None.
