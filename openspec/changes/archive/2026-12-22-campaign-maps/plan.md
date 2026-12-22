# Campaign Maps Implementation Plan (task groups 1 to 3)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development to implement this plan
> task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** a DM uploads maps, shows them to players and puts one on the Game table. Generating (groups 4 and 5) is planned after the owner has
judged sample maps.

**Architecture:** rows in Postgres under row-level security, WebP pictures in SeaweedFS behind `IMapImageStore`. `MapService` orders the two
writes. One route serves pictures after reading the row as the user. Two pages use the service.

**Tech Stack:** .NET 11, Blazor Server, EF Core + Npgsql, AWSSDK.S3, SkiaSharp, xunit v3, AwesomeAssertions, bUnit, Testcontainers.

**Spec:** `openspec/changes/campaign-maps/` (proposal.md, design.md, specs/)

## Global Constraints

- Work on `main`; stage files by name; commit messages end with
  `Co-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>`. Never push, never `git stash`. Never stage `.serena/project.yml`,
  `.claude/loop.md`, `.claude/output-styles`, `.claude/launch.json` or anything under `Config/` (the coordinator does the settings).
- Read and edit C#, Razor, CSS and Markdown with Serena tools (`replace_content` in literal mode, `replace_symbol_body`, `create_text_file`); no
  sed or python on them. Check `git diff` before each commit.
- `dotnet build` and `dotnet test` need the sandbox off; Docker must be running. Warnings are errors. Package versions go in
  `Directory.Packages.props` only.
- Database tests run as `dnd_app` through `TestDb`, so row-level security applies.
- Never bytes in the database. Never log a map's name or a key of the store.
- Campaign writes go through `CampaignWriter`, buttons that save through `UiAction` with `ActionMessage`.
- Limits, exact: 10 MB (10 × 1024 × 1024 bytes), 12,000 px a side, 40,000,000 pixels, name 120 characters, 100 maps per campaign, 24 per page,
  thumbnail 480 px on its longer side.

## Review Focus

- A player asks for a hidden map's picture they saw before (browser sends `If-None-Match`) → 404, not 304 (task 3).
- The row is refused after the pictures were stored → no picture is left (task 3).
- Two DMs put different maps on the table at once → one map, no error page (task 2).
- A picture that claims a small size but unpacks huge, or is cut off in the middle → a sentence, no crash (task 1).
- A new map on the table while someone types in the fight → the text and the open tab stay (task 5).

---

### Task 0: devinfra and settings (coordinator)

- [ ] SeaweedFS and its init job in profiles `dnd` and `llmtrace`; second identity `dnd` limited to `dnd-maps`; init creates both buckets; `test-profiles.sh`, README.
- [ ] `MapStorage` in `Config/appsettings.json` (empty) and `appsettings.Development.json` (values).

### Task 1: Pictures

**Files:**

- Create: `Features/Maps/MapImages.cs`, `Features/Maps/IMapImageStore.cs`, `Features/Maps/S3MapImageStore.cs`, `Features/Maps/MapStorageOptions.cs`,
  `Extensions/MapExtensions.cs` (`AddDndMaps(this IServiceCollection, IConfiguration)`, called from `Program.cs`)
- Modify: `Directory.Packages.props`, `DndMcpAICsharpFun.csproj` (`AWSSDK.S3`, `SkiaSharp`, `SkiaSharp.NativeAssets.Linux.NoDependencies`)
- Test: `DndMcpAICsharpFun.Tests/Maps/MapImagesTests.cs`, `S3MapImageStoreTests.cs`

**Interfaces — produces** (namespace `DndMcpAICsharpFun.Features.Maps`):

```csharp
public sealed record MapPicture(byte[] Full, byte[] Thumb, int Width, int Height);      // both WebP
public sealed record PictureRefused(string Reason);
public readonly union PictureResult(MapPicture, PictureRefused);
public sealed class MapImages                                                            // singleton, decodes one at a time
{
    public const int MaxBytes = 10 * 1024 * 1024; public const int MaxSide = 12_000; public const int MaxPixels = 40_000_000; public const int ThumbSide = 480;
    public const string NotAPicture = "That file is not a PNG, JPEG or WebP picture.";
    public const string TooManyBytes = "Keep the picture to 10 MB.";
    public const string TooManyPixels = "That picture is too large. Keep it to 12,000 pixels a side and 40 megapixels.";
    public Task<PictureResult> ReadAsync(byte[] file, CancellationToken ct);
}
public enum MapImageSize { Full, Thumb }
public readonly record struct MapImageRef(long CampaignId, Guid ImageKey);
public sealed record StoredMapImage(MapImageRef Ref, DateTimeOffset StoredAt);
public sealed class MapStoreUnavailableException : Exception;
public interface IMapImageStore
{
    bool IsConfigured { get; }
    Task SaveAsync(MapImageRef image, MapPicture picture, CancellationToken ct);
    Task<Stream?> OpenAsync(MapImageRef image, MapImageSize size, CancellationToken ct); // null: not there
    Task DeleteAsync(MapImageRef image, CancellationToken ct);                            // both sizes; not there is fine
    IAsyncEnumerable<StoredMapImage> ListAsync(CancellationToken ct);                      // one per map; unknown names are skipped
}
public sealed class MapStorageOptions { public string ServiceUrl, Bucket, AccessKey, SecretKey; }  // section "MapStorage", all default ""
```

- [ ] **Step 1: failing tests for `MapImages`.** Make the inputs in the test with SkiaSharp. PNG, JPEG and WebP in → `Full` and `Thumb` start with `RIFF`…`WEBP`;
  width and height kept; thumbnail's longer side 480, and a 200×100 picture is not enlarged. A text file, a GIF, an empty file and a PNG cut in half →
  `NotAPicture`. 10 MB + 1 byte → `TooManyBytes`. A PNG header saying 12,001×10 and one saying 9,000×9,000 → `TooManyPixels` without decoding. A JPEG with an
  EXIF segment holding `GPSLatitude` → the bytes of neither output contain `Exif`. A JPEG with EXIF orientation 6 → comes out turned upright. A
  transparent PNG stays transparent.
- [ ] **Step 2: run them, see them fail; implement; see them pass.** `SKCodec` reads format and size before any pixel is decoded; WebP quality 90
  for full, 80 for the thumbnail; a `SemaphoreSlim(1)` around decoding; the work runs in `Task.Run`.
- [ ] **Step 3: failing tests for `S3MapImageStore`** against a `chrislusf/seaweedfs:4.58` Testcontainer with an S3 config of its own: save then open both sizes;
  open a missing one → null; delete twice; list gives one entry per map with its time and skips an object named `other.txt`; a closed port →
  `MapStoreUnavailableException`; empty options → `IsConfigured` false.
- [ ] **Step 4: implement.** Names `{campaignId}/{imageKey:N}/full.webp` and `/thumb.webp`; path-style; region `us-east-1`; checksums only when required;
  connect and request limited to 10 s, one retry. Every connection, timeout or server error becomes `MapStoreUnavailableException`.
- [ ] **Step 5: commit** `feat(maps): read, clean and store map pictures`.

### Task 2: Table, rules and repository

**Files:**

- Create: `Domain/CampaignMap.cs`, `Domain/MapSource.cs`, `Features/Maps/MapRepository.cs`, a migration `CampaignMaps`
- Modify: `Infrastructure/Persistence/AppDbContext.cs`, `Features/Live/CampaignPart.cs` (add `Maps` last), `Features/Campaigns/Access/CampaignPermissions.cs`
- Test: `DndMcpAICsharpFun.Tests/Maps/MapRepositoryTests.cs`, `Persistence/RlsPolicyMatrixTests.cs`, `Live/` announcer wiring test

**Interfaces — produces:**

```csharp
public enum MapSource { Uploaded, Generated }                                             // stored as text
public sealed class CampaignMap { long Id, CampaignId; string Name; Guid ImageKey; long Bytes; int Width, Height; MapSource Source;
    bool ShownToPlayers, OnTable; long? CreatedByUserId; DateTime CreatedAt, UpdatedAt; }
// CampaignPermissions
public static bool CanReadMap(CampaignViewer v, bool shown);                              // DM every map; any other role or admin only shown ones
public static bool CanWriteMaps(CampaignViewer v, bool archived);
// MapRepository(IDbContextFactory<AppDbContext>, TimeProvider, ILiveAnnouncer? live = null)
public const int PageSize = 24, NameMax = 120, MaxPerCampaign = 100;
public const string NameMissing = "Give the map a name.", NameTooLong = "Keep the name to 120 characters.", TooMany = "A campaign holds at most 100 maps. Delete one first.";
public static string? ValidateName(string name);
public Task<MapPage> ListPageAsync(long campaignId, long? beforeId, CancellationToken ct);   // record MapPage(IReadOnlyList<CampaignMap> Maps, bool HasOlder); newest id first
public Task<CampaignMap?> GetAsync(long campaignId, long mapId, CancellationToken ct);
public Task<CampaignMap?> OnTableAsync(long campaignId, CancellationToken ct);
public Task<bool> HasRoomAsync(long campaignId, CancellationToken ct);
public Task<AddMapResult> AddAsync(long userId, NewMap map, CancellationToken ct);            // record NewMap(long CampaignId, string Name, Guid ImageKey, long Bytes, int Width, int Height, MapSource Source)
public readonly union AddMapResult(CampaignMap, MapRefused);                               // record MapRefused(string? Reason); null reason: not allowed
public Task<bool> RenameAsync(long campaignId, long mapId, string name, CancellationToken ct);
public Task<bool> SetShownAsync(long campaignId, long mapId, bool shown, CancellationToken ct);  // false also clears OnTable
public Task<bool> SetOnTableAsync(long campaignId, long mapId, bool onTable, CancellationToken ct); // true also sets ShownToPlayers and clears the old one
public Task<Guid?> DeleteAsync(long campaignId, long mapId, CancellationToken ct);           // the picture's key, null when nothing was deleted
public Task<IReadOnlySet<Guid>> AllImageKeysAsync(CancellationToken ct);                    // for the cleanup, in system mode
```

- [ ] **Step 1: failing tests.** The matrix gets maps: read shown, read hidden, insert, update, delete for Owner, Co-DM, Player, Viewer, public visitor,
  stranger, admin, live and archived, each compared with `CampaignPermissions`. Repository: add and list newest first over two pages; 101st → `TooMany`;
  rename; show; hide takes it off the table; on table shows it and clears the old one; two `SetOnTableAsync` for different maps started together → both
  return, exactly one row `OnTable`; two adds at 99 maps → one is refused; a map id of another campaign → false; each write announces `(campaignId, Maps, null)`
  once and a refused one nothing; deleting the creator keeps the map; deleting the campaign removes its maps; the read-only session → `LookOnlyException`.
- [ ] **Step 2: see them fail; implement; see them pass.** Migration follows `CampaignHistoryAndPrivateNotes` (REVOKE, GRANT, sequence, ENABLE and FORCE, four policies).
  Select: `{Sys} OR app_campaign_role("CampaignId") IN ('Owner','CoDm') OR ("ShownToPlayers" AND (app_is_admin() OR app_campaign_role("CampaignId") IS NOT NULL))`.
  Partial unique index `IX_CampaignMaps_OnTable` on `"CampaignId" WHERE "OnTable"`; checks for the name length and `NOT "OnTable" OR "ShownToPlayers"`. `AddAsync` and
  `SetOnTableAsync` take `pg_advisory_xact_lock(7003, campaignId)` in `RunInTransactionAsync`.
- [ ] **Step 3: commit** `feat(maps): map rows with row-level security`.

### Task 3: Service, route and cleanup

**Files:**

- Create: `Features/Maps/MapService.cs`, `MapEndpoints.cs`, `MapImageCleanupWorker.cs`
- Modify: `Extensions/MapExtensions.cs`, `Extensions/RateLimitExtensions.cs` (policy `mapImages`, `RateLimit:MapImagesPerMinute`, default 240), `Program.cs`,
  `DndMcpAICsharpFun.http`, `dnd-mcp-api.insomnia.json`
- Test: `DndMcpAICsharpFun.Tests/Maps/MapServiceTests.cs`, `MapEndpointsTests.cs`, `MapImageCleanupWorkerTests.cs`

**Interfaces — produces:**

```csharp
public interface IMapService   // the pages use this; MapService implements it
{
    bool StorageConfigured { get; }
    Task<string?> UploadAsync(long userId, long campaignId, string name, byte[] file, CancellationToken ct); // null: saved, else the sentence to show
    Task<string?> KeepAsync(long userId, long campaignId, string name, MapPicture picture, CancellationToken ct); // Source = Generated; same path
    Task<bool> DeleteAsync(long campaignId, long mapId, CancellationToken ct);
}
public const string NotAllowed = "You can't change this campaign's maps.";
public const string StoreDown = "Maps are not available right now. Try again later.";
// GET /campaigns/{campaignId:long}/maps/{mapId:long}/image?size=full|thumb   (size default full; anything else 404)
public static string MapEndpoints.ImageUrl(long campaignId, long mapId, MapImageSize size);
```

- [ ] **Step 1: failing tests for the service** with a fake store that records calls. Order for an upload: name, look-only session (`LookOnlyException`), role and archived
  (`CampaignAccess` + `CanWriteMaps`), room, picture, store, row; the first six stop before the store is touched. Row refused or an exception from the row →
  the pictures are deleted, also when the caller cancelled. Store down → `StoreDown`, no row. Delete: row first, then pictures; a store error there is logged
  without names and the answer is still true.
- [ ] **Step 2: failing tests for the route** (pattern: `BookPagesEndpointsTests`, with the real database): 200 with `image/webp`, `nosniff`, `Cache-Control: private, no-cache` and an ETag; the
  same ETag back → 304; hidden for a player → 404 with and without `If-None-Match`; map of another campaign → 404; store down → 503; signed out → no picture.
- [ ] **Step 3: failing tests for the cleanup**: an object of eight days without a row goes; one of six days stays; one with a row stays; reading rows or
  listing fails → nothing is deleted and the worker goes on the next day. Pattern: `UserPurgeWorker`; first run after ten minutes; list first, then read
  the rows in `EnterSystemMode`; not configured → does nothing.
- [ ] **Step 4: implement, see all pass, commit** `feat(maps): upload, picture route and daily cleanup`.

### Task 4: Maps page

**Files:**

- Create: `CompanionUI/Pages/Campaigns/CampaignMaps.razor`, `CompanionUI/Pages/Campaigns/CampaignMapsModel.cs`
- Modify: `CampaignDetail.razor` ("Maps" link beside "Run session"), `CampaignDetailModel.cs` (`PublicShows = "party, history and the maps shown to players"`),
  `CompanionUI/Live/LiveReloadPlans.cs` (`MapsPagePlan(bool Access, bool Maps)`), the page CSS in `wwwroot/`
- Test: `DndMcpAICsharpFun.Tests/Components/CampaignMapsPageTests.cs`, the plan's test beside the existing ones

- [ ] **Step 1: failing component tests.** Owner: upload form (name, file), two boxes, Rename, Delete with a question. Player, viewer, public visitor, admin: only pictures and
  names, and "The DM has not shown a map yet." when empty. Archived: pictures, no controls, the archived line. Storage not configured: a line, no upload.
  A refused upload shows the sentence and keeps the name. The name field is empty and a file is picked → the file's name without its ending is
  filled in. Two presses on Upload → one upload. Ticking two boxes quickly → both saved in order. A live change reads the list again and keeps the
  typed name, an open rename and the open large picture; the large picture closes when its map is gone. Losing access leaves the page as on `CampaignTable`.
- [ ] **Step 2: implement.** Route `/campaigns/{Id:long}/maps`, `ViewAwareComponent`, `LookOnlyBar`, `SignedOutGuard`, `LiveUpdates`, breadcrumbs as on the table page. A list of cards with
  `@key`, thumbnails with `loading="lazy"` and the name as `alt`; "Show older" after 24. The large picture is a dialog that closes with Escape and gives the
  focus back. The boxes are never locked by another save; they wait their turn.
- [ ] **Step 3: layout.** The page fits one screen at 1280×800 and 390×844; only the list scrolls.
- [ ] **Step 4: commit** `feat(maps): the campaign's Maps page`.

### Task 5: Game table

**Files:**

- Create: `CompanionUI/Components/TableMapPanel.razor`
- Modify: `CampaignTable.razor`, `CampaignTableModel` (in `CampaignDetailModel.cs`), `PageTabs.razor` (optional `Marked` tab names, shown as a dot with the hidden text "new"),
  `LiveReloadPlans.cs` (`TablePlan` gets `bool Map = false`; true for `Maps`, `Members`, `Settings` and a catch-up), CSS
- Test: `Components/TableMapPanelTests.cs`, the existing Game table and plan tests

**Decisions:**

- Two states: the main tab (`Fight` or `Map`) and the side tab. Wide: tabs `Fight | Map` above the main area; the side row hides its Fight and Map buttons. Narrow: the side
  row is the only one: Fight, Map, Dice, Encounter, Log. Pressing Fight or Map anywhere sets the main tab; pressing a tool never does.
- Both panels stay on the page and CSS hides one, so nothing typed is lost.
- An archived campaign has no Fight tab: its main area holds the Map only, and its first open tab stays Log.
- The mark appears when the map on the table changes to another map while Map is not the open main tab, and goes when Map is opened. Not on first load.

- [ ] **Step 1: failing tests.** Fight is open first for each role; the panel shows the map on the table, else "No map is on the table."; "Full size" and "Fit" switch; the
  DM has a strip of the campaign's maps with "On table" boxes and a link to the Maps page, other roles have none; a live `Maps` change swaps the picture, sets
  the mark, keeps the open tab and a number typed in the fight; the DM's own change sets no mark while Map is open; a map taken off shows the empty line.
- [ ] **Step 2: implement; run all Game table, fight and live tests.**
- [ ] **Step 3: commit** `feat(maps): Fight and Map tabs on the Game table`.

### Task 6: Check (coordinator)

- [ ] Full test suite, JS tests, build without warnings, `CLAUDE.md` (maps, storage), `pnpm lint:md`.
- [ ] Rebuild the app; in the browser as DM and as a player: upload, show, hide, on table, delete; screenshots at 1280 and 390 px; app log without errors.
- [ ] Tick groups 1 to 3 in `tasks.md`; the change stays open for groups 4 and 5.
