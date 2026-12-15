## Why

Campaigns now have several members, but no campaign page updates by itself: a new note, dice roll, hero or invite shows
up only after a reload. People playing together need to see each other's changes at once. This is part 1 of 3 (live
pages, then the players' live fight view, then rolls that need the DM's OK).

## What Changes

- Open campaign pages reload the part that changed as soon as anyone saves it: members and roles, settings, party,
  notes, log, Bastions and Bastion turns.
- A pending invite shows on the Campaigns page at once, and as a count next to "Campaigns" in the menu on every page.
- Losing access (removed, campaign deleted or made private) closes the open page with a short message.
- Text being typed and unsaved edits are never replaced. The page says that the hero or Bastion changed and offers to
  load the new version.
- Two open trackers of the same campaign (Owner and Co-DM) show the same fight.

Not in this change: players seeing the fight, rolls the DM approves, live admin job progress, live Scratchpad or
practice heroes, several copies of the app, and sign-in for clients that are not Blazor pages.

## Capabilities

### New Capabilities

- `live-campaign-updates`: which pages update live, who receives what, and how unsaved work is protected.

## Impact

- New SignalR hub `/hubs/live` (signed-in users), with one browser script and the SignalR JavaScript client in
  `wwwroot`. Campaign, hero, note, log, combat, member, Bastion and
  user-administration writes announce after a successful save.
- Pages: Campaigns, CampaignDetail, CampaignTable, HeroDetail, BastionDetail, and the menu.
- `DndMcpAICsharpFun.http` and `dnd-mcp-api.insomnia.json` get the hub's negotiate request.
- No new tables, migrations or NuGet packages.
