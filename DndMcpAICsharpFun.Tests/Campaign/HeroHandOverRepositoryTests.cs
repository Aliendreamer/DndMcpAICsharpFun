using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Infrastructure.Persistence.DbSession;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

using RecordingAnnouncer = DndMcpAICsharpFun.Tests.TestDoubles.RecordingAnnouncer;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>What the app adds to the database functions: the worn and attuned rule, and telling open pages.</summary>
[Collection("postgres")]
public sealed class HeroHandOverRepositoryTests(PostgresFixture pg) : IAsyncLifetime
{
    private const long TomId = StrangerId;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly RecordingAnnouncer _live = new();
    private long _campaign, _aria, _tom;

    public async ValueTask InitializeAsync()
    {
        await pg.ResetAsync();
        _campaign = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await pg.MemberAsync(_campaign, TomId, CampaignRole.Player);
        _aria = await HeroAsync(PlayerId, "Aria", new CharacterSheet
        {
            Equipment = ["Chain Mail", new EquipmentLine("Ring", 2, Weight: 0.5m, Secret: true)],
            WornArmor = new WornArmor { ArmorName = "Chain Mail" },
        });
        _tom = await HeroAsync(TomId, "Tom", new CharacterSheet());
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private async Task<long> HeroAsync(long user, string name, CharacterSheet sheet)
    {
        await using var db = pg.NewContext();
        var hero = new Hero(0, _campaign, name, DateTime.UtcNow) { UserId = user };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 0, "Created", 3, DateTime.UtcNow, sheet));
        await db.SaveChangesAsync(Ct);
        await db.HeroStates.Where(s => s.HeroId == hero.Id)
            .ExecuteUpdateAsync(u => u.SetProperty(s => s.Coins.Gold, 10), Ct);
        return hero.Id;
    }

    private HeroHandOverRepository Repo() => new(new TestDb(pg), _live);

    private async Task<HeroSnapshot> NewestAsync(long hero)
    {
        await using var db = pg.NewContext();
        return await db.HeroSnapshots.AsNoTracking().Where(s => s.HeroId == hero)
            .OrderByDescending(s => s.CreatedAt).FirstAsync(Ct);
    }

    private async Task<(int Versions, int Gold, int Entries)> CountAsync()
    {
        await using var db = pg.NewContext();
        return (
            await db.HeroSnapshots.CountAsync(Ct),
            (await db.HeroStates.AsNoTracking().SingleAsync(s => s.HeroId == _aria, Ct)).Coins.Gold,
            await db.CampaignLogEntries.CountAsync(Ct));
    }

    private async Task<HandOverResult> GiveAsync(long user, string item, int quantity = 1)
    {
        var version = await NewestAsync(_aria);
        var line = version.Sheet.Equipment.Single(l => l.Name == item);
        using var _ = pg.Session.RunAsUser(user);
        return await Repo().GiveItemAsync(_aria, _tom, version.Id, line, quantity, Ct);
    }

    [Fact]
    public async Task A_worn_item_every_refusal_and_an_unreadable_receiver_change_and_announce_nothing()
    {
        using var _ = new AssertionScope();
        (await GiveAsync(PlayerId, "Chain Mail")).Should().Be(HandOverResult.Worn, "a worn item");
        (await GiveAsync(PlayerId, "Ring", 3)).Should().Be(HandOverResult.NotEnough, "more than there are");
        // Another player is not told what that hero wears.
        (await GiveAsync(TomId, "Chain Mail")).Should().Be(HandOverResult.NotAllowed, "another player's hero");

        (await CountAsync()).Should().Be((2, 10, 0), "refusals");
        _live.Campaigns.Should().BeEmpty("refusals");

        var broken = (await NewestAsync(_tom)).Id;
        await using (var db = pg.NewContext())
            await db.Database.ExecuteSqlAsync(
                $$$"""UPDATE "HeroSnapshots" SET "CharacterJson" = '{"Strength":"x","Equipment":[]}' WHERE "Id" = {{{broken}}}""",
                Ct);

        (await GiveAsync(PlayerId, "Ring")).Should().Be(HandOverResult.CannotTake, "a receiver that cannot be read");

        (await CountAsync()).Should().Be((2, 10, 0), "a receiver that cannot be read");
        _live.Campaigns.Should().BeEmpty("a receiver that cannot be read");
    }

    [Fact]
    public async Task Coins_and_a_line_move_and_each_gift_tells_both_heroes_and_the_log_once()
    {
        using var _ = new AssertionScope();
        using (pg.Session.RunAsUser(PlayerId))
            (await Repo().GiveCoinsAsync(_aria, _tom, Coin.Gold, 4, Ct)).Should().Be(HandOverResult.Given, "coins");
        (await CountAsync()).Should().Be((2, 6, 1), "coins");
        _live.Campaigns.Should().HaveCount(3, "coins");

        (await GiveAsync(PlayerId, "Ring", 2)).Should().Be(HandOverResult.Given, "a line");
        (await NewestAsync(_tom)).Sheet.Equipment.Should()
            .Equal([new EquipmentLine("Ring", 2, Weight: 0.5m, Secret: true)], "a line");
        _live.Campaigns.Skip(3).Should().BeEquivalentTo(new (long, CampaignPart, long?)[]
        {
            (_campaign, CampaignPart.Party, _aria),
            (_campaign, CampaignPart.Party, _tom),
            (_campaign, CampaignPart.Log, null),
        }, "a line");
    }

    [Fact]
    public async Task A_look_only_view_gives_nothing()
    {
        var version = await NewestAsync(_aria);
        using var _ = pg.Session.RunAsUser(PlayerId, readOnly: true);

        var item = () => Repo().GiveItemAsync(_aria, _tom, version.Id, version.Sheet.Equipment[1], 1, Ct);
        var coins = () => Repo().GiveCoinsAsync(_aria, _tom, Coin.Gold, 1, Ct);

        await item.Should().ThrowExactlyAsync<LookOnlyException>();
        await coins.Should().ThrowExactlyAsync<LookOnlyException>();
        _live.Campaigns.Should().BeEmpty();
    }
}