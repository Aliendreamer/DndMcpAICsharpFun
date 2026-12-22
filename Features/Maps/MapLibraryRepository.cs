using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Maps;

/// <summary>A campaign that uses a library map.</summary>
public sealed record MapUse(long CampaignId, string CampaignName);

public sealed record LibraryMapView(long Id, string Name, IReadOnlyList<MapUse> UsedIn);

/// <summary>One page of a library, newest first; <paramref name="HasOlder"/> says another page follows.</summary>
public sealed record LibraryPage(IReadOnlyList<LibraryMapView> Maps, bool HasOlder);

/// <summary>A map about to be added; its pictures are already in the store under <paramref name="ImageKey"/>.</summary>
public sealed record NewMap(string Name, Guid ImageKey, long Bytes, int Width, int Height, MapSource Source);

/// <summary>The map was not added; a null <paramref name="Reason"/> means the user may not add one there.</summary>
public sealed record MapRefused(string? Reason);

public readonly union AddMapResult(LibraryMap, MapRefused);

/// <summary>
/// The rows of a user's own maps. Row-level security lets others read a map that a campaign shows them, so every query
/// here also asks for the owner. A rename or a deletion is told to every campaign that uses the map.
/// </summary>
public sealed class MapLibraryRepository(
    IDbContextFactory<AppDbContext> dbf, TimeProvider time, ILiveAnnouncer? live = null)
{
    private readonly CampaignWriter _write = new(dbf, live);

    public const int PageSize = 24;
    public const int NameMax = 120;
    public const int MaxPerUser = 200;

    public const string NameMissing = "Give the map a name.";
    public const string NameTooLong = "Keep the name to 120 characters.";
    public const string TooMany = "A library holds at most 200 maps. Delete one first.";

    /// <summary>The sentence telling what to fix, or null when the name is acceptable.</summary>
    public static string? ValidateName(string name)
    {
        var trimmed = name?.Trim() ?? "";
        if (trimmed.Length == 0) return NameMissing;
        return trimmed.Length > NameMax ? NameTooLong : null;
    }

    public async Task<LibraryPage> ListPageAsync(long userId, long? beforeId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var query = db.LibraryMaps.AsNoTracking().Where(m => m.UserId == userId);
        if (beforeId is { } before) query = query.Where(m => m.Id < before);

        var rows = await query.OrderByDescending(m => m.Id).Take(PageSize + 1)
            .Select(m => new { m.Id, m.Name })
            .ToListAsync(ct);
        var used = rows.Count == 0 ? null : (await UsageAsync(db, ct)).ToLookup(u => u.MapId);
        var maps = rows.Take(PageSize)
            .Select(m => new LibraryMapView(
                m.Id, m.Name, used![m.Id].Select(u => new MapUse(u.CampaignId, u.CampaignName)).ToList()))
            .ToList();
        return new LibraryPage(maps, rows.Count > PageSize);
    }

    /// <summary>The user's own map, or null.</summary>
    public async Task<LibraryMap?> GetAsync(long userId, long mapId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await One(db, userId, mapId).AsNoTracking().FirstOrDefaultAsync(ct);
    }

    /// <summary>
    /// Whether another map fits, so a full library is told before its picture is stored. <see cref="AddAsync"/> checks
    /// the limit again under a lock.
    /// </summary>
    public async Task<bool> HasRoomAsync(long userId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.LibraryMaps.CountAsync(m => m.UserId == userId, ct) < MaxPerUser;
    }

    public async Task<AddMapResult> AddAsync(long userId, NewMap map, CancellationToken ct)
    {
        if (ValidateName(map.Name) is { } invalid) return new MapRefused(invalid);
        var result = await _write.RunInTransactionAsync(
            async db =>
            {
                // One at a time per user, until the transaction ends.
                await db.Database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock(7004, {(int)userId})", ct);
                if (await db.LibraryMaps.CountAsync(m => m.UserId == userId, ct) >= MaxPerUser)
                    return Change.Nothing<LibraryMap>();

                var now = time.GetUtcNow().UtcDateTime;
                var row = new LibraryMap
                {
                    UserId = userId,
                    Name = map.Name.Trim(),
                    ImageKey = map.ImageKey,
                    Bytes = map.Bytes,
                    Width = map.Width,
                    Height = map.Height,
                    Source = map.Source,
                    CreatedAt = now,
                    UpdatedAt = now,
                };
                db.LibraryMaps.Add(row);
                await db.SaveChangesAsync(ct);
                return Change.Done(row);
            },
            _ => [], // no campaign uses it yet
            ct);

        return result switch
        {
            Saved<LibraryMap> saved => saved.Value,
            NothingToChange => new MapRefused(TooMany),
            _ => new MapRefused(null),
        };
    }

    public async Task<bool> RenameAsync(long userId, long mapId, string name, CancellationToken ct)
    {
        if (ValidateName(name) is not null) return false;
        var trimmed = name.Trim();
        var now = time.GetUtcNow().UtcDateTime;
        return await _write.RunInTransactionAsync(
            async db =>
            {
                if (await LockOwnAsync(db, userId, mapId, ct) is null) return Change.Rows(0, NoCampaigns);
                var campaigns = await CampaignsUsingAsync(db, mapId, ct);
                return Change.Rows(
                    await One(db, userId, mapId).ExecuteUpdateAsync(
                        s => s.SetProperty(m => m.Name, trimmed).SetProperty(m => m.UpdatedAt, now), ct),
                    campaigns);
            },
            Changed,
            ct) is Saved<IReadOnlyList<long>>;
    }

    /// <summary>
    /// Deletes the map and with it every link to it. The deleted map's picture key (its pictures are the caller's to
    /// remove), or null when nothing was deleted.
    /// </summary>
    public async Task<Guid?> DeleteAsync(long userId, long mapId, CancellationToken ct)
    {
        var result = await _write.RunInTransactionAsync(
            async db =>
            {
                if (await LockOwnAsync(db, userId, mapId, ct) is not { } key)
                    return Change.Rows(0, (Key: Guid.Empty, Campaigns: NoCampaigns));
                // Before the delete: it takes the links with it.
                var campaigns = await CampaignsUsingAsync(db, mapId, ct);
                return Change.Rows(await One(db, userId, mapId).ExecuteDeleteAsync(ct), (Key: key, Campaigns: campaigns));
            },
            deleted => Changed(deleted.Campaigns),
            ct);
        return result is Saved<(Guid Key, IReadOnlyList<long> Campaigns)> saved ? saved.Value.Key : null;
    }

    /// <summary>The picture keys the rows name, for the cleanup of the store. Only in system mode.</summary>
    public async Task<IReadOnlySet<Guid>> AllImageKeysAsync(CancellationToken ct)
    {
        await using var db = await SystemContextAsync(ct);
        return await db.LibraryMaps.AsNoTracking().Select(m => m.ImageKey).ToHashSetAsync(ct);
    }

    /// <summary>Whether a row names this picture key. Only in system mode.</summary>
    public async Task<bool> ImageKeyInUseAsync(Guid key, CancellationToken ct)
    {
        await using var db = await SystemContextAsync(ct);
        return await db.LibraryMaps.AnyAsync(m => m.ImageKey == key, ct);
    }

    /// <summary>
    /// A context that is sure to read every row. Any other session reads only some, and the pictures of the rest would
    /// look unused, so the database is asked on the connection that then reads.
    /// </summary>
    private async Task<AppDbContext> SystemContextAsync(CancellationToken ct)
    {
        var db = await dbf.CreateDbContextAsync(ct);
        try
        {
            await db.Database.OpenConnectionAsync(ct);
            if (!await db.Database.SqlQuery<bool>($"""SELECT app_is_system() AS "Value" """).SingleAsync(ct))
                throw new InvalidOperationException("Map picture keys are read in system mode only.");
            return db;
        }
        catch
        {
            await db.DisposeAsync();
            throw;
        }
    }

    private static IQueryable<LibraryMap> One(AppDbContext db, long userId, long mapId) =>
        db.LibraryMaps.Where(m => m.Id == mapId && m.UserId == userId);

    /// <summary>
    /// Locks the user's own map until the transaction ends, so no campaign links it between the look at who uses it and
    /// the change. The map's picture key, or null when the user may not change it.
    /// </summary>
    private static async Task<Guid?> LockOwnAsync(AppDbContext db, long userId, long mapId, CancellationToken ct) =>
        (await db.Database
            .SqlQuery<Guid>(
                $"""SELECT "ImageKey" AS "Value" FROM "Maps" WHERE "Id" = {mapId} AND "UserId" = {userId} FOR UPDATE""")
            .ToListAsync(ct))
        .Select(key => (Guid?)key)
        .FirstOrDefault();

    /// <summary>Every campaign that uses one of the caller's own maps, also one the caller can no longer read.</summary>
    private static Task<List<Usage>> UsageAsync(AppDbContext db, CancellationToken ct) =>
        db.Database
            .SqlQuery<Usage>(
                $"""
                SELECT map_id AS "MapId", campaign_id AS "CampaignId", campaign_name AS "CampaignName"
                  FROM app_my_map_usage() ORDER BY campaign_name, campaign_id
                """)
            .ToListAsync(ct);

    private static async Task<IReadOnlyList<long>> CampaignsUsingAsync(AppDbContext db, long mapId, CancellationToken ct) =>
        (await UsageAsync(db, ct)).Where(u => u.MapId == mapId).Select(u => u.CampaignId).ToList();

    private static readonly IReadOnlyList<long> NoCampaigns = [];

    private static IReadOnlyList<LiveSignal> Changed(IReadOnlyList<long> campaigns) =>
        [.. campaigns.Select(id => LiveSignal.Campaign(id, CampaignPart.Maps))];

    private sealed record Usage(long MapId, long CampaignId, string CampaignName);
}
