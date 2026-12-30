using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Sessions;
using DndMcpAICsharpFun.Features.Cosmere.Fights;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;
using DndMcpAICsharpFun.Features.Cosmere.Play;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Combat.Live;
using DndMcpAICsharpFun.Tests.Cosmere.Heroes;
using DndMcpAICsharpFun.Tests.Persistence;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Cosmere.Fights;

/// <summary>Attacks in a running fight: who may roll and give them, and what they do to heroes and adversaries.</summary>
[Collection("postgres")]
public sealed class CosmereAttacksTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly SessionWorld _w = new(pg);
    private readonly CosmereHeroRepository _repo = new(new TestDb(pg), TimeProvider.System);
    private readonly MadeUpHandbook _book = new();
    private CosmereFightService _fights = default!;
    private long _campaign, _tarn, _fight;

    public async ValueTask InitializeAsync()
    {
        await _w.SeedUsersAsync();
        _campaign = await CosmereCampaign.SeedAsync(pg, CosmereWorld.Stormlight, null);
        _tarn = await HeroAsync("Tarn", PlayerId);
        await HeroAsync("Mira", CoDmId);
        _fights = new(
            new TestDb(pg), pg.Gate, pg.Session, _repo, _book.Heroes(_repo),
            new AdversaryBookTests.Catalog(AdversaryBookTests.Block("a.wolf", "Wolf"), AdversaryBookTests.Block("a.rat", "Rat")),
            new AttendanceRepository(new TestDb(pg)), TimeProvider.System, _w.Live);
        await _w.AsAsync(OwnerId, () => _fights.StartAsync(_campaign, OwnerId, "At the ford", null, false, Ct));
        _fight = (await StoredAsync()).Id;
        foreach (var (id, name, hidden) in new[] { ("a.wolf", "Wolf", false), ("a.rat", "Rat", true) })
            await _w.AsAsync(OwnerId, () => _fights.AddAsync(_campaign, OwnerId, _fight, new(id, name, 1), FightSide.Enemy, hidden, Ct));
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

    private async Task<CosmereFight> StoredAsync() => (await _w.AsAsync(OwnerId, () => _fights.GetAsync(_campaign, OwnerId, Ct)))!.Fight!;

    private async Task<int> IdAsync(string name) => (await StoredAsync()).State.Fighters.Single(f => (f.Kind ?? f.Name) == name).Id;

    private async Task<FightAttack> LastAsync() => (await StoredAsync()).State.Attacks![^1];

    private async Task<HeroInFight> TarnAsync() =>
        (await _w.AsAsync(OwnerId, () => _fights.GetAsync(_campaign, OwnerId, Ct)))!.Heroes.Single(h => h.Id == _tarn);

    private Task<string?> AsAsync(long by, Func<CosmereAttacks, Task<string?>> what, params int[] faces) => _w.AsAsync(by, () => what(new(
        new TestDb(pg), pg.Gate, pg.Session, _repo, _book.Heroes(_repo), new TableStakes(), new ScriptedRandom(faces), TimeProvider.System, _w.Live)));

    /// <summary>The first face is the d20's, the second the damage die's.</summary>
    private async Task<string?> RollAsync(long by, string attacker, string target, params int[] faces)
    {
        var ask = new AttackAsk(
            await IdAsync(attacker), [await IdAsync(target)], "Oar", attacker is "Tarn" or "Mira" ? "Climbing" : null, 0, 1, 6, 0, "soak");
        return await AsAsync(by, a => a.RollAsync(_campaign, by, _fight, ask, Ct), faces);
    }

    private async Task<string?> GiveAsync(long by, string target, bool graze = false, int? typed = null)
    {
        var (attack, id) = ((await LastAsync()).Id, await IdAsync(target));
        return await AsAsync(by, a => a.GiveAsync(_campaign, by, _fight, attack, id, graze, typed, Ct));
    }

    [Fact]
    public async Task A_player_attacks_with_their_own_hero_whom_they_see()
    {
        using var scope = new AssertionScope();
        (await RollAsync(PlayerId, "Mira", "Wolf", 10, 3)).Should().Be(CosmereAttacks.NotYours);
        (await RollAsync(PlayerId, "Wolf", "Mira", 10, 3)).Should().Be(CosmereAttacks.NotYours);
        (await RollAsync(PlayerId, "Tarn", "Rat", 10, 3)).Should().Be(CosmereAttacks.NotYours, "a hidden one is not told of");
        (await RollAsync(ViewerId, "Tarn", "Wolf", 10, 3)).Should().Be(CosmereFightService.NotAllowed);
        (await StoredAsync()).State.Attacks.Should().BeNull();

        (await RollAsync(PlayerId, "Tarn", "Wolf", 10, 3)).Should().BeNull();
        (await LastAsync()).Test.Total.Should().Be(14, "the skill comes from the sheet");
        (await GiveAsync(PlayerId, "Wolf", typed: 9)).Should().Be(CosmereAttacks.Impossible, "only a DM types damage");
        (await GiveAsync(PlayerId, "Wolf")).Should().BeNull();
        (await StoredAsync()).State.Fighters.Single(f => f.Name == "Wolf").Foe!.Health.Should().Be(12 - (3 + 4));
    }

    [Fact]
    public async Task A_hero_loses_the_same_damage_once_and_a_DM_gives_it()
    {
        (await RollAsync(CoDmId, "Wolf", "Tarn", 20, 5)).Should().BeNull();
        var health = (await TarnAsync()).Health;

        using var scope = new AssertionScope();
        (await GiveAsync(PlayerId, "Tarn")).Should().Be(CosmereAttacks.NotYours);
        var both = await Task.WhenAll(GiveAsync(OwnerId, "Tarn"), GiveAsync(CoDmId, "Tarn"));
        both.Should().BeEquivalentTo([null, CosmereAttacks.GivenAlready]);
        (await TarnAsync()).Health.Should().Be(health - 5);

        (await RollAsync(OwnerId, "Wolf", "Tarn", 20, 5)).Should().BeNull();
        (await GiveAsync(OwnerId, "Tarn", typed: 500)).Should().BeNull();
        (await TarnAsync()).Health.Should().Be(0);

        (await RollAsync(PlayerId, "Tarn", "Mira", 20, 5)).Should().BeNull();
        (await GiveAsync(PlayerId, "Mira")).Should().Be(CosmereAttacks.NotYours, "what hurts a hero is a DM's to give");
    }

    [Fact]
    public async Task A_hero_pays_a_graze_from_its_own_focus()
    {
        using var scope = new AssertionScope();
        foreach (var left in new[] { 1, 0 })
        {
            (await RollAsync(PlayerId, "Tarn", "Wolf", 3, 2)).Should().BeNull();
            (await GiveAsync(PlayerId, "Wolf")).Should().Be(CosmereAttacks.NoDamage);
            (await GiveAsync(PlayerId, "Wolf", graze: true)).Should().BeNull();
            (await TarnAsync()).Focus.Should().Be(left);
        }

        (await RollAsync(PlayerId, "Tarn", "Wolf", 3, 2)).Should().BeNull();
        (await GiveAsync(PlayerId, "Wolf", graze: true)).Should().Be(CosmereAttacks.NoFocus);
        (await StoredAsync()).State.Fighters.Single(f => f.Name == "Wolf").Foe!.Health.Should().Be(12 - 2 - 2);
    }

    [Fact]
    public async Task An_Opportunity_buys_focus_or_a_critical_hit_and_the_critical_one_only_before_the_damage()
    {
        Task<string?> SpendAsync(long by, int attack, string way) =>
            AsAsync(by, a => a.SpendAsync(_campaign, by, _fight, attack, TestDie.D20, way, Ct));

        await RollAsync(PlayerId, "Tarn", "Wolf", 20, 2);
        await GiveAsync(PlayerId, "Wolf");
        var given = (await LastAsync()).Id;
        await AsAsync(OwnerId, _ => _w.AsAsync(OwnerId, async () => (await _repo.ChangeAsync(_tarn, v => v with { Focus = 0 }, Ct))?.ToString()));

        using var scope = new AssertionScope();
        (await SpendAsync(PlayerId, given, "cheer")).Should().Be(CosmereAttacks.GivenAlready);
        (await SpendAsync(ViewerId, given, "breathe")).Should().Be(CosmereFightService.NotAllowed);
        (await SpendAsync(PlayerId, given, "breathe")).Should().BeNull();
        (await TarnAsync()).Focus.Should().Be(2);
        (await SpendAsync(PlayerId, given, "breathe")).Should().Be(CosmereAttacks.GivenAlready);

        await RollAsync(PlayerId, "Tarn", "Wolf", 20, 1);
        (await SpendAsync(PlayerId, (await LastAsync()).Id, "cheer")).Should().BeNull();
        (await GiveAsync(PlayerId, "Wolf")).Should().BeNull();
        (await StoredAsync()).State.Fighters.Single(f => f.Name == "Wolf").Foe!.Health.Should().Be(0, "12 less 2 and 4, then less 6 and 4");
    }
}