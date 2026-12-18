using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Tests.Persistence;

namespace DndMcpAICsharpFun.Tests.Campaign;

[Collection("postgres")]
public sealed class TableRollLogTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly CampaignLogRepository _repo = new(new TestDb(pg), TimeProvider.System, pg.Gate, null, pg.Session);
    private readonly CampaignRepository _campaigns = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly UserRepository _users = new(new TestDb(pg), TimeProvider.System);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static PoolResult Result(int d20Face, int bonus = 5)
    {
        DicePool.TryCreate(new Dictionary<int, int> { [20] = 1, [6] = 2 }, RollMode.Normal, bonus, out var pool, out _);
        RolledDie[] dice = [new(20, d20Face, true), new(6, 3, true), new(6, 4, true)];
        return new PoolResult(pool, dice, bonus, d20Face + 7 + bonus);
    }

    private static RollLogPayload Payload() =>
        new("", "", 0, [], [], "", Roller: "Aria", Purpose: "Attack", Bonus: 5, HeroId: 7);

    private async Task<(long owner, long campaign)> SeedAsync()
    {
        var owner = await _users.CreateAsync("owner", TestContext.Current.CancellationToken);
        long campaign;
        using (pg.Session.RunAsUser(owner))
            campaign = await _campaigns.CreateAsync(owner, "Table", "");
        return (owner, campaign);
    }

    [Fact]
    public async Task Add_then_update_keeps_one_entry_with_the_last_result_and_rerolled()
    {
        var (owner, campaign) = await SeedAsync();
        var id = await _repo.AddTableRollAsync(campaign, owner, Result(12), Payload(), "Aria");
        await _repo.UpdateTableRollAsync(id, campaign, Result(19), Payload());

        IReadOnlyList<CampaignLogEntry> rolls;
        using (pg.Session.RunAsUser(owner))
            rolls = await _repo.GetRollsAsync(campaign, owner);

        var entry = rolls.Should().ContainSingle().Subject;
        entry.Id.Should().Be(id);
        entry.Kind.Should().Be(CampaignLogKind.Roll);
        entry.Hidden.Should().BeFalse();
        entry.UserId.Should().Be(owner);
        var payload = JsonSerializer.Deserialize<RollLogPayload>(entry.PayloadJson)!;
        payload.Rerolled.Should().BeTrue();
        payload.Total.Should().Be(19 + 7 + 5);
        payload.Pool!.Single(d => d.Size == 20).Face.Should().Be(19);
        payload.Roller.Should().Be("Aria");
        payload.HeroId.Should().Be(7);
        payload.Expression.Should().Be("d20+2d6+5");
        payload.Dice.Should().Equal(19, 3, 4);
    }

    [Fact]
    public async Task A_new_roll_is_not_rerolled()
    {
        var (owner, campaign) = await SeedAsync();
        await _repo.AddTableRollAsync(campaign, owner, Result(12), Payload(), "Aria");

        using var _ = pg.Session.RunAsUser(owner);
        var entry = (await _repo.GetRollsAsync(campaign, owner)).Single();
        JsonSerializer.Deserialize<RollLogPayload>(entry.PayloadJson)!.Rerolled.Should().BeFalse();
    }

    [Fact]
    public void An_old_format_roll_entry_still_deserializes()
    {
        const string old = """{"Expression":"2d6+3","Breakdown":"x","Total":12,"Dice":[4,5],"Kept":[4,5],"Mode":"Normal"}""";

        var payload = JsonSerializer.Deserialize<RollLogPayload>(old)!;

        payload.Total.Should().Be(12);
        payload.Pool.Should().BeNull();
        payload.Roller.Should().BeNull();
        payload.Rerolled.Should().BeFalse();
        payload.BonusUnknown.Should().BeFalse();
    }

    [Fact]
    public async Task GetRolls_is_empty_for_a_user_with_no_access()
    {
        var (owner, campaign) = await SeedAsync();
        await _repo.AddTableRollAsync(campaign, owner, Result(12), Payload(), "Aria");
        var stranger = await _users.CreateAsync("stranger", TestContext.Current.CancellationToken);

        using var _ = pg.Session.RunAsUser(stranger);
        (await _repo.GetRollsAsync(campaign, stranger)).Should().BeEmpty();
    }

    [Fact]
    public async Task GetRolls_is_filled_for_a_viewer_of_a_public_campaign()
    {
        var (owner, campaign) = await SeedAsync();
        using (pg.Session.RunAsUser(owner))
            (await _campaigns.SetPublicAsync(campaign, owner, true)).Should().BeTrue();
        await _repo.AddTableRollAsync(campaign, owner, Result(12), Payload(), "Aria");
        var viewer = await _users.CreateAsync("viewer", TestContext.Current.CancellationToken);

        using var _ = pg.Session.RunAsUser(viewer);
        (await _repo.GetRollsAsync(campaign, viewer)).Should().ContainSingle();
    }

    [Fact]
    public async Task Get_rolls_returns_newest_first_and_honours_take()
    {
        var (owner, campaign) = await SeedAsync();
        await _repo.AddTableRollAsync(campaign, owner, Result(1), Payload(), "a");
        var second = await _repo.AddTableRollAsync(campaign, owner, Result(2), Payload(), "b");
        var third = await _repo.AddTableRollAsync(campaign, owner, Result(3), Payload(), "c");

        using var _ = pg.Session.RunAsUser(owner);
        (await _repo.GetRollsAsync(campaign, owner, take: 2)).Select(e => e.Id).Should().Equal(third, second);
    }

    [Fact]
    public async Task Update_of_an_entry_of_another_campaign_changes_nothing()
    {
        var (owner, campaign) = await SeedAsync();
        long other;
        using (pg.Session.RunAsUser(owner))
            other = await _campaigns.CreateAsync(owner, "Other", "");
        var id = await _repo.AddTableRollAsync(campaign, owner, Result(12), Payload(), "Aria");

        (await _repo.UpdateTableRollAsync(id, other, Result(19), Payload())).Should().BeFalse();

        using var _ = pg.Session.RunAsUser(owner);
        var payload = JsonSerializer.Deserialize<RollLogPayload>((await _repo.GetRollsAsync(campaign, owner)).Single().PayloadJson)!;
        payload.Rerolled.Should().BeFalse();
        payload.Total.Should().Be(12 + 7 + 5);
    }

    [Fact]
    public async Task Update_says_whether_a_row_changed()
    {
        var (owner, campaign) = await SeedAsync();
        var id = await _repo.AddTableRollAsync(campaign, owner, Result(12), Payload(), "Aria");

        (await _repo.UpdateTableRollAsync(id, campaign, Result(19), Payload())).Should().BeTrue();
        (await _repo.UpdateTableRollAsync(id + 1000, campaign, Result(19), Payload())).Should().BeFalse();
    }

    [Fact]
    public async Task Update_leaves_a_non_roll_entry_alone()
    {
        var (owner, campaign) = await SeedAsync();
        long combat;
        using (pg.Session.RunAsUser(owner))
            combat = await _repo.AddCombatAsync(owner, campaign, new CombatLogPayload("Fight", "2024", 1, []), "fight");

        (await _repo.UpdateTableRollAsync(combat, campaign, Result(19), Payload())).Should().BeFalse();

        using var _ = pg.Session.RunAsUser(owner);
        var entry = (await _repo.GetByCampaignAsync(campaign, owner)).Single(e => e.Id == combat);
        entry.PayloadJson.Should().Contain("Fight").And.NotContain("Rerolled");
    }
}