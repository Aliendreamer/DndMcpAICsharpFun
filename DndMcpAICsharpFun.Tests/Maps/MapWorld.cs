using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Maps;

/// <summary>Seeding and reading past row-level security, for the tests of the map service, route and cleanup.</summary>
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

    public static async Task<List<CampaignMap>> RowsAsync(PostgresFixture pg, long campaign)
    {
        await using var db = pg.NewContext();
        return await db.CampaignMaps.AsNoTracking().Where(m => m.CampaignId == campaign).OrderBy(m => m.Id)
            .ToListAsync(TestContext.Current.CancellationToken);
    }

    public static async Task<List<CampaignMap>> SeedAsync(
        PostgresFixture pg, long campaign, int count = 1, bool shown = false)
    {
        await using var db = pg.NewContext();
        var rows = Enumerable.Range(0, count).Select(i => new CampaignMap
        {
            CampaignId = campaign, Name = $"m{i}", ImageKey = Guid.NewGuid(), Bytes = 1, Width = 1, Height = 1,
            Source = MapSource.Uploaded, ShownToPlayers = shown, CreatedByUserId = OwnerId,
            CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow,
        }).ToList();
        db.CampaignMaps.AddRange(rows);
        await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        return rows;
    }
}
