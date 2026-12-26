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
        Number = number,
        Day = number * 7,
        Record = new BastionTurnRecord { Number = number, Day = number * 7 },
    };

    private async Task SetDayAsync(long campaign, int day)
    {
        await using var db = pg.NewContext();
        await db.Campaigns.Where(x => x.Id == campaign).ExecuteUpdateAsync(s => s.SetProperty(x => x.Day, day), Ct);
    }

    /// <summary>A turn as <paramref name="user"/>; the error, or null, and the day the Bastion's turns are counted from.</summary>
    private async Task<(string? Error, int LastTurnDay)> TurnAsync(long bastion, long user, int number)
    {
        using var _ = pg.Session.RunAsUser(user);
        var row = (await _repo.GetAsync(bastion, user))!;
        var error = await _repo.SaveTurnAsync(row, Turn(number), user, row.Day);
        return (error, (await _repo.GetAsync(bastion, user))!.LastTurnDay);
    }

    [Fact]
    public async Task Owner_takes_only_turns_that_are_due_and_a_CoDm_at_any_time()
    {
        var (c, b) = await SeedAsync();
        await SetDayAsync(c, 5);

        (await TurnAsync(b, PlayerId, 1)).Should().Be((BastionDue.Of(5, 1, 7).NotYetText, 1));
        (await TurnAsync(b, CoDmId, 1)).Should().Be(((string?)null, 5), "a turn taken early counts from today");

        await SetDayAsync(c, 19);
        // Who the Game table tells: the DMs and the Bastion's owner, only while a turn is due.
        await using (var db = pg.NewContext())
        {
            var hero = new Hero(0, c, "Pip", DateTime.UtcNow) { UserId = PlayerId };
            db.Heroes.Add(hero);
            await db.SaveChangesAsync(Ct);
            db.BastionHeroes.Add(new BastionHero(b, hero.Id));
            await db.SaveChangesAsync(Ct);
        }
        foreach (var user in new[] { OwnerId, CoDmId, PlayerId })
        {
            using var _ = pg.Session.RunAsUser(user);
            (await _repo.ListDueAsync(c, user)).Should().ContainSingle().Which.Due.Count.Should().Be(2);
        }
        using (pg.Session.RunAsUser(ViewerId))
            (await _repo.ListDueAsync(c, ViewerId)).Should().BeEmpty();

        (await TurnAsync(b, PlayerId, 2)).Should().Be(((string?)null, 12));
        (await TurnAsync(b, PlayerId, 3)).Should().Be(((string?)null, 19));
        (await TurnAsync(b, PlayerId, 4)).Error.Should().Be(BastionDue.Of(19, 19, 7).NotYetText);
    }

    [Fact]
    public async Task A_bastion_that_joins_a_campaign_counts_its_turns_from_that_day()
    {
        var (c, _) = await SeedAsync();
        await SetDayAsync(c, 12);

        using var session = pg.Session.RunAsUser(PlayerId);
        var own = await _repo.CreateAsync(PlayerId, "Second");
        (await _repo.SetCampaignAsync(own.Id, c, PlayerId)).Should().Be(LinkResult.Ok);

        (await _repo.GetAsync(own.Id, PlayerId))!.LastTurnDay.Should().Be(12);
    }

    [Fact]
    public async Task In_a_campaign_only_its_DMs_set_the_turn_length_also_not_by_leaving_and_coming_back()
    {
        var (c, b) = await SeedAsync();

        using (pg.Session.RunAsUser(PlayerId))
        {
            var mine = (await _repo.GetAsync(b, PlayerId))!;
            (await _repo.SetTurnDaysAsync(b, 1, PlayerId, mine.Version)).Error.Should().Be(BastionRepository.TurnDaysByDmMessage);
            mine.TurnDays = 1;
            (await _repo.SaveAsync(mine, PlayerId)).Should().Be(BastionRepository.TurnDaysByDmMessage);
        }
        using (pg.Session.RunAsUser(CoDmId))
        {
            var seen = (await _repo.GetAsync(b, CoDmId))!;
            (await _repo.SetTurnDaysAsync(b, 14, CoDmId, seen.Version)).Error.Should().BeNull();
            (await _repo.GetAsync(b, CoDmId))!.TurnDays.Should().Be(14);
        }
        using (pg.Session.RunAsUser(PlayerId))
        {
            (await _repo.SetCampaignAsync(b, null, PlayerId)).Should().Be(LinkResult.Ok);
            var own = (await _repo.GetAsync(b, PlayerId))!;
            own.TurnDays = 1;
            (await _repo.SaveAsync(own, PlayerId)).Should().BeNull("outside a campaign it is the owner's");
            (await _repo.SetCampaignAsync(b, c, PlayerId)).Should().Be(LinkResult.Ok);
            (await _repo.GetAsync(b, PlayerId))!.TurnDays.Should().Be(Bastion.DefaultTurnDays);
        }
    }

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