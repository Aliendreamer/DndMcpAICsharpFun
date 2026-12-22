using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Maps;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Maps;

/// <summary>Seeding and reading past row-level security, for the tests of the maps.</summary>
internal static class MapWorld
{
    public static async Task ResetAsync(PostgresFixture pg)
    {
        await pg.ResetAsync();
        await using var db = pg.NewContext();
        foreach (var id in new[] { OwnerId, CoDmId, PlayerId, ViewerId, StrangerId, AdminId })
            db.Users.Add(new User(id, $"user{id}")
            {
                KeycloakSubject = $"sub-{id}", Email = $"user{id}@example.com", CreatedAt = DateTimeOffset.UtcNow,
            });
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);
    }

    public static LibraryMap NewRow(long owner, string name = "Map") => new()
    {
        UserId = owner, Name = name, ImageKey = Guid.NewGuid(), Bytes = 1, Width = 1, Height = 1,
        Source = MapSource.Uploaded, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow,
    };

    /// <summary>Maps in a user's library that no campaign uses, oldest first.</summary>
    public static async Task<List<LibraryMap>> LibraryAsync(PostgresFixture pg, long owner = OwnerId, int count = 1)
    {
        await using var db = pg.NewContext();
        var rows = Enumerable.Range(0, count).Select(i => NewRow(owner, $"m{i}")).ToList();
        db.LibraryMaps.AddRange(rows);
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        return rows;
    }

    public static async Task<List<LibraryMap>> LibraryRowsAsync(PostgresFixture pg, long owner = OwnerId)
    {
        await using var db = pg.NewContext();
        return await db.LibraryMaps.AsNoTracking().Where(m => m.UserId == owner).OrderBy(m => m.Id)
            .ToListAsync(TestContext.Current.CancellationToken);
    }

    public static async Task LinkAsync(
        PostgresFixture pg, long campaign, long mapId, bool shown = false, bool onTable = false, long addedBy = OwnerId)
    {
        await using var db = pg.NewContext();
        db.CampaignMaps.Add(new CampaignMap
        {
            CampaignId = campaign, MapId = mapId, ShownToPlayers = shown || onTable, OnTable = onTable,
            AddedByUserId = addedBy, AddedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow,
        });
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);
    }

    /// <summary>New maps of <paramref name="owner"/>, linked to the campaign, oldest first.</summary>
    public static async Task<List<CampaignMapView>> SeedAsync(
        PostgresFixture pg, long campaign, int count = 1, bool shown = false, long owner = OwnerId)
    {
        var maps = await LibraryAsync(pg, owner, count);
        foreach (var map in maps) await LinkAsync(pg, campaign, map.Id, shown, addedBy: owner);
        var ids = maps.Select(m => m.Id).ToHashSet();
        return (await RowsAsync(pg, campaign)).Where(r => ids.Contains(r.MapId)).ToList();
    }

    /// <summary>Every link of the campaign with its map, oldest first.</summary>
    public static async Task<List<CampaignMapView>> RowsAsync(PostgresFixture pg, long campaign)
    {
        await using var db = pg.NewContext();
        return await (
            from link in db.CampaignMaps.AsNoTracking()
            join map in db.LibraryMaps.AsNoTracking() on link.MapId equals map.Id
            where link.CampaignId == campaign
            orderby link.Id
            select new CampaignMapView
            {
                LinkId = link.Id, MapId = map.Id, Name = map.Name, ImageKey = map.ImageKey, OwnerUserId = map.UserId,
                ShownToPlayers = link.ShownToPlayers, OnTable = link.OnTable,
            }).ToListAsync(TestContext.Current.CancellationToken);
    }
}
