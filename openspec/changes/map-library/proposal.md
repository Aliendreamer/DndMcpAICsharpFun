# Proposal

## Why

A map belongs to one campaign today, so a DM who runs two campaigns uploads it twice, and there is no place to prepare maps before a
campaign exists. Heroes and encounters already work the other way: a user keeps them in an own list and brings them into a campaign.

## What Changes

- **Maps in the sidebar** (`/maps`): each user's own library. Drawing, uploading, renaming and deleting maps happens here, and only here.
- **The campaign's Maps tab** shows the maps linked to that campaign. The Owner and Co-DMs add maps from their own library, tick "Visible"
  and "On table" for each, and remove them from the campaign again.
- A map is linked, not copied: one map can be in several campaigns, each with its own "Visible" and "On table". A new name shows everywhere.
- Deleting a map in the library removes it from every campaign, after a question that names them.
- When a member leaves or is removed, the maps they own leave the campaign with them, as their heroes do.

Out of scope: sharing a library with other users, folders and tags, tokens and fog of war.

## Capabilities

### New Capabilities

- `map-library`: a user's own maps and the campaigns that use them.

### Modified Capabilities

- `campaign-maps`: the tab links maps from a library and no longer takes uploads.
- `map-generation`: the prompt is on the library page, and Keep saves to the library.

## Impact

- New: table `Maps`, page `/maps`, a sidebar entry, the route `/maps/{id}/image` (`.http` and Insomnia files too).
- Changed: `CampaignMaps` becomes a link table, `MapRepository`, `MapService`, `MapsTab.razor`, `TableMapPanel.razor`, the picture path in
  the store, the cleanup worker, the database functions for leaving, removing a member and purging a user.
- No map is stored yet (checked 2026-12-23), so no data and no pictures have to move.
