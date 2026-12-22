# Map Library Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development to implement this plan
> task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** every user keeps maps in an own library (`/maps`); a campaign links them, with "Visible" and "On table" per campaign.

**Architecture:** `Maps` holds the maps, `CampaignMaps` becomes a link table. `MapLibraryRepository` + `MapService` serve the library,
`MapRepository` the links. Both are under row-level security; checked functions connect them.

**Tech Stack:** .NET 11, Blazor Server, EF Core + Npgsql, xunit v3, AwesomeAssertions, bUnit, Testcontainers.

**Spec:** `openspec/changes/map-library/` (proposal.md, design.md, specs/)

## Global Constraints

- Limits, exact: 200 maps per user, 100 per campaign, name 120 characters, 24 per page. Upload limits stay as they are.
- Never log a map's name, picture key or description. Never bytes in the database.
- Campaign writes through `CampaignWriter`, announced once after the commit as `CampaignPart.Maps`; buttons that save through `UiAction` with
  `ActionMessage`. A tick is never ignored: it waits its turn.
- Pages fit one screen; only inner lists scroll.

## Review Focus

- A Co-DM links a map id of another user by a crafted call → refused by the database (task 1).
- A map is hidden in campaign A and visible in B, and a player is in A only → no list entry, no picture (task 1).
- A map is deleted while it lies on a table → the open Game table empties, and players' addresses answer 404 (task 1, task 2).
- The same map is added twice at once by two tabs → one link, no error page (task 1).
- The library is full while a drawn picture waits for Keep → a sentence, the picture stays (task 2).

---

### Task 1: Data, services, routes, and the pages moved over

**Files:**

- Create: `Domain/LibraryMap.cs`, `Features/Maps/MapLibraryRepository.cs`, a migration `MapLibrary`, `CompanionUI/Pages/MapLibrary.razor`
- Modify: `Domain/CampaignMap.cs`, `Infrastructure/Persistence/AppDbContext.cs`, everything in `Features/Maps/`, `Extensions/MapExtensions.cs`,
  `Features/Auth/Admin/UserPurgeService.cs`, `CampaignPermissions.cs` (comments), `MapsTab.razor`, `CampaignMapsModel.cs`, `TableMapPanel.razor`,
  `DndMcpAICsharpFun.http`, `dnd-mcp-api.insomnia.json`, and the tests under `Maps/`, `Components/`, `Persistence/`

**Interfaces (produces):**

```csharp
public sealed class LibraryMap // table "Maps", DbSet LibraryMaps
{ long Id; long UserId; string Name; Guid ImageKey; long Bytes; int Width; int Height; MapSource Source; DateTime CreatedAt; DateTime UpdatedAt; }
public sealed class CampaignMap // the link
{ long Id; long CampaignId; long MapId; bool ShownToPlayers; bool OnTable; long? AddedByUserId; DateTime AddedAt; DateTime UpdatedAt; }

public sealed record MapUse(long CampaignId, string CampaignName);
public sealed record LibraryMapView(long Id, string Name, IReadOnlyList<MapUse> UsedIn);
public sealed record LibraryPage(IReadOnlyList<LibraryMapView> Maps, bool HasOlder);

public sealed class MapLibraryRepository
{
    public const int MaxPerUser = 200;
    Task<LibraryPage> ListPageAsync(long userId, long? beforeId, CancellationToken ct);   // newest first
    Task<LibraryMap?> GetAsync(long userId, long mapId, CancellationToken ct);            // only the user's own
    Task<bool> HasRoomAsync(long userId, CancellationToken ct);
    Task<AddMapResult> AddAsync(long userId, NewMap map, CancellationToken ct);           // NewMap loses CampaignId
    Task<bool> RenameAsync(long userId, long mapId, string name, CancellationToken ct);
    Task<Guid?> DeleteAsync(long userId, long mapId, CancellationToken ct);
    // AllImageKeysAsync, ImageKeyInUseAsync, ValidateName and the name texts move here from MapRepository
}

public sealed class CampaignMapView { long LinkId; long MapId; string Name; Guid ImageKey; long OwnerUserId; bool ShownToPlayers; bool OnTable; }
public enum LinkMapResult { Added, AlreadyThere, Full, Refused }
public sealed class MapRepository // the links; every mapId is the library map's id
{
    Task<MapPage> ListPageAsync(long campaignId, long? beforeLinkId, CancellationToken ct);
    Task<CampaignMapView?> GetAsync(long campaignId, long mapId, CancellationToken ct);
    Task<CampaignMapView?> OnTableAsync(long campaignId, CancellationToken ct);
    Task<IReadOnlySet<long>> LinkedMapIdsAsync(long campaignId, CancellationToken ct);
    Task<LinkMapResult> LinkAsync(long userId, long campaignId, long mapId, CancellationToken ct);
    Task<bool> UnlinkAsync(long campaignId, long mapId, CancellationToken ct);
    // SetShownAsync, SetOnTableAsync as before
}

public interface IMapService
{ bool StorageConfigured; UploadAsync(userId, name, file, ct); KeepAsync(userId, name, picture, ct); DeleteAsync(userId, mapId, ct); WhyNotAddAsync(userId, ct); }
IMapGenerator.DrawAsync(long userId, MapRequest request, CancellationToken ct);
MapEndpoints.LibraryImageUrl(long mapId, MapImageSize size); // "/maps/{id}/image?size=…"
```

**Database (migration, hand-written policies in the style of `20261222082809_CampaignMaps`):**

- `Up` first raises an exception when `CampaignMaps` holds a row, then drops that table and creates both tables.
- `Maps`: `UserId` → `Users` cascade, `ImageKey` unique, name check 1 to 120, index (`UserId`, `Id`). Select: `UserId = app_user_id() OR
  app_can_read_map("Id")`; insert, update, delete: `UserId = app_user_id()`. `UPDATE` is granted on `Name` and `UpdatedAt` only.
- `CampaignMaps`: `CampaignId` cascade, `MapId` cascade, `AddedByUserId` set null, unique (`CampaignId`, `MapId`), the filtered unique index and the
  check for "on table" as before, index (`CampaignId`, `Id`). Select, update and delete as before; insert also needs `AddedByUserId = app_user_id() AND
  app_owns_map("MapId")`. `UPDATE` is granted on `ShownToPlayers`, `OnTable`, `UpdatedAt` only.
- `SECURITY DEFINER` functions with `SET search_path = public, pg_temp`, revoked from PUBLIC, granted to `dnd_app`: `app_owns_map(bigint)`,
  `app_can_read_map(bigint)` (a link the caller may read by the select rule of `CampaignMaps`), `app_my_map_usage()` → (map id, campaign id, campaign
  name) for the caller's own maps.
- `CREATE OR REPLACE app_release_member_core`: the current body plus the delete of the campaign's links to maps whose `UserId` is `uid`. `Down`
  restores the old body.

**Steps:**

- [ ] Tests first, one file at a time, each seen failing: policy matrix for `Maps` and for the links (owner of the map, Co-DM, player, viewer, public
  reader, admin, stranger; live and archived); the five Review Focus lines marked task 1; leaving, removal and Viewer drop the links while Player keeps
  them; purge removes the maps; rename and delete announce once per campaign that uses the map, and nothing when refused; limits under two calls at once.
- [ ] Entities, context, migration, repositories, service (lock 7004 per user, 7003 per campaign as before), store path `{userId}/{key}/…`
  (`MapImageRef.UserId`), cleanup worker, generator, both routes with the same headers and rate limit, `.http` and Insomnia.
- [ ] `UserPurgeService`: `LibraryMap` is covered (deleted by user id) and announced to the campaigns that used its maps, as its other deletes are.
- [ ] Pages, moved without new design: `/maps` gets the prompt, draft card, upload, rename, delete and the large view from `MapsTab.razor`; it has
  `[Authorize]`, `SignedOutGuard`, `LookOnlyBar`. `MapsTab.razor` keeps the list, "Visible" (was "Players"), "On table", the large view, and gets
  "Remove" with a confirm. `CampaignDetail.razor` renders the tab like the others (no more hidden tab, `_mapsOpened` goes).
- [ ] The existing component tests follow their page: `CampaignMapsDrawingTests` and the upload, rename and delete tests become `MapLibraryPageTests`
  and `MapLibraryDrawingTests`; the rest stays as `MapsTabTests`. No test is dropped without a line in the report saying why.

### Task 2: The pages as designed

**Files:**

- Modify: `CompanionUI/Pages/MapLibrary.razor`, `MapsTab.razor`, `CampaignMapsModel.cs`, `TableMapPanel.razor`, `CompanionUI/Layout/MainLayout.razor`,
  `CompanionUI/Components/Icon.razor`, `wwwroot/app.css`, `README.md`, `CLAUDE.md`
- Create: `CompanionUI/Components/MapPicker.razor`
- Test: `MapLibraryPageTests`, `MapsTabTests`, `CampaignPageTests`

**Interfaces (consumes):** task 1's repositories. **Produces:** `MapPicker` with `CampaignId`, `UserId`, `EventCallback OnAdded`, `EventCallback OnClose`.

**Steps:**

- [ ] Sidebar: "Maps" (`/maps`) after "Bastions", icon `map-pin` from Lucide.
- [ ] Library card: picture, name, "Used in: A, B" (or "Not in a campaign yet"), Rename, Delete. The confirm of a used map reads "Delete this map for
  good? It also leaves: A, B."
- [ ] Maps tab for those who may write: "+ Add map" opens `MapPicker` in place of the list: the user's library as cards, maps already in the campaign
  marked "Added" without a button, "Show older", "Done". Each "Add" goes through `UiAction`. An empty library says "Your library is empty." with a link
  to `/maps`. The picker closes when the role is lost.
- [ ] Texts for results: full "A campaign holds at most 100 maps. Remove one first."; refused as the other map changes.
- [ ] Game table: the strip and "All maps" link work over the links; texts say "Visible".
- [ ] Component tests: add, add twice, full, lost role while the picker is open, live change while the picker is open (it stays), delete warning names the
  campaigns, viewer sees no buttons.
- [ ] README and CLAUDE.md sections on maps.

### Task 3: Finish (coordinator)

- [ ] Review of both diffs, full suite in parallel parts, app rebuilt, browser check with temporary data at 1280 and 390 px as DM and (view as) viewer.
- [ ] `tasks.md` ticked, change archived.
