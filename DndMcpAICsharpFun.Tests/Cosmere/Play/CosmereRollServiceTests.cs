using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;
using DndMcpAICsharpFun.Features.Cosmere.Play;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Combat.Live;
using DndMcpAICsharpFun.Tests.Cosmere.Heroes;
using DndMcpAICsharpFun.Tests.Persistence;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Cosmere.Play;

/// <summary>Rolling at the table of a Cosmere campaign: who may, what is counted, choosing a face and spending.</summary>
[Collection("postgres")]
public sealed class CosmereRollServiceTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly SessionWorld _w = new(pg);
    private readonly CosmereHeroRepository _repo = new(new TestDb(pg), TimeProvider.System);
    private readonly HeroPlaceRepository _places = new(new TestDb(pg));
    private readonly MadeUpHandbook _book = new();
    private readonly TableStakes _stakes = new();
    private long _campaign, _tarn;

    /// <summary>The player's Tarn: Climbing +4 (Strength 2, two ranks), focus 2 of 5.</summary>
    public async ValueTask InitializeAsync()
    {
        await _w.SeedUsersAsync();
        _campaign = await CosmereCampaign.SeedAsync(pg, CosmereWorld.Stormlight, null);
        _tarn = await HeroAsync("Tarn", PlayerId);
    }

    public ValueTask DisposeAsync()
    {
        _book.Dispose();
        return ValueTask.CompletedTask;
    }

    private Task<long> HeroAsync(string name, long owner) => _w.AsAsync(owner, async () =>
    {
        var id = await _repo.CreateAsync(owner, name, CosmereWorld.Stormlight, null, MadeUpRulebook.Whole(), new HeroValues(9, 2, 0, 0), Ct);
        await _places.ChangeAsync(_campaign, id, Ct);
        return id;
    });

    private CosmereRollService Service(params int[] faces) => new(
        new TestDb(pg), pg.Gate, pg.Session, _w.Log, _repo, _book.Heroes(_repo), _stakes, new ScriptedRandom(faces), TimeProvider.System);

    private Task<TestOutcome> TestAsync(long by, CosmereTest test, params int[] faces) =>
        _w.AsAsync(by, () => Service(faces).TestAsync(_campaign, by, test, Ct));

    private async Task<TestRoll> StoredAsync(long entry) =>
        JsonSerializer.Deserialize<RollLogPayload>(
            (await _w.AsAsync(OwnerId, () => _w.Log.GetRollsAsync(_campaign, OwnerId))).Single(e => e.Id == entry).PayloadJson)!.Test!;

    private async Task<int> FocusAsync() => (await _w.AsAsync(OwnerId, () => _repo.GetAsync(_tarn, Ct)))!.State.Focus;

    [Fact]
    public async Task Who_plays_rolls_and_for_their_own_hero_only()
    {
        var mira = await HeroAsync("Mira", CoDmId);
        (long By, long? Hero, string? Skill, TestRefusal Refusal)[] rows =
        [
            (PlayerId, _tarn, "Climbing", TestRefusal.None), (PlayerId, null, null, TestRefusal.None),
            (PlayerId, mira, "Climbing", TestRefusal.NotYourHero), (CoDmId, _tarn, "Climbing", TestRefusal.None),
            (ViewerId, null, null, TestRefusal.NotAllowed), (StrangerId, null, null, TestRefusal.NotAllowed),
            (PlayerId, _tarn, "Dancing on ice", TestRefusal.Invalid), (PlayerId, null, "Climbing", TestRefusal.Invalid),
        ];

        using var scope = new AssertionScope();
        foreach (var (by, hero, skill, refusal) in rows)
            (await TestAsync(by, new(hero, skill), 10)).Refusal.Should().Be(refusal, "user {0}, hero {1}, skill {2}", by, hero, skill);
        (await _w.AsAsync(OwnerId, () => _w.Log.GetRollsAsync(_campaign, OwnerId))).Should().HaveCount(3, "a refused roll leaves nothing");
        (await _w.AsAsync(ViewerId, () => Service(3, 4).DiceAsync(_campaign, ViewerId, new Dictionary<int, int> { [6] = 2 }, 0, Ct)))
            .Refusal.Should().Be(TestRefusal.NotAllowed);
        var free = await _w.AsAsync(PlayerId, () => Service(3, 4).DiceAsync(_campaign, PlayerId, new Dictionary<int, int> { [6] = 2 }, 1, Ct));
        var entry = (await _w.AsAsync(ViewerId, () => _w.Log.GetRollsAsync(_campaign, ViewerId))).Single(e => e.Id == free.EntryId);
        JsonSerializer.Deserialize<RollLogPayload>(entry.PayloadJson)!.Total.Should().Be(8);
    }

    [Fact]
    public async Task The_server_takes_the_modifier_from_the_sheet_and_the_stakes_from_the_table()
    {
        (await _w.AsAsync(PlayerId, () => Service().RaiseAsync(_campaign, PlayerId, true))).Should().Be(TestRefusal.NotAllowed);
        (await _w.AsAsync(CoDmId, () => Service().RaiseAsync(_campaign, CoDmId, true))).Should().Be(TestRefusal.None);

        // The player's page doesn't know yet that the stakes are raised.
        var rolled = await TestAsync(PlayerId, new(_tarn, "Climbing", Bonus: 1), 10, 2);
        await _w.AsAsync(OwnerId, () => Service().RaiseAsync(_campaign, OwnerId, false));
        var after = await TestAsync(PlayerId, new(_tarn, "Climbing"), 10, 2);

        using var scope = new AssertionScope();
        var test = await StoredAsync(rolled.EntryId!.Value);
        (test.Modifier, test.Total).Should().Be((4, 18), "d20 10, Climbing 4, bonus 1, Complication 3");
        (await StoredAsync(after.EntryId!.Value)).Plot.Should().BeNull();
    }

    [Fact]
    public async Task The_roller_chooses_on_an_advantage_and_only_a_DM_on_a_disadvantage()
    {
        Task<TestRefusal> KeepAsync(long by, long entry, int place) =>
            _w.AsAsync(by, () => Service().KeepAsync(_campaign, by, entry, TestDie.Plot, place, Ct));

        var good = (await TestAsync(PlayerId, new(_tarn, "Climbing", Stakes: true, Plot: Edge.Advantage), 10, 2, 4)).EntryId!.Value;
        var bad = (await TestAsync(PlayerId, new(_tarn, "Climbing", Stakes: true, Plot: Edge.Disadvantage), 10, 2, 4)).EntryId!.Value;

        using var scope = new AssertionScope();
        (await StoredAsync(good)).Total.Should().BeNull();
        (await KeepAsync(ViewerId, good, 0)).Should().Be(TestRefusal.NotAllowed);
        (await KeepAsync(PlayerId, good, 5)).Should().Be(TestRefusal.Gone);
        (await KeepAsync(PlayerId, good, 0)).Should().Be(TestRefusal.None);
        (await StoredAsync(good)).Total.Should().Be(17);
        (await KeepAsync(PlayerId, bad, 1)).Should().Be(TestRefusal.NotAllowed);
        (await KeepAsync(CoDmId, bad, 1)).Should().Be(TestRefusal.None);
        (await StoredAsync(bad)).Total.Should().Be(14);
        // The log's own line follows, so the log and the journal say the same.
        (await _w.AsAsync(ViewerId, () => _w.Log.GetRollsAsync(_campaign, ViewerId))).Select(e => CampaignLogTexts.Read(e)!.Detail)
            .Should().OnlyContain(line => !line.Contains('?'));
    }

    [Fact]
    public async Task An_Opportunity_is_spent_once_by_the_roller_and_a_Complication_by_a_DM()
    {
        Task<TestRefusal> SpendAsync(long by, long entry, TestDie die, string id) =>
            _w.AsAsync(by, () => Service().SpendAsync(_campaign, by, entry, die, id, Ct));

        var entry = (await TestAsync(PlayerId, new(_tarn, "Climbing", Stakes: true), 20, 1)).EntryId!.Value;

        using var scope = new AssertionScope();
        (await SpendAsync(ViewerId, entry, TestDie.D20, "breathe")).Should().Be(TestRefusal.NotAllowed);
        (await SpendAsync(PlayerId, entry, TestDie.D20, "stumble")).Should().Be(TestRefusal.Invalid, "that is for a Complication");
        (await SpendAsync(PlayerId, entry, TestDie.D20, "breathe")).Should().Be(TestRefusal.None);
        (await SpendAsync(PlayerId, entry, TestDie.D20, "breathe")).Should().Be(TestRefusal.Gone);
        (await FocusAsync()).Should().Be(4);
        (await SpendAsync(PlayerId, entry, TestDie.Plot, "stumble")).Should().Be(TestRefusal.NotAllowed);
        (await SpendAsync(OwnerId, entry, TestDie.Plot, "stumble")).Should().Be(TestRefusal.None);
        (await FocusAsync()).Should().Be(3);

        // Never above what the hero can have.
        foreach (var _ in new[] { 1, 2 })
        {
            var next = (await TestAsync(PlayerId, new(_tarn, "Climbing"), 20)).EntryId!.Value;
            await SpendAsync(PlayerId, next, TestDie.D20, "breathe");
        }

        (await FocusAsync()).Should().Be(5);
    }
}