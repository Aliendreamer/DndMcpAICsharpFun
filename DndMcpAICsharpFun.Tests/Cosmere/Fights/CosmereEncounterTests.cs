using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere.Fights;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Cosmere.Heroes;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Cosmere.Fights;

/// <summary>The prepared fights of a Cosmere campaign: who reads and changes them, and what is refused.</summary>
[Collection("postgres")]
public sealed class CosmereEncounterTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static readonly EncounterFoe[] Foes = [new("a.hound", "Hound", 3), new("a.keeper", "Keeper", 1)];

    private readonly SessionWorld _w = new(pg);
    private readonly CosmereEncounterRepository _repo = new(new TestDb(pg), TimeProvider.System);
    private long _campaign;

    public async ValueTask InitializeAsync()
    {
        await _w.SeedUsersAsync();
        _campaign = await CosmereCampaign.SeedAsync(pg, CosmereWorld.Stormlight, null);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private Task<EncounterSaved> AddAsync(long by, long? campaign = null, string name = "At the ford", params EncounterFoe[] foes) =>
        _w.AsAsync(by, () => _repo.AddAsync(campaign ?? _campaign, name, foes.Length > 0 ? foes : Foes, Ct));

    private Task<IReadOnlyList<CosmereEncounter>> SeenAsync(long by) => _w.AsAsync(by, () => _repo.InCampaignAsync(_campaign, Ct));

    [Fact]
    public async Task Only_the_DMs_read_and_change_them()
    {
        (await AddAsync(CoDmId)).Problem.Should().BeNull();
        var mine = (await SeenAsync(OwnerId)).Should().ContainSingle().Which;

        using var scope = new AssertionScope();
        (mine.Name, mine.Foes.Count, mine.Foes[0]).Should().Be(("At the ford", 2, Foes[0]));
        foreach (var other in new[] { PlayerId, ViewerId, StrangerId })
        {
            (await SeenAsync(other)).Should().BeEmpty();
            (await AddAsync(other)).Problem.Should().Be(CosmereEncounterRepository.NotAllowed);
            (await _w.AsAsync(other, () => _repo.ChangeAsync(mine, "Mine", Foes, Ct))).Id.Should().BeNull();
            (await _w.AsAsync(other, () => _repo.DeleteAsync(_campaign, mine.Id, Ct))).Should().BeFalse();
        }

        (await SeenAsync(OwnerId)).Should().ContainSingle().Which.Name.Should().Be("At the ford");
        (await _w.AsAsync(OwnerId, () => _repo.DeleteAsync(_campaign, mine.Id, Ct))).Should().BeTrue();
        (await SeenAsync(CoDmId)).Should().BeEmpty();
    }

    [Fact]
    public async Task A_change_made_from_an_older_view_is_refused()
    {
        await AddAsync(OwnerId);
        var shown = (await SeenAsync(OwnerId)).Single();
        await _w.AsAsync(CoDmId, () => _repo.ChangeAsync(shown, "At the bridge", [Foes[1]], Ct));

        (await _w.AsAsync(OwnerId, () => _repo.ChangeAsync(shown, "At the gate", Foes, Ct))).Problem
            .Should().Be(CosmereEncounterRepository.Changed);

        var now = (await SeenAsync(OwnerId)).Single();
        (now.Name, now.Foes.Single()).Should().Be(("At the bridge", Foes[1]));
    }

    [Fact]
    public async Task What_a_fight_can_not_be_is_refused()
    {
        var dnd = await _w.CampaignAsync();

        using var scope = new AssertionScope();
        (await AddAsync(OwnerId, name: " ")).Problem.Should().Be(CosmereEncounterRepository.NoName);
        (await AddAsync(OwnerId, foes: [Foes[0] with { Count = 0 }])).Problem.Should().Be(CosmereEncounterRepository.BadFoes);
        (await AddAsync(OwnerId, foes: [Foes[0], Foes[0]])).Problem.Should().Be(CosmereEncounterRepository.BadFoes);
        (await AddAsync(OwnerId, campaign: dnd)).Problem.Should().Be(CosmereEncounterRepository.NotAllowed, "it is a D&D campaign");
        await using (var db = pg.NewContext())
        {
            await db.Campaigns.Where(c => c.Id == _campaign).ExecuteUpdateAsync(s => s.SetProperty(c => c.ArchivedAt, DateTime.UtcNow), Ct);
        }

        (await AddAsync(OwnerId)).Problem.Should().Be(CosmereEncounterRepository.NotAllowed, "the campaign is archived");
    }
}