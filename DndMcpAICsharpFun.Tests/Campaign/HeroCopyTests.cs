using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Members;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>Copying a saved version of an own hero into another campaign, as the app's own database login.</summary>
[Collection("postgres")]
public sealed class HeroCopyTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private readonly HeroRepository _heroes = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private readonly CampaignRepository _campaigns = new(new TestDb(pg), TimeProvider.System, pg.Gate);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static CharacterSheet Sheet(int level, int maxHp) => new()
    {
        Classes = [new ClassLevel { Class = "Sorcerer", Level = level }],
        MaxHitPoints = maxHp,
        CurrentHitPoints = maxHp,
        Equipment = [$"Item of level {level}"],
    };

    private async Task<long> CampaignAsync(long owner, DndVersion edition = DndVersion.Edition2014)
    {
        using var _ = pg.Session.RunAsUser(owner);
        return await _campaigns.CreateAsync(owner, "World", "", edition: edition);
    }

    // The player's hero in the first campaign: saved at level 3, then at level 5, and wounded since.
    private async Task<(long Campaign, long Hero, long Old, long Newest)> WoundedAsync()
    {
        var campaign = await CampaignAsync(OwnerId);
        await pg.MemberAsync(campaign, PlayerId, CampaignRole.Player);
        using var _ = pg.Session.RunAsUser(PlayerId);
        var hero = await _heroes.CreatePracticeAsync(PlayerId, "Mira", DndVersion.Edition2014, Sheet(3, 20));
        (await _heroes.MoveToCampaignAsync(hero, campaign, PlayerId)).Should().Be(MoveResult.Moved);
        await _heroes.SaveSnapshotAsync(PlayerId, hero, 2, "After the crypt", Sheet(5, 32));
        await using var db = pg.NewContext();
        var state = await db.HeroStates.AsTracking().SingleAsync(s => s.HeroId == hero, Ct);
        state.CurrentHp = 7;
        state.UsedSlots = [2, 1, 0, 0, 0, 0, 0, 0, 0];
        state.SpentHitDice = new() { [6] = 2 };
        state.Exhaustion = 1;
        state.Coins = new Coins(Gold: 12, Copper: 3);
        state.UsedFeatures = new() { ["sorcerer.sorcery-points"] = new(3) };
        state.OwnCounters = [new OwnCounter("a1", "Moon Blessing", 2, new(), new(All: true), 2)];
        await db.SaveChangesAsync(Ct);
        var versions = await _heroes.GetSnapshotsAsync(PlayerId, hero);
        return (campaign, hero, versions.Single(v => v.Level == 3).Id, versions.Single(v => v.Level == 5).Id);
    }

    private async Task<long> TargetAsync(CampaignRole role = CampaignRole.Player, DndVersion edition = DndVersion.Edition2014)
    {
        var target = await CampaignAsync(CoDmId, edition);
        await pg.MemberAsync(target, PlayerId, role);
        return target;
    }

    private async Task<int> HeroCountAsync(long campaign)
    {
        using var _ = pg.Session.EnterSystemMode("test: count heroes");
        await using var db = pg.NewContext();
        return await db.Heroes.CountAsync(h => h.CampaignId == campaign, Ct);
    }

    [Fact]
    public async Task The_newest_version_becomes_a_fresh_hero_and_the_original_stays()
    {
        var (campaign, hero, _, newest) = await WoundedAsync();
        var target = await TargetAsync();
        using (pg.Session.RunAsUser(OwnerId))
        {
            await using var db = new TestDb(pg).CreateDbContext();
            await db.Database.ExecuteSqlAsync(
                $"""UPDATE "HeroStates" SET "Conditions" = '["Poisoned"]' WHERE "HeroId" = {hero}""", Ct);
        }
        using var user = pg.Session.RunAsUser(PlayerId);

        var result = await _heroes.CopyToCampaignAsync(newest, target, "  Mira  ", PlayerId);

        result.Refusal.Should().Be(HeroCopyRefusal.None);
        var (copy, edition) = (await _heroes.GetForUserAsync(result.HeroId!.Value, PlayerId))!.Value;
        (copy.Name, copy.CampaignId, copy.UserId, edition).Should().Be(("Mira", target, PlayerId, DndVersion.Edition2014));
        copy.LatestSnapshot!.Sheet.Equipment.Should().Equal("Item of level 5");
        copy.State!.CurrentHp.Should().Be(32);
        copy.State.UsedSlots.Should().OnlyContain(used => used == 0);
        copy.State.SpentHitDice.Should().BeEmpty();
        copy.State.Exhaustion.Should().Be(0);
        copy.State.Coins.Should().Be(new Coins(Gold: 12, Copper: 3));
        copy.State.Conditions.Should().BeEmpty();
        copy.State.UsedFeatures.Should().BeEmpty();
        copy.State.OwnCounters.Should().Equal(new OwnCounter("a1", "Moon Blessing", 2, new(), new(All: true), 0));

        var original = (await _heroes.GetForUserAsync(hero, PlayerId))!.Value.Hero;
        (original.CampaignId, original.State!.CurrentHp, original.State.Exhaustion).Should().Be((campaign, 7, 1));
        original.State.OwnCounters.Should().ContainSingle().Which.Used.Should().Be(2);
        (await _heroes.GetSnapshotsAsync(PlayerId, hero)).Should().HaveCount(2);
    }

    [Fact]
    public async Task An_older_version_is_copied_as_it_was_with_one_version_of_history()
    {
        var (_, _, old, _) = await WoundedAsync();
        var target = await TargetAsync();
        using var user = pg.Session.RunAsUser(PlayerId);

        var result = await _heroes.CopyToCampaignAsync(old, target, "Young Mira", PlayerId);

        var version = (await _heroes.GetSnapshotsAsync(PlayerId, result.HeroId!.Value)).Should().ContainSingle().Subject;
        (version.Level, version.SessionLabel).Should().Be((3, HeroRepository.CopiedLabel));
    }

    [Fact]
    public async Task A_hero_of_an_archived_campaign_can_still_be_copied_by_its_owner()
    {
        var (campaign, _, _, newest) = await WoundedAsync();
        var target = await TargetAsync();
        await ArchiveAsync(campaign);
        using var user = pg.Session.RunAsUser(PlayerId);

        (await _heroes.CopyToCampaignAsync(newest, target, "Mira", PlayerId)).Refusal.Should().Be(HeroCopyRefusal.None);
    }

    [Fact]
    public async Task Someone_elses_hero_is_not_found()
    {
        var (_, _, _, newest) = await WoundedAsync();

        // The DM of the hero's campaign, and a stranger.
        foreach (var user in new[] { OwnerId, StrangerId })
        {
            var own = await CampaignAsync(user);

            using (pg.Session.RunAsUser(user))
                (await _heroes.CopyToCampaignAsync(newest, own, "Mira", user))
                    .Should().Be(new HeroCopyResult(null, HeroCopyRefusal.NotFound), $"the hero is not user {user}'s");

            (await HeroCountAsync(own)).Should().Be(0);
        }
    }

    [Fact]
    public async Task A_target_that_does_not_take_the_hero_is_refused_with_its_reason()
    {
        var (_, _, _, newest) = await WoundedAsync();
        var viewer = await TargetAsync(CampaignRole.Viewer);
        var foreign = await CampaignAsync(CoDmId);
        var newer = await TargetAsync(edition: DndVersion.Edition2024);
        var archived = await TargetAsync();
        await ArchiveAsync(archived);

        using (pg.Session.RunAsUser(PlayerId))
        {
            async Task<HeroCopyRefusal> Into(long target, string name = "Mira") =>
                (await _heroes.CopyToCampaignAsync(newest, target, name, PlayerId)).Refusal;

            (await Into(viewer)).Should().Be(HeroCopyRefusal.NotFound);
            (await Into(foreign)).Should().Be(HeroCopyRefusal.NotFound);
            (await Into(newer)).Should().Be(HeroCopyRefusal.EditionMismatch);
            (await Into(archived)).Should().Be(HeroCopyRefusal.Frozen);
            (await Into(newer, "   ")).Should().Be(HeroCopyRefusal.BadName);
            (await Into(newer, new string('x', HeroJson.MaxNameLength + 1))).Should().Be(HeroCopyRefusal.BadName);
        }

        foreach (var target in new[] { viewer, foreign, newer, archived })
            (await HeroCountAsync(target)).Should().Be(0);
    }

    private async Task ArchiveAsync(long campaign)
    {
        using var _ = pg.Session.EnterSystemMode("test: archive");
        await using var db = pg.NewContext();
        await db.Campaigns.Where(c => c.Id == campaign)
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.ArchivedAt, DateTime.UtcNow), Ct);
    }
}
