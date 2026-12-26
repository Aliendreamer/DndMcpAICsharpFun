using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Infrastructure.Persistence;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Live;

/// <summary>
/// Another user's change between a repository's own check and its write: the database stops the write, the caller gets the
/// same answer as for any refusal, and open pages hear nothing.
/// </summary>
[Collection("postgres")]
public sealed class RacedCampaignWriteTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly RecordingAnnouncer _live = new();

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private HeroRepository Heroes(IDbContextFactory<AppDbContext> dbf) => new(dbf, TimeProvider.System, pg.Gate, _live);

    private BastionRepository Bastions(IDbContextFactory<AppDbContext> dbf) => new(dbf, TimeProvider.System, pg.Gate, _live);

    private CombatRepository Combats(IDbContextFactory<AppDbContext> dbf) => new(dbf, TimeProvider.System, pg.Gate, _live);

    private async Task<long> CampaignAsync()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await using var db = pg.NewContext();
        await db.Campaigns.Where(x => x.Id == c).ExecuteUpdateAsync(
            s => s.SetProperty(x => x.Edition, DndVersion.Edition2024).SetProperty(x => x.UsesBastions, true), Ct);
        return c;
    }

    private async Task DemoteAsync(long campaign, long user)
    {
        await using var db = pg.NewContext();
        await db.CampaignMembers.Where(m => m.CampaignId == campaign && m.UserId == user)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.Role, CampaignRole.Viewer), Ct);
    }

    private async Task<long> HeroAsync(long? campaign, long user)
    {
        await using var db = pg.NewContext();
        var hero = new Hero(0, campaign, "Pip", DateTime.UtcNow)
        {
            UserId = user,
            PracticeEdition = campaign is null ? DndVersion.Edition2024 : null,
        };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        return hero.Id;
    }

    private async Task<long> BastionAsync(long campaign)
    {
        await using var db = pg.NewContext();
        var b = new Bastion { UserId = PlayerId, Name = "Keep", CampaignId = campaign, CreatedAt = DateTime.UtcNow };
        db.Bastions.Add(b);
        await db.SaveChangesAsync(Ct);
        return b.Id;
    }

    private static BastionTurn Turn() => new() { Number = 1, Day = 7, Record = new BastionTurnRecord { Number = 1, Day = 7 } };

    [Fact]
    public async Task Moving_a_hero_in_after_losing_the_role_is_not_found()
    {
        var c = await CampaignAsync();
        var hero = await HeroAsync(null, PlayerId);
        var racing = new RacingDbFactory(pg, "UPDATE \"Heroes\"", () => DemoteAsync(c, PlayerId));

        using (pg.Session.RunAsUser(PlayerId))
            (await Heroes(racing).MoveToCampaignAsync(hero, c, PlayerId)).Should().Be(MoveResult.NotFound);

        racing.Raced.Should().BeTrue();
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Moving_a_hero_out_after_losing_the_role_is_not_found()
    {
        var c = await CampaignAsync();
        var hero = await HeroAsync(c, PlayerId);
        var racing = new RacingDbFactory(pg, "app_return_hero", () => DemoteAsync(c, PlayerId));

        using (pg.Session.RunAsUser(PlayerId))
            (await Heroes(racing).MoveOutAsync(hero, PlayerId)).Should().Be(MoveResult.NotFound);

        racing.Raced.Should().BeTrue();
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Saving_a_snapshot_after_losing_the_role_throws_unauthorized()
    {
        var c = await CampaignAsync();
        var hero = await HeroAsync(c, PlayerId);
        var racing = new RacingDbFactory(pg, "INSERT INTO \"HeroSnapshots\"", () => DemoteAsync(c, PlayerId));

        using (pg.Session.RunAsUser(PlayerId))
        {
            var save = () => Heroes(racing).SaveSnapshotAsync(PlayerId, hero, 1, "s", new CharacterSheet());
            await save.Should().ThrowAsync<UnauthorizedAccessException>().WithMessage("Hero not found");
        }

        racing.Raced.Should().BeTrue();
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Moving_a_Bastion_into_a_campaign_after_losing_the_role_is_not_found()
    {
        var c1 = await CampaignAsync();
        var c2 = await CampaignAsync();
        var bastion = await BastionAsync(c1);
        var racing = new RacingDbFactory(pg, "UPDATE \"Bastions\"", () => DemoteAsync(c2, PlayerId));

        using (pg.Session.RunAsUser(PlayerId))
            (await Bastions(racing).SetCampaignAsync(bastion, c2, PlayerId)).Should().Be(LinkResult.NotFound);

        racing.Raced.Should().BeTrue();
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Adding_a_turn_after_losing_the_role_adds_nothing()
    {
        var c = await CampaignAsync();
        var bastion = await BastionAsync(c);
        var racing = new RacingDbFactory(pg, "INSERT INTO \"BastionTurns\"", () => DemoteAsync(c, CoDmId));

        using (pg.Session.RunAsUser(CoDmId))
            (await Bastions(racing).AddTurnAsync(bastion, Turn(), CoDmId)).Should().BeNull();

        racing.Raced.Should().BeTrue();
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Saving_a_turn_after_losing_the_role_is_not_found()
    {
        var c = await CampaignAsync();
        var bastion = await BastionAsync(c);
        var racing = new RacingDbFactory(pg, "INSERT INTO \"BastionTurns\"", () => DemoteAsync(c, CoDmId));

        using (pg.Session.RunAsUser(CoDmId))
        {
            var row = (await Bastions(new TestDb(pg)).GetAsync(bastion, CoDmId))!;
            row.Day = 7;
            (await Bastions(racing).SaveTurnAsync(row, Turn(), CoDmId, expectedDay: 0))
                .Should().Be(BastionRepository.NotFoundMessage);
        }

        racing.Raced.Should().BeTrue();
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Saving_a_turn_whose_number_was_just_taken_is_stale_and_keeps_the_version()
    {
        var c = await CampaignAsync();
        var bastion = await BastionAsync(c);
        await using (var db = pg.NewContext()) // a turn is due, so the Player may take it
            await db.Campaigns.Where(x => x.Id == c).ExecuteUpdateAsync(s => s.SetProperty(x => x.Day, 8), Ct);
        // Before the row lock: once it is held, another turn of this Bastion has to wait.
        var racing = new RacingDbFactory(pg, "FOR UPDATE", async () =>
        {
            await using var db = pg.NewContext();
            var taken = Turn();
            taken.BastionId = bastion;
            taken.CreatedAt = DateTime.UtcNow;
            db.BastionTurns.Add(taken);
            await db.SaveChangesAsync(Ct);
        });

        using (pg.Session.RunAsUser(PlayerId))
        {
            var row = (await Bastions(new TestDb(pg)).GetAsync(bastion, PlayerId))!;
            var version = row.Version;
            row.Day = 7;
            (await Bastions(racing).SaveTurnAsync(row, Turn(), PlayerId, expectedDay: 0))
                .Should().Be(BastionRepository.StaleMessage);
            row.Version.Should().Be(version);
        }

        racing.Raced.Should().BeTrue();
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Starting_a_fight_after_losing_the_role_starts_nothing()
    {
        var c = await CampaignAsync();
        var racing = new RacingDbFactory(pg, "INSERT INTO \"Combats\"", () => DemoteAsync(c, CoDmId));

        using (pg.Session.RunAsUser(CoDmId))
            (await Combats(racing).StartAsync(CoDmId, c, "Ambush", DndVersion.Edition2024)).Should().BeNull();

        racing.Raced.Should().BeTrue();
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Starting_a_fight_while_another_just_started_starts_nothing()
    {
        var c = await CampaignAsync();
        var racing = new RacingDbFactory(pg, "INSERT INTO \"Combats\"", async () =>
        {
            await using var db = pg.NewContext();
            db.Combats.Add(new DndMcpAICsharpFun.Features.Combat.Combat
            {
                CampaignId = c,
                UserId = OwnerId,
                Name = "First",
                Edition = DndVersion.Edition2024,
                Status = CombatStatus.Active,
                Round = 1,
                CreatedAt = DateTime.UtcNow,
            });
            await db.SaveChangesAsync(Ct);
        });

        using (pg.Session.RunAsUser(OwnerId))
            (await Combats(racing).StartAsync(OwnerId, c, "Second", DndVersion.Edition2024)).Should().BeNull();

        racing.Raced.Should().BeTrue();
        _live.Campaigns.Should().BeEmpty();
    }
}