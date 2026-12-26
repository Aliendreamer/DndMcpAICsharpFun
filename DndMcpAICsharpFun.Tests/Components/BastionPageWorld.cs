using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.Resolution;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>One user with a 2024 campaign that uses Bastions, a level 5 hero in it and a Bastion, for the Bastion page tests.</summary>
public sealed record BastionPageWorld(long User, long Campaign, long Hero, long Bastion)
{
    private static readonly BastionRules Rules = new(
        [new SlotRow(5, 2)], new Dictionary<FacilitySpace, GpDays>(), [], new Dictionary<string, GpDays>(), []);

    public static BastionService Service(
        PostgresFixture pg, IDbContextFactory<AppDbContext> db, IReadOnlyList<FacilityData>? facilities = null,
        IBastionBonusSource? bonuses = null)
    {
        var data = Substitute.For<IBastionDataSource>();
        data.GetFacilitiesAsync(Arg.Any<CancellationToken>()).Returns(Task.FromResult(facilities ?? []));
        data.GetRulesAsync(Arg.Any<CancellationToken>()).Returns(Task.FromResult(Rules));
        return new(
            new BastionRepository(db, TimeProvider.System, pg.Gate), new HeroRepository(db, TimeProvider.System, pg.Gate),
            new CampaignRepository(db, TimeProvider.System, pg.Gate), data, TimeProvider.System, new CryptoRandomSource(),
            bonuses: bonuses);
    }

    public static async Task<BastionPageWorld> SeedAsync(PostgresFixture pg, CancellationToken ct)
    {
        var db = new TestDb(pg);
        var user = await new UserRepository(db, TimeProvider.System).CreateAsync("mira", ct);
        using var _ = pg.Session.RunAsUser(user);
        var campaigns = new CampaignRepository(db, TimeProvider.System, pg.Gate);
        var campaign = await campaigns.CreateAsync(user, "Phandalin", "", edition: DndVersion.Edition2024);
        await campaigns.SetUsesBastionsAsync(campaign, user, true);
        var hero = await ComponentWorld.HeroAsync(pg, campaign, user, "Vex", ComponentWorld.PlainSheet());
        var bastion = (await Service(pg, db).CreateAsync(user, "Keep"))!;
        return new(user, campaign, hero, bastion.Id);
    }

    /// <summary>Ties the Bastion to the campaign, links the hero and fills the Stores.</summary>
    public async Task StockAsync(PostgresFixture pg, CancellationToken ct)
    {
        var bastions = new BastionRepository(new TestDb(pg), TimeProvider.System, pg.Gate);
        using (pg.Session.RunAsUser(User))
        {
            await bastions.SetCampaignAsync(Bastion, Campaign, User);
            await bastions.LinkHeroAsync(Bastion, Hero, User);
        }
        using var _ = pg.Session.EnterSystemMode("test");
        await using var db = new TestDb(pg).CreateDbContext();
        var row = await db.Bastions.SingleAsync(b => b.Id == Bastion, ct);
        row.StoreGold = 500;
        row.Stores = [new StoreItem("Potion", 2)];
        await db.SaveChangesAsync(ct);
    }

    public async Task<DndMcpAICsharpFun.Domain.Bastion> RowAsync(PostgresFixture pg, CancellationToken ct)
    {
        using var _ = pg.Session.EnterSystemMode("test");
        await using var db = new TestDb(pg).CreateDbContext();
        return await db.Bastions.AsNoTracking().SingleAsync(b => b.Id == Bastion, ct);
    }
}
