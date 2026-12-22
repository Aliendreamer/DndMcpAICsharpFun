# Proposal

## Why

A DM has nowhere to keep a campaign's maps or to put one in front of the players. The app stores no pictures at all today. This is part 2 of
the campaign redesign (roadmap 18), after History and private notes.

## What Changes

- **Maps page** `/campaigns/{id}/maps`, opened from a "Maps" button beside "Run session". The Owner and Co-DMs upload pictures, rename and
  delete them, and decide per map whether players see it ("Players") and whether it lies on the table ("On table").
- **Generating a map**: the DM describes it and picks type, place, light and shape. A small image model on the same machine draws it. The
  DM keeps it, tries again or discards it. This is optional: without the image server the page only offers uploading.
- **Game table**: the main area gets two tabs, Fight and Map. Everyone sees the one map that is on the table, and the DM can change it there.
- Players and viewers see the maps shown to players, and never the others.
- Pictures are kept in SeaweedFS, not in the database. In devinfra SeaweedFS starts for this app too, not only with Langfuse.
- While a map is drawn the chat model leaves the graphics card and chat answers wait. The page says so before the DM presses Create.

Out of scope: tokens, fog of war and drawing on a map; a grid laid over the picture; an outside image service; maps in chat or MCP
tools; any other change to the fight area, which gets its own redesign later.

## Capabilities

### New Capabilities

- `campaign-maps`: keeping, showing and hiding a campaign's maps, and the map on the table.
- `map-generation`: drawing a map from a description on the local graphics card.

### Modified Capabilities

- `game-table-page`: the main area holds the fight and the map in tabs.

## Impact

- New: `Features/Maps/`, `CompanionUI/Pages/Campaigns/CampaignMaps.razor`, a table `CampaignMaps` with row-level security, one image
  route (`.http` and Insomnia files too), two config sections, packages `AWSSDK.S3` and `SkiaSharp`.
- Changed: `CampaignTable.razor`, the campaign page's header and its "public" sentence, the Ollama HTTP clients.
- devinfra (`~/projects/scriptsRepo`, a separate repository): SeaweedFS in the `dnd` profile, a `dnd-maps` bucket with its own key, and
  a new `image` profile with ComfyUI.
- Trying and using the image model needs the graphics card and a one-time model download of several GB.
