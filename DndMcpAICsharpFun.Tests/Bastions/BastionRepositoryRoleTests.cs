using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Bastions;

[Collection("postgres")]
public sealed class BastionRepositoryRoleTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly BastionRepository _repo = new(new TestDb(pg), TimeProvider.System, pg.Gate);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    /// <summary>A live 2024 campaign (Bastions on) and the Player's Bastion in it.</summary>
    private async Task<(long campaign, long bastion)> SeedAsync(bool archived = false)
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: archived);
        await using var db = pg.NewContext();
        await db.Campaigns.Where(x => x.Id == c).ExecuteUpdateAsync(
            s => s.SetProperty(x => x.Edition, DndVersion.Edition2024).SetProperty(x => x.UsesBastions, true), Ct);
        var b = new Bastion { UserId = PlayerId, Name = "Keep", CampaignId = c, CreatedAt = DateTime.UtcNow };
        db.Bastions.Add(b);
        await db.SaveChangesAsync(Ct);
        return (c, b.Id);
    }

    private static BastionTurn Turn(int number) => new()
    {
        Number = number, Day = number * 7, Record = new BastionTurnRecord { Number = number, Day = number * 7 },
    };

    [Fact]
    public async Task Members_list_every_bastion_of_the_campaign_and_a_stranger_none()
    {
        var (c, b) = await SeedAsync();

        foreach (var user in new[] { OwnerId, CoDmId, PlayerId, ViewerId })
        {
            using var _ = pg.Session.RunAsUser(user);
            (await _repo.ListForCampaignAsync(c, user)).Should().ContainSingle().Which.Id.Should().Be(b);
        }
        using (pg.Session.RunAsUser(StrangerId))
            (await _repo.ListForCampaignAsync(c, StrangerId)).Should().BeEmpty();
    }

    [Fact]
    public async Task CoDm_takes_turn_for_player_bastion_at_repository_level()
    {
        var (_, b) = await SeedAsync();
        using var _ = pg.Session.RunAsUser(CoDmId);

        var row = (await _repo.GetAsync(b, CoDmId))!;
        row.Day = 7;
        (await _repo.SaveTurnAsync(row, Turn(1), CoDmId, expectedDay: 0)).Should().BeNull();

        (await _repo.LastTurnNumberAsync(b, CoDmId)).Should().Be(1);
        (await _repo.AddTurnAsync(b, Turn(2), CoDmId)).Should().NotBeNull();
        (await _repo.ListTurnsAsync(b, CoDmId)).Should().HaveCount(2);
    }

    [Fact]
    public async Task CoDm_cannot_edit_player_bastion_plan()
    {
        var (c, b) = await SeedAsync();
        using var _ = pg.Session.RunAsUser(CoDmId);

        var row = (await _repo.GetAsync(b, CoDmId))!;
        row.Name = "Hijacked";
        (await _repo.SaveAsync(row, CoDmId)).Should().Be(BastionRepository.NotFoundMessage);
        (await _repo.SetCampaignAsync(b, null, CoDmId)).Should().Be(LinkResult.NotFound);
        (await _repo.SpendGoldAsync(b, 1, "x", CoDmId)).Error.Should().Be(BastionRepository.NotFoundMessage);
        await _repo.DeleteAsync(b, CoDmId);

        await using var db = pg.NewContext();
        var stored = await db.Bastions.SingleAsync(Ct);
        stored.Name.Should().Be("Keep");
        stored.CampaignId.Should().Be(c);
    }

    [Fact]
    public async Task Viewer_reads_member_bastion_read_only()
    {
        var (c, b) = await SeedAsync();
        using var _ = pg.Session.RunAsUser(ViewerId);

        var row = await _repo.GetAsync(b, ViewerId);
        row.Should().NotBeNull();
        (await _repo.ListForCampaignAsync(c, ViewerId)).Should().ContainSingle();
        (await _repo.ListTurnsAsync(b, ViewerId)).Should().BeEmpty();

        row!.Name = "Nope";
        (await _repo.SaveAsync(row, ViewerId)).Should().Be(BastionRepository.NotFoundMessage);
        (await _repo.AddTurnAsync(b, Turn(1), ViewerId)).Should().BeNull();
        (await _repo.SaveTurnAsync(row, Turn(1), ViewerId, 0)).Should().Be(BastionRepository.NotFoundMessage);
        await _repo.DeleteAsync(b, ViewerId);

        await using var db = pg.NewContext();
        (await db.Bastions.SingleAsync(Ct)).Name.Should().Be("Keep");
        (await db.BastionTurns.AnyAsync(Ct)).Should().BeFalse();
    }

    [Fact]
    public async Task Archived_campaign_takes_no_turn_and_no_campaign_change()
    {
        var (_, b) = await SeedAsync(archived: true);

        foreach (var user in new[] { OwnerId, PlayerId })
        {
            using var _ = pg.Session.RunAsUser(user);
            (await _repo.AddTurnAsync(b, Turn(1), user)).Should().BeNull();
            (await _repo.SetCampaignAsync(b, null, user)).Should().Be(LinkResult.NotFound);
        }

        await using var db = pg.NewContext();
        (await db.BastionTurns.AnyAsync(Ct)).Should().BeFalse();
        (await db.Bastions.SingleAsync(Ct)).CampaignId.Should().NotBeNull();
    }

    [Fact]
    public async Task Player_brings_own_bastion_in_only_when_campaign_is_2024_with_bastions_on()
    {
        var (c, _) = await SeedAsync();
        Bastion own;
        using (pg.Session.RunAsUser(PlayerId))
        {
            own = await _repo.CreateAsync(PlayerId, "Second");
            (await _repo.SetCampaignAsync(own.Id, c, PlayerId)).Should().Be(LinkResult.Ok);
            (await _repo.SetCampaignAsync(own.Id, null, PlayerId)).Should().Be(LinkResult.Ok);
        }
        using (pg.Session.RunAsUser(ViewerId))
        {
            var mine = await _repo.CreateAsync(ViewerId, "Viewer keep");
            (await _repo.SetCampaignAsync(mine.Id, c, ViewerId)).Should().Be(LinkResult.NotFound);
        }

        await using (var db = pg.NewContext())
            await db.Campaigns.Where(x => x.Id == c).ExecuteUpdateAsync(s => s.SetProperty(x => x.UsesBastions, false), Ct);
        using (pg.Session.RunAsUser(PlayerId))
            (await _repo.SetCampaignAsync(own.Id, c, PlayerId)).Should().Be(LinkResult.NoBastions);
    }
}