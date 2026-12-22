using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Writes;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Maps;

/// <summary>A map as a campaign has it: the link and what it shows of the library map.</summary>
public sealed class CampaignMapView
{
    public long LinkId { get; init; }
    public long MapId { get; init; }
    public string Name { get; init; } = string.Empty;
    public Guid ImageKey { get; init; }
    public long OwnerUserId { get; init; }
    public bool ShownToPlayers { get; set; }
    public bool OnTable { get; set; }
}

/// <summary>One page of a campaign's maps, newest link first; <paramref name="HasOlder"/> says another page follows.</summary>
public sealed record MapPage(IReadOnlyList<CampaignMapView> Maps, bool HasOlder);

public enum LinkMapResult { Added, AlreadyThere, Full, Refused }

/// <summary>
/// The library maps linked to a campaign; every <c>mapId</c> is the library map's id. Row-level security decides who
/// reads and writes (a hidden map only reaches the Owner and Co-DMs); a refusal returns false/null and announces nothing.
/// </summary>
public sealed class MapRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider time, ILiveAnnouncer? live = null)
{
    private readonly CampaignWriter _write = new(dbf, live);

    public const int PageSize = 24;
    public const int MaxPerCampaign = 100;

    /// <param name="beforeLinkId">The <see cref="CampaignMapView.LinkId"/> of the last map already read.</param>
    public async Task<MapPage> ListPageAsync(long campaignId, long? beforeLinkId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var links = Links(db, campaignId);
        if (beforeLinkId is { } before) links = links.Where(l => l.Id < before);

        var rows = await Views(db, links.OrderByDescending(l => l.Id).Take(PageSize + 1))
            .OrderByDescending(m => m.LinkId)
            .ToListAsync(ct);
        return new MapPage(rows.Take(PageSize).ToList(), rows.Count > PageSize);
    }

    public async Task<CampaignMapView?> GetAsync(long campaignId, long mapId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await Views(db, One(db, campaignId, mapId)).FirstOrDefaultAsync(ct);
    }

    public async Task<CampaignMapView?> OnTableAsync(long campaignId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await Views(db, Links(db, campaignId).Where(l => l.OnTable)).FirstOrDefaultAsync(ct);
    }

    /// <summary>The maps already in the campaign, as far as the user may read them.</summary>
    public async Task<IReadOnlySet<long>> LinkedMapIdsAsync(long campaignId, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await Links(db, campaignId).Select(l => l.MapId).ToHashSetAsync(ct);
    }

    /// <summary>Links one of the user's own maps, hidden. The database refuses another user's map.</summary>
    public async Task<LinkMapResult> LinkAsync(long userId, long campaignId, long mapId, CancellationToken ct)
    {
        var result = await _write.RunInTransactionAsync(
            async db =>
            {
                await LockAsync(db, campaignId, ct);
                if (await One(db, campaignId, mapId).AnyAsync(ct)) return Change.Done(LinkMapResult.AlreadyThere);
                if (await Links(db, campaignId).CountAsync(ct) >= MaxPerCampaign) return Change.Done(LinkMapResult.Full);

                var now = time.GetUtcNow().UtcDateTime;
                db.CampaignMaps.Add(new CampaignMap
                {
                    CampaignId = campaignId, MapId = mapId, AddedByUserId = userId, AddedAt = now, UpdatedAt = now,
                });
                await db.SaveChangesAsync(ct);
                return Change.Done(LinkMapResult.Added);
            },
            answer => answer == LinkMapResult.Added ? Changed(campaignId) : [],
            ct);

        return result switch
        {
            Saved<LinkMapResult> saved => saved.Value,
            Conflict => LinkMapResult.AlreadyThere,
            _ => LinkMapResult.Refused,
        };
    }

    /// <summary>Takes the map out of the campaign; it stays in its owner's library.</summary>
    public async Task<bool> UnlinkAsync(long campaignId, long mapId, CancellationToken ct) =>
        await _write.RunAsync(
            async db => Change.Rows(await One(db, campaignId, mapId).ExecuteDeleteAsync(ct), true),
            _ => Changed(campaignId),
            ct) is Saved<bool>;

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
                await Links(db, campaignId).Where(m => m.OnTable && m.MapId != mapId)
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

    private static IQueryable<CampaignMap> Links(AppDbContext db, long campaignId) =>
        db.CampaignMaps.AsNoTracking().Where(l => l.CampaignId == campaignId);

    private static IQueryable<CampaignMap> One(AppDbContext db, long campaignId, long mapId) =>
        Links(db, campaignId).Where(l => l.MapId == mapId);

    private static IQueryable<CampaignMapView> Views(AppDbContext db, IQueryable<CampaignMap> links) =>
        links.Join(
            db.LibraryMaps.AsNoTracking(), link => link.MapId, map => map.Id,
            (link, map) => new CampaignMapView
            {
                LinkId = link.Id,
                MapId = map.Id,
                Name = map.Name,
                ImageKey = map.ImageKey,
                OwnerUserId = map.UserId,
                ShownToPlayers = link.ShownToPlayers,
                OnTable = link.OnTable,
            });

    /// <summary>One at a time per campaign, until the transaction ends.</summary>
    private static Task LockAsync(AppDbContext db, long campaignId, CancellationToken ct) =>
        db.Database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock(7003, {(int)campaignId})", ct);

    private static IReadOnlyList<LiveSignal> Changed(long campaignId) =>
        [LiveSignal.Campaign(campaignId, CampaignPart.Maps)];
}
