using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Tests.Resolution;

internal static class OwnedResolution
{
    /// <summary>Gives a seeded snapshot an owner (a user, a campaign of that edition and a hero) and resolves it as that
    /// user, the only way the service resolves a snapshot.</summary>
    public static async Task<ResolvedFact> ResolveOwnedAsync(
        this CharacterResolutionService service, PostgresFixture pg, long snapshotId, string feature, DndVersion edition)
    {
        await using var db = pg.NewContext();
        var user = new User(0, $"resolve-{Guid.NewGuid():N}");
        db.Users.Add(user);
        await db.SaveChangesAsync();
        var campaign = new DndMcpAICsharpFun.Domain.Campaign(0, user.Id, "Resolve", "", DateTime.UtcNow, Edition: edition);
        db.Campaigns.Add(campaign);
        await db.SaveChangesAsync();
        var hero = new Hero(0, campaign.Id, "Hero", DateTime.UtcNow) { UserId = user.Id };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync();
        await db.HeroSnapshots.Where(s => s.Id == snapshotId)
            .ExecuteUpdateAsync(set => set.SetProperty(s => s.HeroId, hero.Id));

        using var scope = pg.Session.RunAsUser(user.Id);
        return await service.ResolveForUserAsync(snapshotId, user.Id, feature);
    }
}
