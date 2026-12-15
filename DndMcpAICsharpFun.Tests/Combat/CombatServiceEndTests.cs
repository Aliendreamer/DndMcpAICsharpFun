using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Auth;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Tests.Persistence;

namespace DndMcpAICsharpFun.Tests.Combat;

[Collection("postgres")]
public sealed class CombatServiceEndTests(PostgresFixture pg) : IAsyncLifetime
{
    private readonly CombatRepository _combats = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly HeroRepository _heroes = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly CampaignLogRepository _log = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly CampaignRepository _campaigns = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly UserRepository _users = new(new TestDb(pg), TimeProvider.System);

    private CombatService NewService() =>
        new(_combats, _heroes, _log, new DiceRoller(new SystemRandomSource()));

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    [Fact]
    public async Task EndCombat_writes_back_approved_hp_and_drops_breadcrumb()
    {
        var userId = await _users.CreateAsync("dm", TestContext.Current.CancellationToken);
        using var _ = pg.Session.RunAsUser(userId);
        var campaignId = await _campaigns.CreateAsync(userId, "Camp", "");
        var heroId = await _heroes.CreateAsync(campaignId, "Aria");
        await _heroes.SaveSnapshotAsync(userId, heroId, 1, "S1",
            new CharacterSheet { MaxHitPoints = 12, CurrentHitPoints = 12, ArmorClass = 15 });
        var combatId = (await _combats.StartAsync(userId, campaignId, "Goblin Ambush", DndVersion.Edition2014))!.Value;
        await NewService().DraftPartyAsync(combatId, campaignId, userId);
        var aria = (await _combats.GetCombatantsAsync(combatId, campaignId, userId)).Single();

        await NewService().EndCombatAsync(combatId, campaignId, userId,
            new Dictionary<long, int> { [aria.Id] = 4 });

        // A NEW snapshot is appended with the approved HP; the original snapshot is preserved.
        var snapshots = await _heroes.GetSnapshotsAsync(userId, heroId);
        snapshots.Should().HaveCountGreaterThanOrEqualTo(2);
        var hero = await _heroes.GetByIdAsync(heroId);
        hero!.LatestSnapshot!.Sheet.CurrentHitPoints.Should().Be(4);

        // The combat is ended and a breadcrumb is in the log.
        (await _combats.GetActiveAsync(campaignId, userId)).Should().BeNull();
        var entries = await _log.GetByCampaignAsync(campaignId, userId);
        entries.Should().ContainSingle(e => e.Kind == CampaignLogKind.Combat);
    }

    [Fact]
    public async Task EndCombat_saves_the_dms_hp_on_another_players_hero_and_nothing_else()
    {
        var c = await Campaign.CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: false, archived: false);
        long pip;
        await using (var db = pg.NewContext())
        {
            var hero = new Hero(0, c, "Pip", DateTime.UtcNow) { UserId = Campaign.CampaignAccessWorld.PlayerId };
            db.Heroes.Add(hero);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
            db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 0, "Created", 1, DateTime.UtcNow,
                new CharacterSheet { MaxHitPoints = 12, CurrentHitPoints = 12, Strength = 17, Race = "Gnome" }));
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
            pip = hero.Id;
        }
        var owner = Campaign.CampaignAccessWorld.OwnerId;
        using var _ = pg.Session.RunAsUser(owner);
        var combatId = (await _combats.StartAsync(owner, c, "Ambush", DndVersion.Edition2014))!.Value;
        await NewService().DraftPartyAsync(combatId, c, owner);
        var combatant = (await _combats.GetCombatantsAsync(combatId, c, owner)).Single();

        var skipped = await NewService().EndCombatAsync(combatId, c, owner, new Dictionary<long, int> { [combatant.Id] = 3 });

        skipped.Should().BeEmpty();
        var latest = (await _heroes.GetByIdAsync(pip))!.LatestSnapshot!;
        latest.SessionLabel.Should().Be("Post-combat: Ambush");
        latest.Sheet.Should().BeEquivalentTo(
            new CharacterSheet { MaxHitPoints = 12, CurrentHitPoints = 3, Strength = 17, Race = "Gnome" });
        (await _combats.GetActiveAsync(c, owner)).Should().BeNull();

        // The DM still can't change the sheet itself, and an ended fight can't be used to set HP again.
        var edit = () => _heroes.SaveSnapshotAsync(owner, pip, 1, "DM edit", new CharacterSheet());
        await edit.Should().ThrowAsync<UnauthorizedAccessException>();
        (await _heroes.SaveFightHpAsync(combatant.Id, 1)).Should().BeFalse();
    }

    [Theory]
    [InlineData(Campaign.CampaignAccessWorld.CoDmId, true)]
    [InlineData(Campaign.CampaignAccessWorld.PlayerId, false)]
    [InlineData(Campaign.CampaignAccessWorld.ViewerId, false)]
    [InlineData(Campaign.CampaignAccessWorld.StrangerId, false)]
    public async Task SaveFightHp_is_for_the_owner_and_co_dm_only(long caller, bool allowed)
    {
        var c = await Campaign.CampaignAccessWorld.SeedCampaignAsync(pg, isPublic: true, archived: false);
        await using (var db = pg.NewContext())
        {
            var hero = new Hero(0, c, "Pip", DateTime.UtcNow) { UserId = Campaign.CampaignAccessWorld.OwnerId };
            db.Heroes.Add(hero);
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
            db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 0, "Created", 1, DateTime.UtcNow, new CharacterSheet { CurrentHitPoints = 12 }));
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }
        long combatantId;
        var owner = Campaign.CampaignAccessWorld.OwnerId;
        using (pg.Session.RunAsUser(owner))
        {
            var combatId = (await _combats.StartAsync(owner, c, "Ambush", DndVersion.Edition2014))!.Value;
            await NewService().DraftPartyAsync(combatId, c, owner);
            combatantId = (await _combats.GetCombatantsAsync(combatId, c, owner)).Single().Id;
        }

        using var _ = pg.Session.RunAsUser(caller);
        (await _heroes.SaveFightHpAsync(combatantId, 3)).Should().Be(allowed);
    }

    [Fact]
    public async Task EndCombat_does_not_write_back_for_a_combatant_without_a_hero()
    {
        var userId = await _users.CreateAsync("dm", TestContext.Current.CancellationToken);
        using var _ = pg.Session.RunAsUser(userId);
        var campaignId = await _campaigns.CreateAsync(userId, "Camp", "");
        var combatId = (await _combats.StartAsync(userId, campaignId, "Brawl", DndVersion.Edition2014))!.Value;
        await NewService().AddManualAsync(combatId, campaignId, userId, "Thug", 11, 12, isPlayer: true, initiativeModifier: 0);
        var thug = (await _combats.GetCombatantsAsync(combatId, campaignId, userId)).Single();

        await NewService().EndCombatAsync(combatId, campaignId, userId,
            new Dictionary<long, int> { [thug.Id] = 0 });

        (await _combats.GetActiveAsync(campaignId, userId)).Should().BeNull(); // still ends
        var entries = await _log.GetByCampaignAsync(campaignId, userId);
        entries.Should().ContainSingle(e => e.Kind == CampaignLogKind.Combat);
    }
}