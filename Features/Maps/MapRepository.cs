using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Maps;

/// <summary>One page of maps, newest first; <paramref name="HasOlder"/> says another page follows.</summary>
public sealed record MapPage(IReadOnlyList<CampaignMap> Maps, bool HasOlder);

/// <summary>A map about to be added; its pictures are already in the store under <paramref name="ImageKey"/>.</summary>
public sealed record NewMap(
    long CampaignId, string Name, Guid ImageKey, long Bytes, int Width, int Height, MapSource Source);

/// <summary>The map was not added; a null <paramref name="Reason"/> means the user may not add one there.</summary>
public sealed record MapRefused(string? Reason);

public readonly union AddMapResult(CampaignMap, MapRefused);

/// <summary>
/// The rows of a campaign's maps. Row-level security decides who reads and writes (a hidden map only reaches the Owner
/// and Co-DMs); a refusal returns false/null and announces nothing.
/// </summary>
public sealed class MapRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time, ILiveAnnouncer? live = null)
{
    private readonly CampaignWriter _write = new(dbf, live);

    public const int PageSize = 24;
    public const int NameMax = 120;
    public const int MaxPerCampaign = 100;

    public const string NameMissing = "Give the map a name.";
    public const string NameTooLong = "Keep the name to 120 characters.";
    public const string TooMany = "A campaign holds at most 100 maps. Delete one first.";

    /// <summary>The sentence telling what to fix, or null when the name is acceptable.</summary>
    public static string? ValidateName(string name)
    {
        var trimmed = name?.Trim() ?? "";
        if (trimmed.Length == 0) return NameMissing;
        return trimmed.Length > NameMax ? NameTooLong : null;
    }

    public async Task<MapPage> ListPageAsync(long campaignId, long? beforeId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var query = db.CampaignMaps.AsNoTracking().Where(m => m.CampaignId == campaignId);
        if (beforeId is { } before) query = query.Where(m => m.Id < before);

        var rows = await query.OrderByDescending(m => m.Id).Take(PageSize + 1).ToListAsync(ct);
        return new MapPage(rows.Take(PageSize).ToList(), rows.Count > PageSize);
    }

    public async Task<CampaignMap?> GetAsync(long campaignId, long mapId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.CampaignMaps.AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == mapId && m.CampaignId == campaignId, ct);
    }

    public async Task<CampaignMap?> OnTableAsync(long campaignId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.CampaignMaps.AsNoTracking().FirstOrDefaultAsync(m => m.CampaignId == campaignId && m.OnTable, ct);
    }

    /// <summary>
    /// Whether another map fits, so a full campaign is told before its picture is stored. It counts the rows the user can
    /// read (all of them for the Owner and Co-DMs); <see cref="AddAsync"/> checks the limit again under a lock.
    /// </summary>
    public async Task<bool> HasRoomAsync(long campaignId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.CampaignMaps.CountAsync(m => m.CampaignId == campaignId, ct) < MaxPerCampaign;
    }

    /// <summary>Adds a hidden map.</summary>
    public async Task<AddMapResult> AddAsync(long userId, NewMap map, CancellationToken ct)
    {
        if (ValidateName(map.Name) is { } invalid) return new MapRefused(invalid);
        var result = await _write.RunInTransactionAsync(
            async db =>
            {
                await LockAsync(db, map.CampaignId, ct);
                if (await db.CampaignMaps.CountAsync(m => m.CampaignId == map.CampaignId, ct) >= MaxPerCampaign)
                    return Change.Nothing<CampaignMap>();

                var now = time.GetUtcNow().UtcDateTime;
                var row = new CampaignMap
                {
                    CampaignId = map.CampaignId,
                    Name = map.Name.Trim(),
                    ImageKey = map.ImageKey,
                    Bytes = map.Bytes,
                    Width = map.Width,
                    Height = map.Height,
                    Source = map.Source,
                    CreatedByUserId = userId,
                    CreatedAt = now,
                    UpdatedAt = now,
                };
                db.CampaignMaps.Add(row);
                await db.SaveChangesAsync(ct);
                return Change.Done(row);
            },
            _ => Changed(map.CampaignId),
            ct);

        return result switch
        {
            Saved<CampaignMap> saved => saved.Value,
            NothingToChange => new MapRefused(TooMany),
            _ => new MapRefused(null),
        };
    }

    public async Task<bool> RenameAsync(long campaignId, long mapId, string name, CancellationToken ct)
    {
        if (ValidateName(name) is not null) return false;
        var trimmed = name.Trim();
        var now = time.GetUtcNow().UtcDateTime;
        return await _write.RunAsync(
            async db => Change.Rows(
                await One(db, campaignId, mapId).ExecuteUpdateAsync(
                    s => s.SetProperty(m => m.Name, trimmed).SetProperty(m => m.UpdatedAt, now), ct),
                true),
            _ => Changed(campaignId),
            ct) is Saved<bool>;
    }

    /// <summary>Hiding a map also takes it off the table.</summary>
    public async Task<bool> SetShownAsync(long campaignId, long mapId, bool shown, CancellationToken ct)
    {
        var now = time.GetUtcNow().UtcDateTime;
        return await _write.RunAsync(
            async db => Change.Rows(
                await One(db, campaignId, mapId).ExecuteUpdateAsync(
                    s => s.SetProperty(m => m.ShownToPlayers, shown)
                        .SetProperty(m => m.OnTable, m => m.OnTable && shown)
                        .SetProperty(m => m.UpdatedAt, now),
                    ct),
                true),
            _ => Changed(campaignId),
            ct) is Saved<bool>;
    }

    /// <summary>Putting a map on the table also shows it to players and takes the one before off.</summary>
    public async Task<bool> SetOnTableAsync(long campaignId, long mapId, bool onTable, CancellationToken ct)
    {
        var now = time.GetUtcNow().UtcDateTime;
        if (!onTable)
        {
            return await _write.RunAsync(
                async db => Change.Rows(
                    await One(db, campaignId, mapId).ExecuteUpdateAsync(
                        s => s.SetProperty(m => m.OnTable, false).SetProperty(m => m.UpdatedAt, now), ct),
                    true),
                _ => Changed(campaignId),
                ct) is Saved<bool>;
        }

        return await _write.RunInTransactionAsync(
            async db =>
            {
                await LockAsync(db, campaignId, ct);
                // The old one first: the unique index allows one map on the table at every moment.
                await db.CampaignMaps.Where(m => m.CampaignId == campaignId && m.OnTable && m.Id != mapId)
                    .ExecuteUpdateAsync(s => s.SetProperty(m => m.OnTable, false).SetProperty(m => m.UpdatedAt, now), ct);
                return Change.Rows(
                    await One(db, campaignId, mapId).ExecuteUpdateAsync(
                        s => s.SetProperty(m => m.OnTable, true)
                            .SetProperty(m => m.ShownToPlayers, true)
                            .SetProperty(m => m.UpdatedAt, now),
                        ct),
                    true);
            },
            _ => Changed(campaignId),
            ct) is Saved<bool>;
    }

    /// <summary>The deleted map's picture key (its pictures are the caller's to remove), or null when nothing was deleted.</summary>
    public async Task<Guid?> DeleteAsync(long campaignId, long mapId, CancellationToken ct)
    {
        var result = await _write.RunInTransactionAsync(
            async db =>
            {
                var key = await One(db, campaignId, mapId).Select(m => (Guid?)m.ImageKey).FirstOrDefaultAsync(ct);
                if (key is not { } found) return Change.Rows(0, Guid.Empty);
                return Change.Rows(await One(db, campaignId, mapId).ExecuteDeleteAsync(ct), found);
            },
            _ => Changed(campaignId),
            ct);
        return result is Saved<Guid> saved ? saved.Value : null;
    }

    /// <summary>The picture keys the rows name, for the cleanup of the store. Only in system mode.</summary>
    public async Task<IReadOnlySet<Guid>> AllImageKeysAsync(CancellationToken ct)
    {
        await using var db = await SystemContextAsync(ct);
        return await db.CampaignMaps.AsNoTracking().Select(m => m.ImageKey).ToHashSetAsync(ct);
    }

    /// <summary>Whether a row names this picture key. Only in system mode.</summary>
    public async Task<bool> ImageKeyInUseAsync(Guid key, CancellationToken ct)
    {
        await using var db = await SystemContextAsync(ct);
        return await db.CampaignMaps.AnyAsync(m => m.ImageKey == key, ct);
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

    private static IQueryable<CampaignMap> One(AppDbContext db, long campaignId, long mapId) =>
        db.CampaignMaps.Where(m => m.Id == mapId && m.CampaignId == campaignId);

    /// <summary>One at a time per campaign, until the transaction ends.</summary>
    private static Task LockAsync(AppDbContext db, long campaignId, CancellationToken ct) =>
        db.Database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock(7003, {(int)campaignId})", ct);

    private static IReadOnlyList<LiveSignal> Changed(long campaignId) =>
        [LiveSignal.Campaign(campaignId, CampaignPart.Maps)];
}
