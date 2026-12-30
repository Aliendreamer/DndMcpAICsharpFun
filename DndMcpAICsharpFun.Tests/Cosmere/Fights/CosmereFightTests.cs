using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using Bunit;

using DndMcpAICsharpFun.CompanionUI.Components;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Cosmere.Fights;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Cosmere.Heroes;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Cosmere.Fights;

/// <summary>A running fight: who starts, reads and changes it, what players get, and what the log keeps.</summary>
[Collection("postgres")]
public sealed class CosmereFightTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private readonly SessionWorld _w = new(pg);
    private readonly CosmereHeroRepository _repo = new(new TestDb(pg), TimeProvider.System);
    private readonly MadeUpHandbook _book = new();
    private long _campaign, _tarn, _mira;

    public async ValueTask InitializeAsync()
    {
        await _w.SeedUsersAsync();
        _campaign = await CosmereCampaign.SeedAsync(pg, CosmereWorld.Stormlight, null);
        _tarn = await HeroAsync("Tarn", PlayerId);
        _mira = await HeroAsync("Mira", CoDmId);
    }

    public ValueTask DisposeAsync()
    {
        _book.Dispose();
        return ValueTask.CompletedTask;
    }

    private Task<long> HeroAsync(string name, long owner) => _w.AsAsync(owner, async () =>
    {
        var id = await _repo.CreateAsync(owner, name, CosmereWorld.Stormlight, null, MadeUpRulebook.Whole(), new HeroValues(9, 2, 0, 0), Ct);
        await new HeroPlaceRepository(new TestDb(pg)).ChangeAsync(_campaign, id, Ct);
        return id;
    });

    // A new one each time: nothing of a fight is kept in memory.
    private CosmereFightService Service() => new(
        new TestDb(pg), pg.Gate, pg.Session, _repo, _book.Heroes(_repo),
        new AdversaryBookTests.Catalog(
            AdversaryBookTests.Block("a.wolf", "Wolf"), AdversaryBookTests.Block("a.rat", "Rat", role: "Minion")),
        new AttendanceRepository(new TestDb(pg)), TimeProvider.System, _w.Live);

    private Task<T> AsAsync<T>(long by, Func<CosmereFightService, Task<T>> what) => _w.AsAsync(by, () => what(Service()));

    private async Task<FightPage> SeenAsync(long by) => (await AsAsync(by, s => s.GetAsync(_campaign, by, Ct)))!;

    private Task<string?> StartAsync(long by, long? encounter = null, bool hidden = false) =>
        AsAsync(by, s => s.StartAsync(_campaign, by, "At the ford", encounter, hidden, Ct));

    private Task<string?> StepAsync(long by, long fight, FightStep step) => AsAsync(by, s => s.StepAsync(_campaign, by, fight, step, Ct));

    private async Task<long> EncounterAsync(params EncounterFoe[] foes) => (await _w.AsAsync(OwnerId, () =>
        new CosmereEncounterRepository(new TestDb(pg), TimeProvider.System).AddAsync(_campaign, "At the ford", foes, Ct))).Id!.Value;

    [Fact]
    public async Task A_DM_starts_one_fight_with_the_party_and_the_encounter()
    {
        using var scope = new AssertionScope();
        foreach (var other in new[] { PlayerId, ViewerId, StrangerId })
            (await StartAsync(other)).Should().Be(CosmereFightService.NotAllowed);
        var gone = await EncounterAsync(new EncounterFoe("a.ghost", "Ghost", 1));
        (await StartAsync(OwnerId, gone)).Should().Contain("Ghost");

        (await StartAsync(CoDmId, await EncounterAsync(new EncounterFoe("a.wolf", "Wolf", 2), new EncounterFoe("a.rat", "Rat", 1)))).Should().BeNull();
        (await StartAsync(OwnerId)).Should().Be(CosmereFightService.Running);

        var seen = await SeenAsync(OwnerId);
        seen.Fight!.State.Fighters.Select(f => f.Name).Should().BeEquivalentTo("Tarn", "Mira", "Wolf 1", "Wolf 2", "Rat");
        seen.Fight.State.Fighters.Single(f => f.Name == "Rat").Foe!.Should().Be(new FoeNumbers("a.rat", AdversaryRole.Minion, 12, 12, 3, 3, 0, 0, 0, null, 12, 11, 10));
        seen.Heroes.Select(h => (h.Id, h.Health, h.Focus)).Should().BeEquivalentTo([(_tarn, 9, 2), (_mira, 9, 2)]);
    }

    private const long Map = 7;

    private Task<TokenBoard> BoardAsync(long by) => _w.AsAsync(by, async () => (await new MapTokens(
        Service(), pg.Session, NSubstitute.Substitute.For<Microsoft.AspNetCore.Hosting.IWebHostEnvironment>()).GetAsync(_campaign, Map, by, Ct))!);

    [Fact]
    public async Task On_the_map_each_moves_what_is_theirs_and_it_is_kept()
    {
        await StartAsync(OwnerId, await EncounterAsync(new EncounterFoe("a.wolf", "Wolf", 1)), hidden: true);
        var fight = (await SeenAsync(OwnerId)).Fight!;
        var fighters = fight.State.Fighters.ToDictionary(f => f.Name, f => f.Id);
        Task<string?> Move(long by, string who) =>
            AsAsync(by, s => s.PlaceTokenAsync(_campaign, by, fight.Id, new(Map, fighters[who], 0.25, 0.75), Ct));

        using var scope = new AssertionScope();
        (await Move(PlayerId, "Mira")).Should().Be(CosmereFightService.NotNow);
        (await Move(PlayerId, "Wolf")).Should().Be(CosmereFightService.NotNow);
        (await Move(ViewerId, "Tarn")).Should().Be(CosmereFightService.NotAllowed);
        (await Move(StrangerId, "Tarn")).Should().Be(CosmereFightService.NotAllowed);
        (await Move(PlayerId, "Tarn")).Should().BeNull();
        (await Move(OwnerId, "Wolf")).Should().BeNull();
        (await AsAsync(PlayerId, s => s.SizeTokensAsync(_campaign, PlayerId, fight.Id, new(Map, 5), Ct)))
            .Should().Be(CosmereFightService.NotAllowed);
        (await AsAsync(OwnerId, s => s.SizeTokensAsync(_campaign, OwnerId, fight.Id, new(Map, 5), Ct))).Should().BeNull();

        // Each board is read by a new service: only what is stored is there.
        var seen = await BoardAsync(PlayerId);
        seen.Size.Should().Be(5);
        seen.Tokens.Select(t => (t.Name, t.MayMove)).Should().BeEquivalentTo([("Tarn", true), ("Mira", false)]);
        seen.Tokens.Where(t => (t.X, t.Y) == (0.25, 0.75)).Select(t => t.Name).Should().Equal("Tarn");
        var whole = await BoardAsync(OwnerId);
        whole.Tokens.Should().HaveCount(3).And.OnlyContain(t => t.MayMove);
        whole.Tokens.Where(t => t.Name != "Wolf").Select(t => (t.Name, t.X, t.Y))
            .Should().BeEquivalentTo(seen.Tokens.Select(t => (t.Name, t.X, t.Y)));
    }

    [Fact]
    public async Task A_move_that_is_refused_says_so_and_the_page_goes_on()
    {
        await StartAsync(OwnerId);
        var mira = (await SeenAsync(OwnerId)).Fight!.State.Fighters.Single(f => f.Name == "Mira").Id;
        using var ctx = new Bunit.BunitContext();
        ctx.JSInterop.Mode = Bunit.JSRuntimeMode.Loose;
        ctx.Services.AddLogging();
        ctx.Services.AddSingleton(Service());
        ctx.Services.AddSingleton(new MapTokens(
            Service(), pg.Session, NSubstitute.Substitute.For<Microsoft.AspNetCore.Hosting.IWebHostEnvironment>()));
        using var _ = pg.Session.RunAsUser(PlayerId);
        var layer = ctx.Render<MapTokenLayer>(p => p.Add(x => x.CampaignId, _campaign).Add(x => x.MapId, Map).Add(x => x.UserId, PlayerId));
        layer.WaitForAssertion(() => layer.FindAll(".map-token").Should().HaveCount(2));

        (await layer.InvokeAsync(() => layer.Instance.Moved(mira, 0.5, 0.5))).Should().BeFalse();

        layer.WaitForAssertion(() => layer.Find("[role=alert]").TextContent.Should().Contain(CosmereFightService.NotNow));
    }

    [Fact]
    public async Task A_hero_who_comes_late_joins_the_running_fight_once_and_a_removed_one_stays_out()
    {
        var late = new CosmereLateHeroes(new TestDb(pg), pg.Session, NullLogger<CosmereLateHeroes>.Instance, _w.Live);
        await StartAsync(OwnerId);
        var fight = (await SeenAsync(OwnerId)).Fight!;
        await StepAsync(OwnerId, fight.Id, new Leave(fight.State.Fighters.Single(f => f.Name == "Tarn").Id));
        await StepAsync(OwnerId, fight.Id, new Leave(fight.State.Fighters.Single(f => f.Name == "Mira").Id));

        // As a player's join calls it: only who came.
        await _w.AsAsync(PlayerId, async () => { await late.AddAsync(_campaign, [_tarn]); return true; });
        await _w.AsAsync(PlayerId, async () => { await late.AddAsync(_campaign, [_tarn]); return true; });

        (await SeenAsync(OwnerId)).Fight!.State.Fighters.Select(f => f.Name).Should().Equal("Tarn");
    }

    [Fact]
    public async Task Players_and_watchers_get_their_view_and_never_the_row()
    {
        await StartAsync(OwnerId, await EncounterAsync(new EncounterFoe("a.wolf", "Wolf", 1)), hidden: true);

        using var scope = new AssertionScope();
        var player = await SeenAsync(PlayerId);
        (player.IsDm, player.Fight).Should().Be((false, null));
        player.Seen!.Fighters.Select(f => f.Name).Should().BeEquivalentTo("Tarn", "Mira");
        player.Heroes.Select(h => h.Id).Should().Equal(_tarn);
        (await SeenAsync(ViewerId)).Seen!.Fighters.Should().OnlyContain(f => f.Mine == null);
        (await AsAsync(StrangerId, s => s.GetAsync(_campaign, StrangerId, Ct))).Should().BeNull();
        foreach (var by in new[] { PlayerId, ViewerId, StrangerId })
        {
            (await _w.AsAsync(by, async () =>
            {
                await using var db = new TestDb(pg).CreateDbContext();
                return await db.CosmereFights.CountAsync(Ct);
            })).Should().Be(0, "user {0} reads the table past the app", by);
        }
    }

    [Fact]
    public async Task A_player_takes_their_heros_turn_and_nothing_else_and_the_next_start_of_the_app_finds_it()
    {
        await StartAsync(OwnerId, await EncounterAsync(new EncounterFoe("a.wolf", "Wolf", 1)));
        var fight = (await SeenAsync(OwnerId)).Fight!;
        int Id(string name) => fight.State.Fighters.Single(f => f.Name == name).Id;

        using var scope = new AssertionScope();
        (await StepAsync(PlayerId, fight.Id, new TakeTurn(Id("Mira")))).Should().Be(CosmereFightService.NotNow);
        (await StepAsync(PlayerId, fight.Id, new ChangeNumber(Id("Wolf"), CosmereNumber.Health, -5))).Should().Be(CosmereFightService.NotNow);
        (await StepAsync(ViewerId, fight.Id, new TakeTurn(Id("Tarn")))).Should().Be(CosmereFightService.NotAllowed);
        (await StepAsync(PlayerId, fight.Id, new TakeTurn(Id("Tarn")))).Should().BeNull();
        (await StepAsync(PlayerId, fight.Id, new UseActions(Id("Tarn"), 1))).Should().BeNull();
        await StepAsync(CoDmId, fight.Id, new ChangeNumber(Id("Wolf"), CosmereNumber.Health, -5));

        var now = (await SeenAsync(OwnerId)).Fight!.State;
        now.Fighters.Single(f => f.Name == "Wolf").Foe!.Health.Should().Be(7);
        (now.Acting, now.Fighters.Single(f => f.Name == "Tarn").Actions).Should().Be((Id("Tarn"), 1));
        (await SeenAsync(PlayerId)).Seen!.Fighters.Single(f => f.Name == "Tarn").Mine!.Actions.Should().Be(1);
    }

    [Fact]
    public async Task Two_changes_at_once_both_count()
    {
        await StartAsync(OwnerId, await EncounterAsync(new EncounterFoe("a.wolf", "Wolf", 1)));
        var fight = (await SeenAsync(OwnerId)).Fight!;
        var wolf = fight.State.Fighters.Single(f => f.Name == "Wolf").Id;

        await Task.WhenAll(Enumerable.Range(0, 6).Select(i =>
            StepAsync(i % 2 == 0 ? OwnerId : CoDmId, fight.Id, new ChangeNumber(wolf, CosmereNumber.Health, -1))));

        (await SeenAsync(OwnerId)).Fight!.State.Fighters.Single(f => f.Id == wolf).Foe!.Health.Should().Be(6);
    }

    [Fact]
    public async Task Ending_writes_the_rounds_without_the_hidden_and_frees_the_place()
    {
        await StartAsync(OwnerId, await EncounterAsync(new EncounterFoe("a.wolf", "Wolf", 1), new EncounterFoe("a.rat", "Rat", 1)));
        var fight = (await SeenAsync(OwnerId)).Fight!;
        int Id(string name) => fight.State.Fighters.Single(f => f.Name == name).Id;
        await StepAsync(OwnerId, fight.Id, new SetHidden(Id("Rat"), true));
        await StepAsync(OwnerId, fight.Id, new ChangeNumber(Id("Rat"), CosmereNumber.Health, -50));
        await StepAsync(OwnerId, fight.Id, new SetDefeated(Id("Wolf"), true));

        using var scope = new AssertionScope();
        (await AsAsync(PlayerId, s => s.EndAsync(_campaign, PlayerId, fight.Id, Ct))).Should().Be(CosmereFightService.NotAllowed);
        (await AsAsync(OwnerId, s => s.EndAsync(_campaign, OwnerId, fight.Id, Ct))).Should().BeNull();
        (await AsAsync(OwnerId, s => s.EndAsync(_campaign, OwnerId, fight.Id, Ct))).Should().Be(CosmereFightService.Gone);
        (await StepAsync(OwnerId, fight.Id, new SetDefeated(Id("Wolf"), false))).Should().Be(CosmereFightService.Gone);

        var entry = (await _w.AsAsync(ViewerId, () => _w.Log.GetByCampaignAsync(_campaign, ViewerId))).Should().ContainSingle().Which;
        entry.PayloadJson.Should().NotContain("Rat");
        CampaignLogTexts.Read(entry)!.Rounds!.Single().Lines.Should().Equal("Wolf is defeated.");
        JsonSerializer.Deserialize<CombatLogPayload>(entry.PayloadJson)!.Combatants.Should().OnlyContain(c => c.CurrentHp == null);
        (await StartAsync(OwnerId)).Should().BeNull();
    }

    [Fact]
    public async Task Adversaries_and_late_heroes_join_through_a_DM()
    {
        await StartAsync(OwnerId);
        var fight = (await SeenAsync(OwnerId)).Fight!;
        var ossa = await HeroAsync("Ossa", OwnerId);
        var wolf = new EncounterFoe("a.wolf", "Wolf", 2);

        using var scope = new AssertionScope();
        (await AsAsync(PlayerId, s => s.AddAsync(_campaign, PlayerId, fight.Id, wolf, FightSide.Ally, false, Ct))).Should().Be(CosmereFightService.NotAllowed);
        (await AsAsync(OwnerId, s => s.AddAsync(_campaign, OwnerId, fight.Id, wolf, FightSide.Ally, false, Ct))).Should().BeNull();
        (await AsAsync(OwnerId, s => s.AddHeroAsync(_campaign, OwnerId, fight.Id, ossa, Ct))).Should().BeNull();
        (await AsAsync(OwnerId, s => s.AddAsync(_campaign, OwnerId, fight.Id, wolf with { Count = 60 }, FightSide.Enemy, false, Ct))).Should().Be(CosmereFightService.Full);
        (await SeenAsync(OwnerId)).Fight!.State.Fighters.Where(f => f.Id > 2).Select(f => (f.Name, f.Side)).Should()
            .Equal(("Wolf 1", FightSide.Ally), ("Wolf 2", FightSide.Ally), ("Ossa", FightSide.Hero));
    }

    [Fact]
    public async Task A_D_and_D_campaign_and_an_archived_one_take_none()
    {
        var dnd = await _w.CampaignAsync();
        await using var db = pg.NewContext();
        await db.Campaigns.Where(c => c.Id == _campaign).ExecuteUpdateAsync(s => s.SetProperty(c => c.ArchivedAt, DateTime.UtcNow), Ct);

        using var scope = new AssertionScope();
        (await AsAsync(OwnerId, s => s.StartAsync(dnd, OwnerId, "At the ford", null, false, Ct))).Should().Be(CosmereFightService.NotAllowed);
        (await StartAsync(OwnerId)).Should().Be(CosmereFightService.NotAllowed);
        db.CosmereFights.Add(new CosmereFight { CampaignId = dnd, Name = "Past the app" });
        await FluentActions.Awaiting(() => db.SaveChangesAsync(Ct)).Should().ThrowAsync<DbUpdateException>();
    }
}