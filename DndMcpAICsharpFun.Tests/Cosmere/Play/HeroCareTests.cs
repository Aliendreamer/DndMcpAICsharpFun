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

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Cosmere.Play;

/// <summary>Conditions, injuries and rests of heroes in a campaign, by the made-up rules (recovery die 1d6, focus 5 at most,
/// 4 off an injury roll for each injury).</summary>
[Collection("postgres")]
public sealed class HeroCareTests(PostgresFixture pg) : IAsyncLifetime
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly SessionWorld _w = new(pg);
    private readonly CosmereHeroRepository _repo = new(new TestDb(pg), TimeProvider.System);
    private readonly HeroPlaceRepository _places = new(new TestDb(pg));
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
        var sheet = MadeUpRulebook.Whole() with { Equipment = [new("Plate coat", Worn: true, RecordId: MadeUpRulebook.PlateCoat, Secret: true)] };
        var id = await _repo.CreateAsync(owner, name, CosmereWorld.Stormlight, null, sheet, new HeroValues(1, 2, 0, 0), Ct);
        await _places.ChangeAsync(_campaign, id, Ct);
        return id;
    });

    private Task<T> CareAsync<T>(long by, Func<HeroCare, Task<T>> what, params int[] faces) =>
        _w.AsAsync(by, () => what(new HeroCare(_book.Heroes(_repo), _repo, new ScriptedRandom(faces))));

    private async Task<CosmereHero> SeenAsync(long hero) => (await _w.AsAsync(OwnerId, () => _repo.GetAsync(hero, Ct)))!;

    /// <summary>An injury rolled from a page that shows the hero as it is now.</summary>
    private async Task<(HeroSaved Saved, InjuryRoll? Roll)> InjureAsync(long by, params int[] faces)
    {
        var newest = (await SeenAsync(_tarn)).State.Play.Injuries.LastOrDefault()?.Id;
        return await CareAsync(by, c => c.InjureAsync(by, _tarn, newest, Ct), faces);
    }

    private async Task<IReadOnlyList<string>> LogAsync() =>
        [.. (await _w.AsAsync(ViewerId, () => _w.Log.GetByCampaignAsync(_campaign, ViewerId))).Select(e => CampaignLogTexts.Read(e)!)
            .Select(t => $"{t.Title}: {t.Detail}")];

    private async Task DayAsync(int day)
    {
        await using var db = pg.NewContext();
        await db.Campaigns.Where(c => c.Id == _campaign).ExecuteUpdateAsync(s => s.SetProperty(c => c.Day, day), Ct);
    }

    [Fact]
    public async Task Who_may_change_health_gives_conditions_and_the_counted_one_comes_off_a_test()
    {
        using var scope = new AssertionScope();
        foreach (var (by, may) in new[] { (PlayerId, true), (OwnerId, true), (CoDmId, true), (ViewerId, false), (StrangerId, false) })
            (await CareAsync(by, c => c.GiveAsync(by, _tarn, MadeUpRulebook.Weary, 1, null, Ct))).Problems.Count.Should().Be(may ? 0 : 1, "user {0}", by);
        (await CareAsync(PlayerId, c => c.GiveAsync(PlayerId, _mira, MadeUpRulebook.Weary, 1, null, Ct))).Problems.Should().Equal(HeroDesk.Gone);
        (await CareAsync(PlayerId, c => c.GiveAsync(PlayerId, _tarn, MadeUpRulebook.PlateCoat, 1, null, Ct)))
            .Problems.Should().Equal(HeroCare.NoSuchCondition);

        var rolls = new CosmereRollService(
            new TestDb(pg), pg.Gate, pg.Session, _w.Log, _repo, _book.Heroes(_repo), new TableStakes(), new ScriptedRandom(10), TimeProvider.System);
        await _w.AsAsync(PlayerId, () => rolls.TestAsync(_campaign, PlayerId, new(_tarn, "Climbing"), Ct));
        var entry = (await _w.AsAsync(OwnerId, () => _w.Log.GetRollsAsync(_campaign, OwnerId))).Single();
        JsonSerializer.Deserialize<RollLogPayload>(entry.PayloadJson)!.Total.Should().Be(11, "10, Climbing 4, three times weary");
    }

    [Fact]
    public async Task An_injury_counts_armor_and_the_injuries_before_and_heals_with_the_day()
    {
        await DayAsync(10);
        // The plate coat's deflect is 3. First 14 + 3 = 17; then 6 + 3 − 4 = 5 with 1 + 2 days; then 1 + 3 − 8 = −4.
        var (_, first) = await InjureAsync(PlayerId, 14);
        var (_, second) = await InjureAsync(PlayerId, 6, 1, 2);
        // The DM's page still shows no injury: nothing is rolled, so no die is used.
        (await CareAsync(OwnerId, c => c.InjureAsync(OwnerId, _tarn, null, Ct))).Saved.Problems.Should().Equal(HeroCare.InjuredMeanwhile);
        var (_, third) = await InjureAsync(OwnerId, 1);

        using var scope = new AssertionScope();
        (first!.Row.Id, second!.Row.Id, second.Days, third!.Row.Id, third.Total).Should().Be(("scratch", "deep", 3, "gone", -4));
        (await SeenAsync(_tarn)).Hero.Standing.Should().Be(HeroStanding.Active, "the app never marks a hero dead by itself");
        // The log says the result and not the armor, which is secret.
        (await LogAsync()).Should().BeEquivalentTo("Injury roll: 17: Scratch", "Injury roll: 5: Deep, 3 days", "Injury roll: -4: Gone");

        var deep = (await SeenAsync(_tarn)).State.Play.Injuries[1].Id;
        (await CareAsync(PlayerId, c => c.ChooseEffectAsync(PlayerId, _tarn, deep, new(Own: "  "), Ct))).Problems.Should().Equal(HeroCare.NoEffect);
        (await CareAsync(PlayerId, c => c.ChooseEffectAsync(PlayerId, _tarn, deep, new(Roll: true), Ct), 2)).Problems.Should().BeEmpty();
        async Task<int> WearyAsync() => AilmentRules.Exhausted((await SeenAsync(_tarn)).State.Play, MadeUpRulebook.Play, (await SeenAsync(_tarn)).Day);
        (await WearyAsync()).Should().Be(2);
        await DayAsync(13);
        (await WearyAsync()).Should().Be(0);
        await DayAsync(12);
        (await WearyAsync()).Should().Be(2);

        (await CareAsync(OwnerId, c => c.ChooseEffectAsync(OwnerId, _tarn, deep, new(Own: "Another"), Ct)))
            .Problems.Should().Equal(HeroCare.EffectIsChosen);
        (await CareAsync(PlayerId, c => c.HealAsync(PlayerId, _tarn, deep, Ct))).Problems.Should().BeEmpty();
        (await CareAsync(PlayerId, c => c.HealAsync(PlayerId, _tarn, deep, Ct))).Problems.Should().Equal(HeroCare.NoSuchInjury);
    }

    [Fact]
    public async Task A_short_rest_rolls_once_and_gives_out_only_what_it_rolled()
    {
        using var scope = new AssertionScope();
        // Mira helps with her Riddles 3 (Intellect 1, two ranks).
        (await CareAsync(PlayerId, c => c.RollRestAsync(PlayerId, _tarn, _tarn, Ct))).Problems.Should().Equal(HeroCare.CantHelp);
        (await CareAsync(PlayerId, c => c.RollRestAsync(PlayerId, _tarn, _mira, Ct), 2)).Problems.Should().BeEmpty();
        (await CareAsync(PlayerId, c => c.RollRestAsync(PlayerId, _tarn, null, Ct), 6)).Problems.Should().Equal(HeroCare.RestIsOpen);
        (await SeenAsync(_tarn)).State.Play.Rest.Should().Be(new OpenRest(6, 2, 3, "Mira", _mira));
        (await CareAsync(CoDmId, c => c.RollRestAsync(CoDmId, _mira, _tarn, Ct), 6)).Problems.Should().Equal(HeroCare.HelperRests);
        (await CareAsync(CoDmId, c => c.RollRestAsync(CoDmId, _mira, null, Ct), 6)).Problems.Should().ContainSingle("Mira helps, so she recovers nothing");
        (await SeenAsync(_mira)).State.Play.Rest.Should().BeNull();

        (await CareAsync(PlayerId, c => c.FinishRestAsync(PlayerId, _tarn, 4, 2, Ct))).Problems.Should().Equal(HeroCare.TooMuch);
        (await CareAsync(PlayerId, c => c.FinishRestAsync(PlayerId, _tarn, 6, -1, Ct))).Problems.Should().Equal(HeroCare.TooMuch);
        (await CareAsync(PlayerId, c => c.FinishRestAsync(PlayerId, _tarn, 1, 4, Ct))).Problems.Should().BeEmpty();
        (await CareAsync(PlayerId, c => c.FinishRestAsync(PlayerId, _tarn, 1, 4, Ct))).Problems.Should().Equal(HeroCare.NoRest);
        var state = (await SeenAsync(_tarn)).State;
        (state.Health, state.Focus).Should().Be((2, 5), "focus is 5 at most");
        (await LogAsync()).Should().Equal("Short rest: Tarn +1 health, +3 focus");
    }

    [Fact]
    public async Task Of_two_rests_pressed_at_once_a_helper_and_its_own_only_one_is_taken()
    {
        using var scope = new AssertionScope();
        for (var round = 0; round < 5; round++)
        {
            var helped = CareAsync(PlayerId, c => c.RollRestAsync(PlayerId, _tarn, _mira, Ct), 2);
            var own = CareAsync(CoDmId, c => c.RollRestAsync(CoDmId, _mira, null, Ct), 6);
            var answers = await Task.WhenAll(helped, own);
            answers.Count(a => a.Problems.Count == 0).Should().Be(1, "round {0}", round);
            await using var db = pg.NewContext();
            await db.CosmereHeroStates.ExecuteUpdateAsync(s => s.SetProperty(h => h.Play, HeroPlay.None), Ct);
        }
    }

    [Fact]
    public async Task A_short_rest_of_the_party_rolls_for_everyone_but_the_helper_and_keeps_earlier_rolls()
    {
        long[] party = [_tarn, _mira];

        using var scope = new AssertionScope();
        (await CareAsync(PlayerId, c => c.RollPartyAsync(PlayerId, party, null, Ct), 1, 1)).Problems.Should().Equal(HeroDesk.Gone);
        (await CareAsync(OwnerId, c => c.RollPartyAsync(OwnerId, party, _mira, Ct), 5)).Problems.Should().BeEmpty();
        (await SeenAsync(_mira)).State.Play.Rest.Should().BeNull("Mira helps");
        (await SeenAsync(_tarn)).State.Play.Rest.Should().Be(new OpenRest(6, 5, 3, "Mira", _mira));
        (await CareAsync(OwnerId, c => c.RollPartyAsync(OwnerId, party, null, Ct), 4)).Problems.Should().ContainSingle().Which.Should().Contain("Mira");
        // The rest she helped with is over, so she can take one of her own.
        (await CareAsync(PlayerId, c => c.FinishRestAsync(PlayerId, _tarn, 0, 0, Ct))).Problems.Should().BeEmpty();
        (await CareAsync(CoDmId, c => c.RollRestAsync(CoDmId, _mira, null, Ct), 4)).Problems.Should().BeEmpty();
        (await CareAsync(OwnerId, c => c.RollPartyAsync(OwnerId, party, null, Ct), 2)).Problems.Should().BeEmpty();
        (await CareAsync(OwnerId, c => c.RollPartyAsync(OwnerId, party, null, Ct), 6, 6)).Problems.Should().Equal(HeroCare.RestIsOpen);
        (await SeenAsync(_mira)).State.Play.Rest.Should().Be(new OpenRest(6, 4));
    }

    [Fact]
    public async Task A_long_rest_of_the_party_is_all_or_nobody_and_counts_once()
    {
        await CareAsync(PlayerId, c => c.GiveAsync(PlayerId, _tarn, MadeUpRulebook.Weary, 2, null, Ct));
        await InjureAsync(PlayerId, 20);
        await CareAsync(PlayerId, c => c.RollRestAsync(PlayerId, _tarn, null, Ct), 6);
        var shown = new Dictionary<long, DateTime>
        {
            [_tarn] = (await SeenAsync(_tarn)).State.UpdatedAt,
            [_mira] = (await SeenAsync(_mira)).State.UpdatedAt,
        };

        using var scope = new AssertionScope();
        (await CareAsync(PlayerId, c => c.LongRestAsync(PlayerId, shown, Ct))).Problems.Should().Equal(HeroDesk.Gone);
        (await SeenAsync(_tarn)).State.Focus.Should().Be(2, "Mira isn't the player's, so nobody rested");
        (await CareAsync(OwnerId, c => c.LongRestAsync(OwnerId, shown, Ct))).Problems.Should().BeEmpty();
        (await CareAsync(OwnerId, c => c.LongRestAsync(OwnerId, shown, Ct))).Problems.Should().Equal(HeroCare.Changed);

        var hero = await SeenAsync(_tarn);
        var most = CosmereSheetRules.Work(hero.Version.Sheet, MadeUpRulebook.Book).Numbers[CosmereNumber.Health].Amount!.Value;
        (hero.State.Health, hero.State.Focus, hero.State.Play.Injuries.Count, hero.State.Play.Rest).Should().Be((most, 5, 0, null));
        AilmentRules.Exhausted(hero.State.Play, MadeUpRulebook.Play, 1).Should().Be(1);
        (await LogAsync()).Where(l => l.StartsWith("Long")).Should()
            .Equal($"Long rest: Tarn +{most - 1} health, +3 focus, −1 exhaustion, 1 injury healed · Mira +{most - 1} health, +3 focus");
    }
}