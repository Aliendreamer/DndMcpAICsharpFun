using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Bastions;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Live;

/// <summary>
/// What each fight and Bastion save tells open pages: the exact messages after a commit, and nothing for a refused,
/// stale or unchanged save. Row-level security is real (the repositories run as the runtime login).
/// </summary>
[Collection("postgres")]
public sealed class FightAndBastionAnnouncementTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly RecordingAnnouncer _live = new();

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private CombatRepository Combats() => new(new TestDb(pg), TimeProvider.System, pg.Gate, _live);

    private BastionRepository Bastions() => new(new TestDb(pg), TimeProvider.System, pg.Gate, _live);

    private static (long, CampaignPart, long?) Msg(long campaign, CampaignPart part, long? item = null) => (campaign, part, item);

    // ---- Fights ----

    private async Task<(long Campaign, long Combat)> StartedFightAsync()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        long combat;
        using (pg.Session.RunAsUser(OwnerId))
            combat = (await Combats().StartAsync(OwnerId, c, "Ambush", DndVersion.Edition2014))!.Value;
        _live.Campaigns.Clear();
        return (c, combat);
    }

    private static Combatant Monster(string name) => new() { Name = name, MaxHp = 10, CurrentHp = 10 };

    [Fact]
    public async Task Starting_a_fight_announces_Combat_without_its_id()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        using (pg.Session.RunAsUser(CoDmId))
            (await Combats().StartAsync(CoDmId, c, "Ambush", DndVersion.Edition2014)).Should().NotBeNull();

        _live.Campaigns.Should().Equal(Msg(c, CampaignPart.Combat));
    }

    [Fact]
    public async Task Every_fight_write_announces_Combat_without_its_id()
    {
        var (c, combat) = await StartedFightAsync();
        var expected = Msg(c, CampaignPart.Combat);

        using var _ = pg.Session.RunAsUser(OwnerId);
        var first = await Combats().AddCombatantAsync(combat, c, OwnerId, Monster("Imp"));
        var second = await Combats().AddCombatantAsync(combat, c, OwnerId, Monster("Bat"));
        _live.Campaigns.Should().Equal(expected, expected);

        void Expect(string step)
        {
            _live.Campaigns.Should().Equal([expected], $"{step} announces once");
            _live.Campaigns.Clear();
        }

        _live.Campaigns.Clear();
        await Combats().MoveCombatantAsync(second, combat, c, OwnerId, up: true);
        Expect("swapping tied combatants");
        await Combats().SetInitiativeAsync(first, combat, c, OwnerId, 12);
        Expect("setting initiative");
        await Combats().ToggleConditionAsync(first, combat, c, OwnerId, Condition.Prone);
        Expect("changing a condition");
        await Combats().SetConditionRoundsAsync(first, combat, c, OwnerId, Condition.Prone, 3);
        Expect("changing condition rounds");
        await Combats().AdjustHpAsync(first, combat, c, OwnerId, -1);
        Expect("changing HP");
        await Combats().SetMaxHpAsync(first, combat, c, OwnerId, 20);
        Expect("changing max HP");
        await Combats().AdvanceTurnAsync(combat, c, OwnerId);
        Expect("advancing the turn");
        await Combats().RemoveCombatantAsync(second, combat, c, OwnerId);
        Expect("removing a combatant");
        await Combats().EndAsync(combat, c, OwnerId);
        Expect("ending the fight");
        await Combats().DeleteAsync(combat, c, OwnerId);
        Expect("deleting the fight");
    }

    [Fact]
    public async Task Refused_or_empty_fight_writes_announce_nothing()
    {
        var (c, combat) = await StartedFightAsync();
        long combatant;
        using (pg.Session.RunAsUser(OwnerId))
            combatant = await Combats().AddCombatantAsync(combat, c, OwnerId, Monster("Imp"));
        _live.Campaigns.Clear();

        foreach (var user in new[] { PlayerId, ViewerId, StrangerId })
        {
            using var _ = pg.Session.RunAsUser(user);
            (await Combats().StartAsync(user, c, "Mine", DndVersion.Edition2014)).Should().BeNull();
            (await Combats().AddCombatantAsync(combat, c, user, Monster("Imp"))).Should().Be(0);
            await Combats().SetInitiativeAsync(combatant, combat, c, user, 1);
            await Combats().ToggleConditionAsync(combatant, combat, c, user, Condition.Prone);
            await Combats().SetMaxHpAsync(combatant, combat, c, user, 1);
            await Combats().AdvanceTurnAsync(combat, c, user);
            await Combats().MoveCombatantAsync(combatant, combat, c, user, up: true);
            await Combats().RemoveCombatantAsync(combatant, combat, c, user);
            await Combats().EndAsync(combat, c, user);
            await Combats().DeleteAsync(combat, c, user);
        }

        using (pg.Session.RunAsUser(OwnerId))
        {
            (await Combats().StartAsync(OwnerId, c, "Second", DndVersion.Edition2014)).Should().BeNull("one active fight at a time");
            await Combats().SetInitiativeAsync(combatant + 99, combat, c, OwnerId, 1);
            await Combats().ToggleConditionAsync(combatant + 99, combat, c, OwnerId, Condition.Prone);
            await Combats().RemoveCombatantAsync(combatant + 99, combat, c, OwnerId);
            await Combats().DeleteAsync(combat + 99, c, OwnerId);
        }

        _live.Campaigns.Should().BeEmpty();
    }

    // ---- Bastions ----

    /// <summary>A live 2024 campaign (Bastions on) and the Player's Bastion in it.</summary>
    private async Task<(long Campaign, long Bastion)> SeedBastionAsync(bool archived = false)
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: archived);
        await UseBastionsAsync(c);
        await using var db = pg.NewContext();
        var b = new Bastion { UserId = PlayerId, Name = "Keep", CampaignId = c, CreatedAt = DateTime.UtcNow };
        db.Bastions.Add(b);
        await db.SaveChangesAsync(Ct);
        return (c, b.Id);
    }

    private async Task UseBastionsAsync(long campaign)
    {
        await using var db = pg.NewContext();
        await db.Campaigns.Where(x => x.Id == campaign).ExecuteUpdateAsync(
            s => s.SetProperty(x => x.Edition, DndVersion.Edition2024).SetProperty(x => x.UsesBastions, true), Ct);
    }

    private async Task<long> Hero2024Async(long campaign, long user)
    {
        await using var db = pg.NewContext();
        var hero = new Hero(0, campaign, "Pip", DateTime.UtcNow) { UserId = user };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        return hero.Id;
    }

    private static BastionTurn Turn(int number) => new()
    {
        Number = number, Day = number * 7, Record = new BastionTurnRecord { Number = number, Day = number * 7 },
    };

    [Fact]
    public async Task Saving_the_plan_announces_Bastions_and_a_stale_save_nothing()
    {
        var (c, b) = await SeedBastionAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);
        var stale = (await Bastions().GetAsync(b, PlayerId))!;
        var row = (await Bastions().GetAsync(b, PlayerId))!;

        row.Name = "Fortress";
        (await Bastions().SaveAsync(row, PlayerId)).Should().BeNull();
        _live.Campaigns.Should().Equal(Msg(c, CampaignPart.Bastions, b));
        _live.Campaigns.Clear();

        stale.Name = "Late";
        (await Bastions().SaveAsync(stale, PlayerId)).Should().Be(BastionRepository.StaleMessage);
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Linking_and_unlinking_a_hero_announce_Bastions_and_a_repeat_nothing()
    {
        var (c, b) = await SeedBastionAsync();
        var hero = await Hero2024Async(c, PlayerId);
        using var _ = pg.Session.RunAsUser(PlayerId);

        (await Bastions().LinkHeroAsync(b, hero, PlayerId)).Should().Be(LinkResult.Ok);
        _live.Campaigns.Should().Equal(Msg(c, CampaignPart.Bastions, b));
        _live.Campaigns.Clear();

        (await Bastions().LinkHeroAsync(b, hero, PlayerId)).Should().Be(LinkResult.Ok, "already linked");
        _live.Campaigns.Should().BeEmpty();

        var current = (await Bastions().GetAsync(b, PlayerId))!;
        (await Bastions().UnlinkHeroAsync(b, hero, PlayerId, current.Version - 1)).Should().Be(LinkResult.Stale);
        _live.Campaigns.Should().BeEmpty();

        (await Bastions().UnlinkHeroAsync(b, hero, PlayerId)).Should().Be(LinkResult.Ok);
        _live.Campaigns.Should().Equal(Msg(c, CampaignPart.Bastions, b));
    }

    [Fact]
    public async Task Moving_a_Bastion_announces_the_old_and_the_new_campaign()
    {
        var (c1, b) = await SeedBastionAsync();
        var c2 = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        await UseBastionsAsync(c2);
        using var _ = pg.Session.RunAsUser(PlayerId);

        (await Bastions().SetCampaignAsync(b, c2, PlayerId)).Should().Be(LinkResult.Ok);
        _live.Campaigns.Should().BeEquivalentTo([Msg(c1, CampaignPart.Bastions, b), Msg(c2, CampaignPart.Bastions, b)]);
        _live.Campaigns.Clear();

        (await Bastions().SetCampaignAsync(b, null, PlayerId)).Should().Be(LinkResult.Ok);
        _live.Campaigns.Should().Equal(Msg(c2, CampaignPart.Bastions, b));
        _live.Campaigns.Clear();

        (await Bastions().SetCampaignAsync(b, c1, PlayerId)).Should().Be(LinkResult.Ok);
        _live.Campaigns.Should().Equal(Msg(c1, CampaignPart.Bastions, b));
        _live.Campaigns.Clear();

        (await Bastions().SetCampaignAsync(b, c1, PlayerId)).Should().Be(LinkResult.Ok, "no change");
        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Turns_announce_Bastions_for_the_owner_and_the_Co_DM()
    {
        var (c, b) = await SeedBastionAsync();
        var msg = Msg(c, CampaignPart.Bastions, b);

        using (pg.Session.RunAsUser(CoDmId))
        {
            var row = (await Bastions().GetAsync(b, CoDmId))!;
            row.Day = 7;
            (await Bastions().SaveTurnAsync(row, Turn(1), CoDmId, expectedDay: 0)).Should().BeNull();
            _live.Campaigns.Should().Equal(msg);
            _live.Campaigns.Clear();

            (await Bastions().AddTurnAsync(b, Turn(2), CoDmId)).Should().NotBeNull();
            _live.Campaigns.Should().Equal(msg);
        }
    }

    [Fact]
    public async Task Stores_and_gold_writes_announce_Bastions()
    {
        var (c, b) = await SeedBastionAsync();
        await using (var seed = pg.NewContext())
            await seed.Bastions.Where(x => x.Id == b).ExecuteUpdateAsync(
                s => s.SetProperty(x => x.Stores, [new StoreItem("Rope", 2)]).SetProperty(x => x.StoreGold, 50), Ct);
        var msg = Msg(c, CampaignPart.Bastions, b);
        using var _ = pg.Session.RunAsUser(PlayerId);

        (await Bastions().TakeFromStoresAsync(b, "Rope", PlayerId)).Error.Should().BeNull();
        _live.Campaigns.Should().Equal(msg);
        _live.Campaigns.Clear();

        await Bastions().ReturnToStoresAsync(b, "Rope", PlayerId);
        _live.Campaigns.Should().Equal(msg);
        _live.Campaigns.Clear();

        (await Bastions().SpendGoldAsync(b, 10, "Bribe", PlayerId)).Error.Should().BeNull();
        _live.Campaigns.Should().Equal(msg);
    }

    [Fact]
    public async Task Deleting_a_Bastion_announces_Bastions()
    {
        var (c, b) = await SeedBastionAsync();
        using var _ = pg.Session.RunAsUser(PlayerId);

        await Bastions().DeleteAsync(b, PlayerId);

        _live.Campaigns.Should().Equal(Msg(c, CampaignPart.Bastions, b));
    }

    [Fact]
    public async Task A_Bastion_in_no_campaign_announces_nothing()
    {
        using var _ = pg.Session.RunAsUser(PlayerId);
        var made = await Bastions().CreateAsync(PlayerId, "Solo");
        var row = (await Bastions().GetAsync(made.Id, PlayerId))!;
        row.Name = "Solo2";
        (await Bastions().SaveAsync(row, PlayerId)).Should().BeNull();
        (await Bastions().SpendGoldAsync(made.Id, 1, "x", PlayerId)).Error.Should().NotBeNull("no gold");
        await Bastions().DeleteAsync(made.Id, PlayerId);

        _live.Campaigns.Should().BeEmpty();
    }

    [Fact]
    public async Task Refused_Bastion_writes_announce_nothing()
    {
        var (c, b) = await SeedBastionAsync();
        var archived = await SeedCampaignAsync(pg, isPublic: false, archived: true);
        var hero = await Hero2024Async(c, PlayerId);

        using (pg.Session.RunAsUser(ViewerId))
        {
            var row = (await Bastions().GetAsync(b, ViewerId))!;
            row.Name = "Nope";
            (await Bastions().SaveAsync(row, ViewerId)).Should().Be(BastionRepository.NotFoundMessage);
            (await Bastions().AddTurnAsync(b, Turn(1), ViewerId)).Should().BeNull();
            (await Bastions().SaveTurnAsync(row, Turn(1), ViewerId, 0)).Should().Be(BastionRepository.NotFoundMessage);
            await Bastions().DeleteAsync(b, ViewerId);
        }
        using (pg.Session.RunAsUser(CoDmId))
        {
            (await Bastions().LinkHeroAsync(b, hero, CoDmId)).Should().Be(LinkResult.NotFound);
            (await Bastions().SetCampaignAsync(b, null, CoDmId)).Should().Be(LinkResult.NotFound);
            (await Bastions().TakeFromStoresAsync(b, "Rope", CoDmId)).Error.Should().Be(BastionRepository.NotFoundMessage);
            (await Bastions().SpendGoldAsync(b, 1, "x", CoDmId)).Error.Should().Be(BastionRepository.NotFoundMessage);
            await Bastions().DeleteAsync(b, CoDmId);
        }
        using (pg.Session.RunAsUser(PlayerId))
            (await Bastions().SetCampaignAsync(b, archived, PlayerId)).Should().Be(LinkResult.Frozen);

        _live.Campaigns.Should().BeEmpty();
    }
}
