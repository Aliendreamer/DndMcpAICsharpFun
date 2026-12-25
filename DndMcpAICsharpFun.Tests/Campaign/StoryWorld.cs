using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Stories;
using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>The story repository over books that only know the treasure fakes, and heroes with a sheet.</summary>
internal static class StoryWorld
{
    public static StoryRepository Repository(
        IDbContextFactory<AppDbContext> db, PostgresFixture pg, SessionWorld w, IEquipmentCatalog? catalog = null) =>
        new(db, w.Clock, pg.Gate, w.Sessions, Substitute.For<IClassDataSource>(), new FixedFeatureUses(),
            catalog ?? FakeTreasure.Catalog(), new FakeTreasure(), w.Live);

    /// <summary>A hero of level 3 with 20 of 30 hit points, four level 1 slots and 100 experience points.</summary>
    public static async Task<long> HeroAsync(
        PostgresFixture pg, long campaign, long user, string name, HeroStanding standing = HeroStanding.Active)
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = pg.NewContext();
        var hero = new Hero(0, campaign, name, DateTime.UtcNow) { UserId = user, Standing = standing };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(ct);
        var sheet = new CharacterSheet
        {
            MaxHitPoints = 30,
            CurrentHitPoints = 20,
            ExperiencePoints = 100,
            SpellSlots = [4, 0, 0, 0, 0, 0, 0, 0, 0],
        };
        db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 0, "Created", 3, DateTime.UtcNow, sheet));
        await db.SaveChangesAsync(ct);
        await db.Database.ExecuteSqlAsync(
            $"""UPDATE "HeroStates" SET "CurrentHp" = 20 WHERE "HeroId" = {hero.Id}""", ct);
        return hero.Id;
    }
}