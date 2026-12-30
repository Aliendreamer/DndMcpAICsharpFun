using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Cosmere.Fights;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;
using DndMcpAICsharpFun.Features.Cosmere.Play;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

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
    public async Task A_hero_that_leaves_loses_its_open_rest_and_healed_injuries_and_no_day_heals_the_rest()
    {
        var tarn = await HeroAsync("Tarn");
        await BringAsync(tarn);
        await using (var db = pg.NewContext())
        {
            await db.Campaigns.Where(c => c.Id == _campaign).ExecuteUpdateAsync(s => s.SetProperty(c => c.Day, 40), Ct);
            var play = HeroPlay.None with
            {
                Rest = new OpenRest(6, 4),
                Injuries = [Injury("healed", 30, 5), Injury("open", 38, 5), Injury("lasting", 38, null)],
            };
            await db.CosmereHeroStates.Where(s => s.HeroId == tarn).ExecuteUpdateAsync(s => s.SetProperty(h => h.Play, play), Ct);
        }

        (await _w.AsAsync(PlayerId, () => _heroes.MoveOutAsync(tarn, PlayerId))).Should().Be(MoveResult.Moved);

        var now = (await _w.AsAsync(PlayerId, () => _repo.GetAsync(tarn, Ct)))!.State.Play;
        now.Rest.Should().BeNull();
        now.Injuries.Select(i => (i.Row, i.Day, i.Days)).Should().Equal(("open", null, 5), ("lasting", null, null));

        static HeroInjury Injury(string row, int? day, int? days) => new(Guid.NewGuid(), row, day, days, null, null, 0);
    }

    [Fact]
    public async Task Joining_keeps_a_practice_heros_open_rest_and_death_ends_it()
    {
        var tarn = await HeroAsync("Tarn");
        await using (var db = pg.NewContext())
        {
            var play = HeroPlay.None with { Rest = new OpenRest(6, 4) };
            await db.CosmereHeroStates.Where(s => s.HeroId == tarn).ExecuteUpdateAsync(s => s.SetProperty(h => h.Play, play), Ct);
        }

        await BringAsync(tarn);
        async Task<OpenRest?> RestAsync() => (await _w.AsAsync(PlayerId, () => _repo.GetAsync(tarn, Ct)))!.State.Play.Rest;
        using var scope = new AssertionScope();
        (await RestAsync()).Should().NotBeNull("it left no campaign");

        await MarkAsync(tarn, alive: false);
        await MarkAsync(tarn, alive: true);
        (await RestAsync()).Should().BeNull("its helper may have rested on its own since");
    }

    [Fact]
    public async Task A_hero_copied_into_the_session_is_told_to_the_fight()
    {
        _w.Clock.SetUtcNow(TimeProvider.System.GetUtcNow());
        using var book = new MadeUpHandbook(CosmereWorld.Mistborn);
        var late = new Told();
        var repo = new CosmereHeroRepository(new TestDb(pg), TimeProvider.System, late: late);
        var there = await CosmereCampaign.SeedAsync(pg, CosmereWorld.Mistborn, 1);
        var tarn = await HeroAsync("Tarn");
        await BringAsync(tarn);
        var version = (await _w.AsAsync(PlayerId, () => _repo.GetAsync(tarn, Ct)))!.Version.Id;
        var session = await _w.RunAsync(there);
        await _w.AsAsync(PlayerId, () => new AttendanceRepository(new TestDb(pg)).JoinAsync(there, session.Id, [], Ct));

        var made = await _w.AsAsync(PlayerId, () => book.Heroes(repo).CopyAsync(PlayerId, tarn, version, there, "Young Tarn", Ct));

        late.Heroes.Should().Equal(made.HeroId!.Value);
    }

    private sealed class Told : DndMcpAICsharpFun.Features.Combat.Live.IFightLateHeroes
    {
        public List<long> Heroes { get; } = [];

        public Task AddAsync(long campaignId, IReadOnlyCollection<long> heroIds)
        {
            Heroes.AddRange(heroIds);
            return Task.CompletedTask;
        }
    }

    [Fact]
    public async Task No_hero_is_marked_or_swapped_while_a_Cosmere_fight_runs()
    {
        var tarn = await HeroAsync("Tarn");
        var mira = await HeroAsync("Mira");
        await BringAsync(tarn);
        await using (var db = pg.NewContext())
        {
            db.CosmereFights.Add(new CosmereFight
            {
                CampaignId = _campaign,
                Name = "At the ford",
                StartedAt = DateTime.UtcNow,
            });
            await db.SaveChangesAsync(Ct);
        }

        using var scope = new AssertionScope();
        (await MarkAsync(tarn, alive: false)).Should().Be(HeroChangeResult.InFight);
        (await BringAsync(mira)).Should().Be(HeroChangeResult.InFight);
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