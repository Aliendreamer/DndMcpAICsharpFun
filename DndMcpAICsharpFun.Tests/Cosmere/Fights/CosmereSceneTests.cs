using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere.Scenes;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Cosmere.Heroes;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Cosmere.Fights;

/// <summary>Conversations and endeavors: what a step counts.</summary>
public sealed class SceneRulesTests
{
    private static SceneState Do(SceneState scene, params SceneStep[] steps) => steps.Aggregate(scene, SceneRules.Apply);

    [Fact]
    public void An_NPC_resists_while_it_can_pay_the_whole_price()
    {
        var scene = Do(SceneState.Conversation, new AddTalker(" Warden ", 5), new AddTalker("Clerk", 2), new Resist(1, 4));

        using var scope = new AssertionScope();
        scene.Talkers.Should().Equal(new Talker(1, "Warden", 1, 5), new Talker(2, "Clerk", 2, 2));
        Do(scene, new Resist(1, 2)).Should().BeSameAs(scene, "one focus doesn't pay for two");
        Do(scene, new ChangeFocus(1, 9)).Talkers[0].Focus.Should().Be(5);
        Do(scene, new RemoveTalker(1), new AddTalker("Guard", 1)).Talkers.Select(t => t.Id).Should().Equal(2, 3);
        Do(scene, new AddTalker(" ", 3)).Should().BeSameAs(scene);
    }

    [Fact]
    public void An_endeavor_is_won_or_lost_at_its_numbers_and_a_wrong_count_goes_back()
    {
        var scene = Do(SceneState.Endeavor(3, 2), new Count(true, 1), new Count(false, 1), new Count(true, 2));

        using var scope = new AssertionScope();
        (scene.Successes, scene.Failures, scene.Won, scene.Lost).Should().Be((3, 1, true, false));
        Do(scene, new Count(true, -1)).Won.Should().BeFalse();
        Do(scene, new Count(false, 1)).Lost.Should().BeTrue();
        Do(scene, new SetNeeds(5, null)).Should().BeEquivalentTo(scene with { NeedSuccesses = 5, NeedFailures = null });
        Do(SceneState.Endeavor(null, 2), new Count(true, 50)).Won.Should().BeFalse("no number of successes ends it");
        Do(scene, new SetNeeds(0, 1)).Should().BeSameAs(scene);
    }
}

/// <summary>Who reads and changes the scenes of a campaign.</summary>
[Collection("postgres")]
public sealed class CosmereSceneTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly SessionWorld _w = new(pg);
    private readonly CosmereSceneRepository _repo = new(new TestDb(pg));
    private long _campaign;

    public async ValueTask InitializeAsync()
    {
        await _w.SeedUsersAsync();
        _campaign = await CosmereCampaign.SeedAsync(pg, CosmereWorld.Stormlight, null);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private Task<IReadOnlyList<CosmereScene>> SeenAsync(long by) => _w.AsAsync(by, () => _repo.InCampaignAsync(_campaign, Ct));

    private Task<string?> StepAsync(long by, long id, SceneStep step) => _w.AsAsync(by, () => _repo.StepAsync(_campaign, id, step, Ct));

    [Fact]
    public async Task Only_the_DMs_read_and_change_them_and_two_at_once_both_count()
    {
        (await _w.AsAsync(CoDmId, () => _repo.AddAsync(_campaign, "The gate", SceneState.Endeavor(9, 3), Ct))).Should().BeNull();
        var id = (await SeenAsync(OwnerId)).Single().Id;

        await Task.WhenAll(Enumerable.Range(0, 6).Select(i => StepAsync(i % 2 == 0 ? OwnerId : CoDmId, id, new Count(true, 1))));

        using var scope = new AssertionScope();
        (await SeenAsync(OwnerId)).Single().State.Successes.Should().Be(6);
        foreach (var other in new[] { PlayerId, ViewerId, StrangerId })
        {
            (await SeenAsync(other)).Should().BeEmpty();
            (await _w.AsAsync(other, () => _repo.AddAsync(_campaign, "Mine", SceneState.Conversation, Ct))).Should().Be(CosmereSceneRepository.NotAllowed);
            (await StepAsync(other, id, new Count(false, 1))).Should().Be(CosmereSceneRepository.NotAllowed);
            (await _w.AsAsync(other, () => _repo.DeleteAsync(_campaign, id, Ct))).Should().BeFalse();
        }

        (await SeenAsync(OwnerId)).Single().State.Failures.Should().Be(0);
        (await _w.AsAsync(OwnerId, () => _repo.DeleteAsync(_campaign, id, Ct))).Should().BeTrue();
    }

    [Fact]
    public async Task A_D_and_D_campaign_and_an_archived_one_take_none()
    {
        var dnd = await _w.CampaignAsync();
        await _w.AsAsync(OwnerId, () => _repo.AddAsync(_campaign, "The gate", SceneState.Conversation, Ct));
        var id = (await SeenAsync(OwnerId)).Single().Id;
        await using var db = pg.NewContext();
        await db.Campaigns.Where(c => c.Id == _campaign).ExecuteUpdateAsync(s => s.SetProperty(c => c.ArchivedAt, DateTime.UtcNow), Ct);

        using var scope = new AssertionScope();
        (await StepAsync(OwnerId, id, new AddTalker("Warden", 3))).Should().Be(CosmereSceneRepository.NotAllowed);
        (await _w.AsAsync(OwnerId, () => _repo.AddAsync(dnd, "The gate", SceneState.Conversation, Ct))).Should().Be(CosmereSceneRepository.NotAllowed);
    }
}