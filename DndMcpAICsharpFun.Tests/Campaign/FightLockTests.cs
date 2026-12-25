using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Dice;
using DndMcpAICsharpFun.Features.LevelUp;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;

using Npgsql;

using NSubstitute;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>Nothing about a hero in a running fight is changed from outside the fight, by nobody.</summary>
[Collection("postgres")]
public sealed class FightLockTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static readonly UsesBack None = new(), All = new(All: true);

    private readonly CombatRepository _combats = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly HeroRepository _heroes = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly HeroSpellLoadoutRepository _loadouts = new(new TestDb(pg), TimeProvider.System);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private HeroStateRepository States() => new(
        new TestDb(pg), Substitute.For<IClassDataSource>(), new FixedFeatureUses(), new CryptoRandomSource(),
        TimeProvider.System);

    private async Task<long> HeroAsync(long campaignId, long userId)
    {
        await using var db = pg.NewContext();
        var hero = new Hero(0, campaignId, "Hero " + userId, DateTime.UtcNow) { UserId = userId };
        db.Heroes.Add(hero);
        await db.SaveChangesAsync(Ct);
        db.HeroSnapshots.Add(new HeroSnapshot(0, hero.Id, 1, "L", 2, DateTime.UtcNow, new CharacterSheet
        {
            MaxHitPoints = 20,
            CurrentHitPoints = 20,
            SpellsKnown = ["Bless", "Shield"],
            SpellSlots = [2, 0, 0, 0, 0, 0, 0, 0, 0],
        }));
        await db.SaveChangesAsync(Ct);
        return hero.Id;
    }

    /// <summary>A running fight with the campaign's heroes of now.</summary>
    private async Task<long> FightAsync(long campaignId)
    {
        using var _ = pg.Session.RunAsUser(OwnerId);
        var combat = (await _combats.StartAsync(OwnerId, campaignId, "Ambush", DndVersion.Edition2014))!.Value;
        await new CombatService(
                _combats, _heroes, new CampaignLogRepository(new TestDb(pg), TimeProvider.System, pg.Gate),
                new DiceRoller(new CryptoRandomSource()),
                new global::DndMcpAICsharpFun.Features.Campaigns.Sessions.AttendanceRepository(new TestDb(pg)))
            .DraftPartyAsync(combat, campaignId, OwnerId);
        return combat;
    }

    private Task SaveAsync(long userId, long heroId) =>
        _heroes.SaveSnapshotAsync(userId, heroId, 0, "Edited", new CharacterSheet { MaxHitPoints = 20, Equipment = ["Greataxe"] });

    private async Task<int> VersionsAsync(long heroId)
    {
        await using var db = pg.NewContext();
        return await db.HeroSnapshots.CountAsync(s => s.HeroId == heroId, Ct);
    }

    [Fact]
    public async Task The_sheet_of_a_hero_in_a_fight_is_locked_for_its_player_and_the_dms_until_the_fight_ends()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var players = await HeroAsync(c, PlayerId);
        var owners = await HeroAsync(c, OwnerId);
        var combat = await FightAsync(c);
        var late = await HeroAsync(c, CoDmId); // in the campaign, not in the fight

        foreach (var (user, hero) in new[] { (PlayerId, players), (OwnerId, owners), (CoDmId, owners) })
        {
            using var _ = pg.Session.RunAsUser(user);
            var save = () => SaveAsync(user, hero);
            await save.Should().ThrowAsync<HeroInFightException>($"user {user}");
            (await VersionsAsync(hero)).Should().Be(1);
        }

        using (pg.Session.RunAsUser(CoDmId)) await SaveAsync(CoDmId, late);
        (await VersionsAsync(late)).Should().Be(2, "that hero does not fight");

        await using (var db = pg.NewContext())
        {
            await db.Combats.Where(x => x.Id == combat)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, CombatStatus.Ended), Ct);
        }

        using (pg.Session.RunAsUser(PlayerId)) await SaveAsync(PlayerId, players);
        (await VersionsAsync(players)).Should().Be(2);
    }

    [Fact]
    public async Task A_hero_taken_out_of_the_fight_can_be_changed_again()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await HeroAsync(c, PlayerId);
        await FightAsync(c);
        await using (var db = pg.NewContext()) await db.Combatants.Where(x => x.HeroId == hero).ExecuteDeleteAsync(Ct);

        using var _ = pg.Session.RunAsUser(PlayerId);
        await SaveAsync(PlayerId, hero);

        (await VersionsAsync(hero)).Should().Be(2);
    }

    [Fact]
    public async Task Coins_own_counters_loadouts_and_deleting_wait_and_what_the_fight_uses_up_does_not()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await HeroAsync(c, PlayerId);
        long loadout;
        using (pg.Session.RunAsUser(PlayerId))
        {
            loadout = (await _loadouts.CreateAsync(hero, "Town", ["Bless"], Ct)).Id!.Value;
            await States().StepAsync(hero, new HeroStep.AddCoins(Coin.Gold, 10), Ct);
            await States().StepAsync(hero, new HeroStep.AddOwnCounter("Luck", 3, None, All), Ct);
        }
        await FightAsync(c);
        var own = (await pg.HeroStateAsync(hero)).OwnCounters.Single().Id;

        using var scope = new AssertionScope();
        foreach (var user in new[] { PlayerId, OwnerId })
        {
            using var _ = pg.Session.RunAsUser(user);
            foreach (var step in new HeroStep[]
                     {
                         new HeroStep.AddCoins(Coin.Gold, 1), new HeroStep.TakeCoins(Coin.Gold, 1),
                         new HeroStep.AddOwnCounter("More", 1, None, All),
                         new HeroStep.ChangeOwnCounter(own, "Luck", 9, None, All),
                         new HeroStep.RemoveOwnCounter(own),
                     })
            {
                (await States().StepAsync(hero, step, Ct)).Refusal.Should().Be(StepRefusal.InFight, $"{step} by user {user}");
            }

            foreach (var step in new HeroStep[] { new HeroStep.SpendSlot(1), new HeroStep.SpendUse(own) })
                (await States().StepAsync(hero, step, Ct)).Refusal.Should().Be(StepRefusal.None, $"{step} by user {user}");
        }

        using (pg.Session.RunAsUser(PlayerId))
        {
            (await _loadouts.CreateAsync(hero, "Camp", ["Shield"], Ct)).Error.Should().Be(HeroInFightException.Text);
            (await _loadouts.SetSpellsAsync(loadout, ["Shield"], Ct)).Error.Should().Be(HeroInFightException.Text);
            (await _loadouts.ActivateAsync(loadout, Ct)).Error.Should().Be(HeroInFightException.Text);
            (await _loadouts.DeleteAsync(loadout, Ct)).Error.Should().Be(HeroInFightException.Text);
            (await _heroes.DeleteAsync(hero, PlayerId)).Should().Be(HeroDeleteResult.InFight);
        }

        var state = await pg.HeroStateAsync(hero);
        state.Coins.Of(Coin.Gold).Should().Be(10);
        state.OwnCounters.Should().ContainSingle().Which.Max.Should().Be(3);
        (await VersionsAsync(hero)).Should().Be(1, "the refused delete took nothing with it");
    }

    [Fact]
    public async Task The_database_refuses_a_new_version_by_sql_too()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var hero = await HeroAsync(c, PlayerId);
        await FightAsync(c);

        using var _ = pg.Session.RunAsUser(PlayerId);
        await using var db = new TestDb(pg).CreateDbContext();
        var change = () => db.Database.ExecuteSqlAsync(
            $"""UPDATE "HeroSnapshots" SET "CharacterJson" = "CharacterJson" WHERE "HeroId" = {hero}""", Ct);

        (await change.Should().ThrowAsync<PostgresException>()).Which.ConstraintName.Should().Be("Hero_in_fight");
    }

    [Fact]
    public async Task Edition_and_encumbrance_wait_for_the_end_of_the_fight()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var campaigns = new CampaignRepository(new TestDb(pg), TimeProvider.System, pg.Gate);
        await FightAsync(c);

        using var _ = pg.Session.RunAsUser(OwnerId);
        (await campaigns.TrySetUsesEncumbranceAsync(c, OwnerId, true)).Should().Be(OwnerEditResult.BlockedByFight);
        (await campaigns.TrySetBooksAsync(c, OwnerId, DndVersion.Edition2024, [])).Should().Be(OwnerEditResult.BlockedByFight);
        (await campaigns.TrySetBooksAsync(c, OwnerId, DndVersion.Edition2014, [])).Should().Be(OwnerEditResult.Ok, "books are no rule of the fight");
    }
}