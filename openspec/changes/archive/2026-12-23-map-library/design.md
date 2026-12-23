# Design

## Decisions

1. **Two tables.** `Maps` (owner, name, picture key, size, source, dates) and `CampaignMaps` as a link (campaign, map, `ShownToPlayers`,
   `OnTable`, who added it, when), unique per campaign and map. The checks "on the table means shown" and "one map on the table" stay on
   the link.
   - *Instead of copies, as encounters do:* a copy protects a prepared fight from later edits. A picture has nothing to edit but its name, and
     copies would double the storage.
2. **Who reads what (row-level security).**
   - `Maps`: the owner reads and writes. Others read a map only through a link they may read, answered by a checked function
     (`app_can_read_map`), which avoids policies that call each other. Which campaigns use a map is answered to its owner by a checked function
     (`app_my_map_usage`), also for a campaign whose link they can no longer read.
   - `CampaignMaps`: read as today (Owner and Co-DMs all, everyone else, admins included, only shown ones). Added by the Owner or a Co-DM
     of a live campaign, and only for a map they own. Changed and removed by any Owner or Co-DM of a live campaign.
3. **Pictures** are stored under the owner's id. `/maps/{id}/image` serves the owner, `/campaigns/{id}/maps/{mapId}/image` everyone who may read
   the link. Both read the row as the user first, as today.
4. **Leaving.** `app_release_member_core` (leaving, being removed, becoming a Viewer) already gives heroes and Bastions back; it also deletes the
   links to that person's maps. A Co-DM who becomes a Player keeps their maps in the campaign. As for heroes, nothing moves in an archived campaign.
5. **Deleted campaign:** its links go, the maps stay in the library. **Purged account:** its maps go, and the cleanup removes the pictures.
6. **Limits:** 200 maps in a library, 100 in a campaign, both checked under a lock.
7. **Live updates:** adding, removing and switching announce `Maps` for the campaign. Renaming or deleting in the library announces it for
   every campaign that uses the map.
8. **Drawing** moves with its panel and draft card to the library page. Any signed-in user can draw into their own library; still one drawing at a
   time in the whole app. The Maps tab no longer has to stay alive behind other tabs.
9. **Migration.** It stops with a clear error if `CampaignMaps` holds rows, because their pictures lie under the old path.

## Risks

- Every user can now store pictures: at most 200 maps of 10 MB each.
- A player who is shown a map can still save the picture from the browser, as today.
