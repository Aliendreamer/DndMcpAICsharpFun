using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Encounters;
using DndMcpAICsharpFun.Features.Encounters.Treasure;
using DndMcpAICsharpFun.Features.Live;
using DndMcpAICsharpFun.Tests.Encounters;
using DndMcpAICsharpFun.Tests.Persistence;
using DndMcpAICsharpFun.Tests.TestDoubles;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

using R = DndMcpAICsharpFun.Features.Encounters.EncounterLibraryRepository;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>The reward kept with an encounter and its campaign copy.</summary>
[Collection("postgres")]
public sealed class EncounterRewardTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly RecordingAnnouncer _live = new();

    private R Repo() => new(new TestDb(pg), TimeProvider.System, _live);

    public async ValueTask InitializeAsync() => await pg.ResetAsync();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static EncounterReward Reward(int gold = 30) => new(
        RewardKind.Hoard, new Coins(Silver: 5, Gold: gold), [new("Quartz", 50, 2)],
        [new("Cloak of Protection", true), new("Cloak of Protection", true), new("+1 Weapon", false)], "2014:goblin*3", true);

    private static EncounterDraft Draft(EncounterReward? reward, string name = "Ambush") => new(
        name, DndVersion.Edition2014, [new("goblin", "Goblin", 3, 0.25, 50)], Difficulty.Hard, Difficulty.Medium, 150, 300,
        null, null, [3, 3], Reward: reward);

    private static void Same(EncounterReward? actual, EncounterReward? expected, string why = "") =>
        actual.Should().BeEquivalentTo(expected, o => o.WithStrictOrdering(), why);

    private async Task<SavedEncounterView> SavedAsync()
    {
        using var _ = pg.Session.RunAsUser(OwnerId);
        return (await Repo().ListPageAsync(OwnerId, null, 1, R.PageSize, Ct)).Items.Single();
    }

    private async Task<CampaignEncounterView> CopyAsync(long campaignId)
    {
        using var _ = pg.Session.RunAsUser(OwnerId);
        return (await Repo().ListForCampaignAsync(campaignId, Ct)).Single();
    }

    private async Task<long> SaveAsync(EncounterReward? reward)
    {
        using var _ = pg.Session.RunAsUser(OwnerId);
        var saved = await Repo().SaveAsync(OwnerId, Draft(reward), Ct);
        saved.Error.Should().BeNull();
        return saved.Id!.Value;
    }

    private async Task<EncounterResult> SetAsync(long userId, long copyId, EncounterReward reward)
    {
        using var _ = pg.Session.RunAsUser(userId, isAdmin: userId == AdminId);
        return await Repo().SetCampaignRewardAsync(copyId, reward, Ct);
    }

    [Fact]
    public async Task A_save_keeps_the_drafts_reward_and_a_draft_without_one_leaves_it()
    {
        var id = await SaveAsync(Reward());
        Same((await SavedAsync()).Reward, Reward());

        using (pg.Session.RunAsUser(OwnerId)) (await Repo().UpdateAsync(id, Draft(null), Ct)).Error.Should().BeNull();
        Same((await SavedAsync()).Reward, Reward(), "no tables on file must not throw a reward away");

        using (pg.Session.RunAsUser(OwnerId))
            (await Repo().UpdateAsync(id, Draft(EncounterReward.Empty), Ct)).Error.Should().BeNull();
        var none = (await SavedAsync()).Reward;
        none.Should().NotBeNull("\"No reward\" is kept as such");
        none!.IsEmpty.Should().BeTrue();

        using (pg.Session.RunAsUser(OwnerId))
        {
            var bad = Draft(Reward() with { Coins = new Coins(Gold: -1) }, "Other");
            (await Repo().SaveAsync(OwnerId, bad, Ct)).Error.Should().NotBeNull();
            (await Repo().UpdateAsync(id, bad, Ct)).Error.Should().NotBeNull();
        }
    }

    [Fact]
    public async Task The_copy_has_the_reward_and_keeps_it_when_the_source_changes_or_goes()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var id = await SaveAsync(Reward());
        using (pg.Session.RunAsUser(OwnerId))
        {
            (await Repo().UseInCampaignAsync(OwnerId, id, c, Ct)).Error.Should().BeNull();
            await Repo().UpdateAsync(id, Draft(Reward(999)), Ct);
        }

        Same((await CopyAsync(c)).Reward, Reward());
        using (pg.Session.RunAsUser(OwnerId)) await Repo().DeleteAsync(id, Ct);
        Same((await CopyAsync(c)).Reward, Reward());
        (await CopyAsync(c)).RewardGivenAt.Should().BeNull();
    }

    [Fact]
    public async Task An_encounter_from_before_has_no_reward_and_one_that_cannot_be_read_stays_so_in_its_copy()
    {
        var c = await SeedCampaignAsync(pg, isPublic: false, archived: false);
        var id = await SaveAsync(null);
        (await SavedAsync()).Reward.Should().BeNull();

        await using (var db = pg.NewContext())
            await db.Database.ExecuteSqlAsync($$"""UPDATE "SavedEncounters" SET "Reward" = '{"Kind":"Hoard"}' WHERE "Id" = {{id}}""", Ct);
        (await SavedAsync()).Reward.Should().Be(EncounterReward.Unreadable);

        using (pg.Session.RunAsUser(OwnerId)) await Repo().UseInCampaignAsync(OwnerId, id, c, Ct);
        (await CopyAsync(c)).Reward.Should().Be(EncounterReward.Unreadable, "a copy must not turn it into \"No reward\"");
    }

    [Fact]
    public async Task Only_the_Owner_and_Co_DMs_change_a_copys_reward_until_it_is_given_or_fought_right_now()
    {
        var c = await SeedCampaignAsync(pg, isPublic: true, archived: false);
        var old = await SeedCampaignAsync(pg, isPublic: false, archived: true);
        var copy = await pg.EncounterAsync(c);
        var archived = await pg.EncounterAsync(old);

        foreach (var (user, gold) in new[] { (OwnerId, 1), (CoDmId, 2) })
        {
            (await SetAsync(user, copy, Reward(gold))).Error.Should().BeNull($"user {user}");
            Same((await CopyAsync(c)).Reward, Reward(gold));
        }

        _live.Campaigns.Should().Contain((c, CampaignPart.Encounters, (long?)copy));
        using (new AssertionScope())
        {
            foreach (var user in new[] { PlayerId, ViewerId, StrangerId, AdminId })
                (await SetAsync(user, copy, Reward(77))).Error.Should().NotBeNull($"user {user}");
            (await SetAsync(OwnerId, archived, Reward(77))).Error.Should().NotBeNull("an archived campaign");
            (await SetAsync(OwnerId, copy, Reward() with { Coins = new Coins(Gold: -1) })).Error.Should().NotBeNull();
        }

        // Past the page: the database itself refuses a player.
        using (pg.Session.RunAsUser(PlayerId))
        {
            await using var db = new TestDb(pg).CreateDbContext();
            (await db.Database.SqlQuery<string>($"SELECT app_encounter_reward_set({copy}, '{{}}'::jsonb) AS \"Value\"")
                .SingleAsync(Ct)).Should().Be("NotAllowed");
            (await db.Database.SqlQuery<string>($"SELECT app_encounter_reward_take({copy}) AS \"Value\"").SingleAsync(Ct))
                .Should().Be("NotAllowed");
        }

        var fight = await pg.FightOfAsync(c, copy, CombatStatus.Active);
        (await SetAsync(OwnerId, copy, Reward(77))).Error.Should().Be(R.RewardInFight);
        await using var owner = pg.NewContext();
        await owner.Combats.Where(x => x.Id == fight).ExecuteDeleteAsync(Ct);
        await owner.CampaignEncounters.Where(x => x.Id == copy)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.RewardGivenAt, DateTime.UtcNow), Ct);
        (await SetAsync(OwnerId, copy, Reward(77))).Error.Should().Be(R.RewardGiven);
        Same((await CopyAsync(c)).Reward, Reward(2));
    }
}