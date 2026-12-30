using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Persistence;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Cosmere.Heroes;

/// <summary>Cosmere heroes in a campaign: the rules about who plays which hero are the ones of a D&amp;D campaign.</summary>
[Collection("postgres")]
public sealed class CosmereHeroPlaceTests(PostgresFixture pg) : IAsyncLifetime
{
    private static readonly HeroValues Full = new(9, 5, 0, 12.4m);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly SessionWorld _w = new(pg);
    private readonly CosmereHeroRepository _repo = new(new TestDb(pg), TimeProvider.System);
    private readonly HeroPlaceRepository _places = new(new TestDb(pg));
    private readonly HeroRepository _heroes = new(new TestDb(pg), TimeProvider.System, pg.Gate);
    private long _campaign;

    public async ValueTask InitializeAsync()
    {
        await _w.SeedUsersAsync();
        _campaign = await CosmereCampaign.SeedAsync(pg, CosmereWorld.Mistborn, 1);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private Task<long> HeroAsync(string name, long owner = PlayerId, int? era = 1, CosmereWorld world = CosmereWorld.Mistborn) =>
        _w.AsAsync(owner, () => _repo.CreateAsync(
            owner, name, world, era, MadeUpRulebook.Hero() with { StartingPath = "Walker" }, Full, Ct));

    private Task<HeroChangeResult> BringAsync(long hero, long owner = PlayerId) =>
        _w.AsAsync(owner, () => _places.ChangeAsync(_campaign, hero, Ct));

    private Task<HeroChangeResult> MarkAsync(long hero, bool alive) =>
        _w.AsAsync(CoDmId, () => _places.MarkAsync(_campaign, hero, alive, Ct));

    private async Task<IReadOnlyList<(string Name, HeroStanding Standing)>> PartyAsync(long reader) =>
        [.. (await _w.AsAsync(reader, () => _repo.InCampaignAsync(_campaign, Ct))).Select(h => (h.Hero.Name, h.Hero.Standing))];

    [Fact]
    public async Task A_first_hero_joins_at_once_and_the_DM_allows_the_second()
    {
        var tarn = await HeroAsync("Tarn");
        var mira = await HeroAsync("Mira");
        var later = await HeroAsync("Later", era: 2);
        var elsewhere = await HeroAsync("Elsewhere", era: null, world: CosmereWorld.Stormlight);
        var dnd = await _w.AsAsync(PlayerId, () =>
            _heroes.CreatePracticeAsync(PlayerId, "Bram", DndVersion.Edition2014, new CharacterSheet()));

        using var scope = new AssertionScope();
        (await _w.AsAsync(PlayerId, () => _repo.FreeForAsync(PlayerId, _campaign, Ct))).Select(h => h.Hero.Name)
            .Should().Equal(["Mira", "Tarn"], "only what fits the campaign is offered");
        foreach (var wrong in new[] { later, elsewhere, dnd })
            (await BringAsync(wrong)).Should().Be(HeroChangeResult.EditionMismatch);

        (await BringAsync(tarn)).Should().Be(HeroChangeResult.Changed);
        (await BringAsync(mira)).Should().Be(HeroChangeResult.Asked);
        var request = (await _w.AsAsync(OwnerId, () => _places.RequestsAsync(_campaign, Ct))).Should().ContainSingle().Which;
        (request.HeroId, request.Name, request.Level).Should().Be((mira, "Mira", 1));
        request.Classes.Should().ContainSingle().Which.Class.Should().Be("Walker");

        (await _w.AsAsync(OwnerId, () => _places.AnswerAsync(_campaign, PlayerId, mira, true, Ct))).Should().Be(HeroChangeResult.Changed);
        (await PartyAsync(ViewerId)).Should().BeEquivalentTo([("Tarn", HeroStanding.Former), ("Mira", HeroStanding.Active)]);
        (await PartyAsync(StrangerId)).Should().BeEmpty();
    }

    [Fact]
    public async Task A_dead_hero_changes_no_more_and_is_raised_with_some_health()
    {
        var tarn = await HeroAsync("Tarn");
        await BringAsync(tarn);
        await _w.AsAsync(PlayerId, () => _repo.ChangeAsync(tarn, v => v with { Health = 0 }, Ct));

        using var scope = new AssertionScope();
        (await MarkAsync(tarn, alive: false)).Should().Be(HeroChangeResult.Changed);
        (await _w.AsAsync(PlayerId, () => _repo.ChangeAsync(tarn, v => v with { Health = 5 }, Ct))).Should().BeNull("it is dead");
        (await _w.AsAsync(PlayerId, () => _places.PlaceAsync(_campaign, Ct))).Should().Be(HeroPlace.Free);

        (await MarkAsync(tarn, alive: true)).Should().Be(HeroChangeResult.Changed);
        var raised = (await _w.AsAsync(PlayerId, () => _repo.GetAsync(tarn, Ct)))!;
        (raised.Hero.Standing, raised.State.Health).Should().Be((HeroStanding.Active, 1));
    }

    [Fact]
    public async Task A_hero_taken_out_keeps_its_world_and_the_DM_allows_the_next()
    {
        var tarn = await HeroAsync("Tarn");
        await BringAsync(tarn);

        using var scope = new AssertionScope();
        (await _w.AsAsync(OwnerId, () => _heroes.MoveOutAsync(tarn, OwnerId))).Should().Be(MoveResult.NotFound, "it is not theirs");
        (await _w.AsAsync(PlayerId, () => _heroes.MoveOutAsync(tarn, PlayerId))).Should().Be(MoveResult.Moved);

        var home = (await _w.AsAsync(PlayerId, () => _repo.GetAsync(tarn, Ct)))!.Hero;
        (home.CampaignId, home.World, home.Era).Should().Be((null, CosmereWorld.Mistborn, 1));
        (await _w.AsAsync(PlayerId, () => _places.PlaceAsync(_campaign, Ct))).Should().Be(HeroPlace.NeedsYes);
        (await BringAsync(tarn)).Should().Be(HeroChangeResult.Asked);
    }

    [Fact]
    public async Task A_copy_starts_full_in_another_campaign_with_a_free_place_and_the_original_stays()
    {
        using var book = new MadeUpHandbook();
        var books = book.Heroes(_repo);
        var here = await CosmereCampaign.SeedAsync(pg, CosmereWorld.Stormlight, null);
        var there = await CosmereCampaign.SeedAsync(pg, CosmereWorld.Stormlight, null);
        var tarn = await HeroAsync("Tarn", era: null, world: CosmereWorld.Stormlight);
        await _w.AsAsync(PlayerId, () => _places.ChangeAsync(here, tarn, Ct));
        await _w.AsAsync(PlayerId, () => _repo.ChangeAsync(tarn, v => v with { Health = 1, Money = 7 }, Ct));
        var original = (await _w.AsAsync(PlayerId, () => _repo.GetAsync(tarn, Ct)))!;
        Task<HeroMade> CopyAsync(long user, long campaign) =>
            _w.AsAsync(user, () => books.CopyAsync(user, tarn, original.Version.Id, campaign, "Young Tarn", Ct));

        using var scope = new AssertionScope();
        (await CopyAsync(OwnerId, there)).HeroId.Should().BeNull("only the hero's owner copies it");
        (await CopyAsync(PlayerId, _campaign)).HeroId.Should().BeNull("that campaign is of another world");
        var made = await CopyAsync(PlayerId, there);
        made.HeroId.Should().NotBeNull();
        (await CopyAsync(PlayerId, there)).HeroId.Should().BeNull("the place is taken now");

        var copy = (await _w.AsAsync(PlayerId, () => _repo.GetAsync(made.HeroId!.Value, Ct)))!;
        (copy.Hero.Name, copy.Hero.CampaignId, copy.State.Health, copy.State.Money).Should().Be(("Young Tarn", there, 9, 7m));
        copy.Version.Sheet.Should().BeEquivalentTo(original.Version.Sheet);
        (await _w.AsAsync(PlayerId, () => _repo.GetAsync(tarn, Ct)))!.Should().BeEquivalentTo(original);
    }

    [Fact]
    public async Task A_player_joins_the_session_with_their_hero()
    {
        _w.Clock.SetUtcNow(TimeProvider.System.GetUtcNow()); // the database judges a session's age with its own clock
        var tarn = await HeroAsync("Tarn");
        await BringAsync(tarn);
        var session = await _w.RunAsync(_campaign);
        var attendance = new AttendanceRepository(new TestDb(pg));

        (await _w.AsAsync(PlayerId, () => attendance.JoinAsync(_campaign, session.Id, [tarn], Ct))).Should().Be(AttendanceResult.Saved);

        (await _w.AsAsync(OwnerId, () => attendance.HeroIdsAsync(_campaign, Ct))).Should().BeEquivalentTo([tarn]);
    }
}