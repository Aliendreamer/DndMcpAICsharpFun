# Proposal: campaign and hero pages

## Why

On the campaign page the settings and long book lists come before the party and "Run session". On the hero page the
level-up planner and build review come before the character sheet. The owner wants these pages to look good and put
what is needed first (owner, 2026-12-11). This is the first piece of part 3 of the UI redesign.

## What Changes

- **Campaign page:** the party and "Run session" come first. Notes and settings move to their own tabs.
- **Hero page:** the character sheet comes first. Level up, build review and history move to their own tabs.
- **Campaigns and Heroes lists:** cards that match the rest of the app and can be opened with the keyboard.
- **Saving a hero** clears any level-up plan or build review made for the older sheet.
- **Chat:** a new answer scrolls into view by itself, and the message box fits a phone screen.

## Capabilities

### New Capabilities

- `campaign-hero-pages`: layout of the campaign, hero and list pages.

### Modified Capabilities

- `blazor-chat-ui`: new answers scroll into view; the message box fits a phone.

## Impact

- **UI:** `Campaigns.razor`, `CampaignDetail.razor`, `Heroes.razor`, `HeroDetail.razor`, `Chat.razor`, one new tab
  component, `wwwroot/app.css`, `wwwroot/app.js`.
- **Code:** one small helper that writes a hero's class line.
- **Not affected:** the database, HTTP routes, MCP, the AI model, and what any page can do.
