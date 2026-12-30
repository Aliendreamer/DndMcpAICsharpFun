using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Corrections;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;
using DndMcpAICsharpFun.Features.Cosmere.Heroes;
using DndMcpAICsharpFun.Tests.Campaign;
using DndMcpAICsharpFun.Tests.Persistence;

using Microsoft.EntityFrameworkCore;

using static DndMcpAICsharpFun.Tests.Campaign.CampaignAccessWorld;

namespace DndMcpAICsharpFun.Tests.Cosmere.Heroes;

/// <summary>What other people do to a Cosmere hero's sheet: gifts, hand-overs, secret items and corrections.</summary>
[Collection("postgres")]
public sealed class CosmereItemTests(PostgresFixture pg) : IAsyncLifetime
{
    private static readonly DateOnly Day = new(2026, 5, 1);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly SessionWorld _w = new(pg);
    private readonly CosmereHeroRepository _repo = new(new TestDb(pg), TimeProvider.System);
    private readonly CosmereItemRepository _items = new(new TestDb(pg));
    private readonly HeroPlaceRepository _places = new(new TestDb(pg));
    private readonly MadeUpHandbook _book = new();
    private long _campaign, _tarn, _mira;

    /// <summary>The player's Tarn and the Co-DM's Mira, both active.</summary>
    public async ValueTask InitializeAsync()
    {
        await _w.SeedUsersAsync();
        _campaign = await CosmereCampaign.SeedAsync(pg, CosmereWorld.Stormlight, null);
        _tarn = await HeroAsync("Tarn", PlayerId, [new("Rope", 3), new("Rope", 2, Carried: false), new("Coat", Worn: true, RecordId: MadeUpRulebook.LeatherCoat)]);
        _mira = await HeroAsync("Mira", CoDmId, [new("rope"), new("Rope", 4, Secret: true)]);
    }

    public ValueTask DisposeAsync()
    {
        _book.Dispose();
        return ValueTask.CompletedTask;
    }

    private Task<long> HeroAsync(string name, long owner, IReadOnlyList<CosmereItem> items) => _w.AsAsync(owner, async () =>
    {
        var id = await _repo.CreateAsync(
            owner, name, CosmereWorld.Stormlight, null, MadeUpRulebook.Whole() with { Equipment = items }, new HeroValues(9, 5, 0, 10m), Ct);
        await _places.ChangeAsync(_campaign, id, Ct);
        return id;
    });

    private Task<CosmereHero> SeenAsync(long hero, long by) => _w.AsAsync(by, async () => (await _repo.GetAsync(hero, Ct))!);

    private async Task<string> ItemsAsync(long hero, long by = CoDmId) =>
        string.Join(", ", (await SeenAsync(hero, by)).Version.Sheet.Equipment.Select(HeroItems.Text));

    private Task<List<CampaignLogEntry>> LogAsync(long by) => _w.AsAsync(by, () => _w.Log.GetByCampaignAsync(_campaign, by));

    private async Task<HandOverResult> HandAsync(long by, long from, long to, CosmereItem item, int quantity)
    {
        var seen = (await SeenAsync(from, by)).Version.Id;
        return await _w.AsAsync(by, () => _items.HandOverAsync(from, to, seen, item, quantity, Ct));
    }

    [Fact]
    public async Task Only_the_DMs_give_and_a_secret_gift_shows_to_its_player_and_the_DMs()
    {
        using var scope = new AssertionScope();
        foreach (var user in new[] { PlayerId, ViewerId, StrangerId })
            (await _w.AsAsync(user, () => _items.GiveAsync(_tarn, new("Lamp"), Ct))).Should().Be(GiftResult.NotAllowed);
        (await _w.AsAsync(OwnerId, () => _items.GiveAsync(_tarn, new("rope", 2), Ct))).Should().Be(GiftResult.Given);
        (await _w.AsAsync(CoDmId, () => _items.GiveAsync(_tarn, new("Odd ring", Secret: true), Ct))).Should().Be(GiftResult.Given);

        const string open = "Rope × 5, Rope × 2 (not carried), Coat (worn)";
        foreach (var (user, sees) in new[] { (PlayerId, true), (OwnerId, true), (ViewerId, false) })
        {
            (await ItemsAsync(_tarn, user)).Should().Be(sees ? open + ", Odd ring (secret)" : open, "user {0}", user);
            (await LogAsync(user)).Count(e => e.PayloadJson.Contains("Odd ring")).Should().Be(sees ? 1 : 0, "the log of user {0}", user);
            (await _w.AsAsync(user, () => _repo.VersionsAsync(_tarn, Ct))).Should().NotContain(v => v.Label.Contains("Odd ring"))
                .And.Subject.Any(v => v.Sheet.Equipment.Any(i => i.Secret)).Should().Be(sees, "the versions of user {0}", user);
        }

        // What lacks the secret item would lose it.
        var filtered = (await SeenAsync(_tarn, ViewerId)).Version;
        await FluentActions.Awaiting(() => _w.AsAsync(PlayerId, () => _repo.SaveAsync(_tarn, filtered.Id, filtered.Sheet, "x", v => v, Ct)))
            .Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task A_secret_item_is_revealed_with_its_line_in_the_log()
    {
        await _w.AsAsync(OwnerId, () => _items.GiveAsync(_tarn, new("Odd ring", Secret: true), Ct));
        await _w.AsAsync(OwnerId, () => _items.GiveAsync(_tarn, new("Old key", 2, Secret: true), Ct));
        var gifts = new HeroGiftRepository(new TestDb(pg), null!, TimeProvider.System);

        using var scope = new AssertionScope();
        (await _w.AsAsync(ViewerId, () => gifts.RevealAsync(_tarn, "Odd ring", Ct))).Should().Be(GiftResult.NotAllowed);
        (await _w.AsAsync(PlayerId, () => gifts.RevealAsync(_tarn, "Odd ring", Ct))).Should().Be(GiftResult.Given);
        (await ItemsAsync(_tarn, ViewerId)).Should().Contain("Odd ring").And.NotContain("Old key");
        (await LogAsync(ViewerId)).Should().ContainSingle(e => e.PayloadJson.Contains("Odd ring"));

        // From the log, as the DM does.
        var entry = (await LogAsync(OwnerId)).Single(e => e.PayloadJson.Contains("Old key"));
        (await _w.AsAsync(OwnerId, () => _w.Log.RevealAsync(entry.Id, _campaign, OwnerId))).Should().Be(GiftResult.Given);
        (await ItemsAsync(_tarn, ViewerId)).Should().Contain("Old key × 2");
    }

    [Fact]
    public async Task Pieces_go_from_one_hero_to_another_and_none_is_lost_or_doubled()
    {
        using var scope = new AssertionScope();
        (await HandAsync(PlayerId, _tarn, _mira, new("Rope", 3), 4)).Should().Be(HandOverResult.NotEnough, "the two at home are another line");
        (await HandAsync(PlayerId, _tarn, _mira, new("Coat", Worn: true, RecordId: MadeUpRulebook.LeatherCoat), 1)).Should().Be(HandOverResult.Worn);
        (await HandAsync(PlayerId, _mira, _tarn, new("rope"), 1)).Should().Be(HandOverResult.NotAllowed, "it is not the player's hero");
        (await HandAsync(ViewerId, _tarn, _mira, new("Rope", 3), 1)).Should().Be(HandOverResult.NotAllowed);
        (await ItemsAsync(_tarn)).Should().Be("Rope × 3, Rope × 2 (not carried), Coat (worn)", "nothing moved yet");

        var stale = (await SeenAsync(_tarn, PlayerId)).Version.Id;
        (await HandAsync(PlayerId, _tarn, _mira, new("Rope", 3), 2)).Should().Be(HandOverResult.Given);
        (await ItemsAsync(_tarn)).Should().Be("Rope, Rope × 2 (not carried), Coat (worn)");
        (await ItemsAsync(_mira)).Should().Be("rope × 3, Rope × 4 (secret)");
        (await _w.AsAsync(PlayerId, () => _items.HandOverAsync(_tarn, _mira, stale, new("Rope", 3), 1, Ct)))
            .Should().Be(HandOverResult.Changed, "the page showed an older sheet");

        (await HandAsync(OwnerId, _mira, _tarn, new("Rope", 4, Secret: true), 4)).Should().Be(HandOverResult.Given);
        (await ItemsAsync(_mira)).Should().Be("rope × 3");
        (await ItemsAsync(_tarn, PlayerId)).Should().EndWith("Rope × 4 (secret)");
        (await LogAsync(ViewerId)).Where(e => e.Kind == CampaignLogKind.HandOver).Should().ContainSingle("the secret one is hidden")
            .Which.PayloadJson.Should().Contain("Rope");
    }

    [Fact]
    public async Task Money_goes_over_only_when_it_is_there()
    {
        Task<HandOverResult> PayAsync(long by, decimal amount) =>
            _w.AsAsync(by, () => _items.HandOverMoneyAsync(_tarn, _mira, amount, Ct));

        using var scope = new AssertionScope();
        (await PayAsync(PlayerId, 10.01m)).Should().Be(HandOverResult.NotEnough);
        (await PayAsync(PlayerId, -1m)).Should().Be(HandOverResult.NotAllowed);
        (await PayAsync(ViewerId, 1m)).Should().Be(HandOverResult.NotAllowed);
        (await PayAsync(PlayerId, 2.5m)).Should().Be(HandOverResult.Given);
        ((await SeenAsync(_tarn, CoDmId)).State.Money, (await SeenAsync(_mira, CoDmId)).State.Money).Should().Be((7.5m, 12.5m));
        var entry = (await LogAsync(ViewerId)).Should().ContainSingle(e => e.Kind == CampaignLogKind.HandOver).Which;
        HandOverLog.Read(entry.PayloadJson)!.Detail.Should().Contain("2.5");
    }

    [Fact]
    public async Task A_DM_corrects_another_ones_hero_between_sessions_and_the_History_says_what()
    {
        var desk = new HeroDesk(_book.Heroes(_repo), _repo);
        async Task<string?> CorrectAsync(long by, long hero, Func<SheetEdit, SheetEdit> change, long? basedOn = null)
        {
            var seen = (await SeenAsync(hero, CoDmId)).Version;
            var saved = await _w.AsAsync(by, () => desk.CorrectAsync(hero, basedOn ?? seen.Id, change(SheetEdit.Of(seen.Sheet)), "a slip", Day, Ct));
            return saved.Problems.Count == 0 ? null : string.Join(" ", saved.Problems);
        }

        var first = (await SeenAsync(_tarn, CoDmId)).Version.Id;
        SheetEdit Lower(SheetEdit e) => e with { Adjustments = new Dictionary<CosmereNumber, int> { [CosmereNumber.Health] = -5 } };

        using var scope = new AssertionScope();
        (await CorrectAsync(PlayerId, _mira, Lower)).Should().NotBeNull("a player corrects nobody");
        (await CorrectAsync(CoDmId, _mira, Lower)).Should().NotBeNull("nor does anyone their own hero");
        (await CorrectAsync(CoDmId, _tarn, e => e)).Should().Be(CorrectionMessages.Of(CorrectionResult.NothingChanged));

        var session = await _w.RunAsync(_campaign);
        (await CorrectAsync(OwnerId, _tarn, Lower)).Should().Be(CorrectionMessages.Of(CorrectionResult.InSession));
        await _w.AsAsync(OwnerId, () => _w.Sessions.EndAsync(_campaign, session.Id, 0, 1, Ct));

        (await CorrectAsync(OwnerId, _tarn, Lower)).Should().BeNull();
        (await CorrectAsync(OwnerId, _tarn, e => e with { Purpose = "x" }, first)).Should().Be(CorrectionMessages.Of(CorrectionResult.Stale));
        var tarn = await SeenAsync(_tarn, PlayerId);
        (tarn.State.Health, tarn.State.Money).Should().Be((4, 10m), "health keeps within the new limit, money is untouched");

        await _w.AsAsync(OwnerId, () => _items.GiveAsync(_tarn, new("Odd ring", Secret: true), Ct));
        (await CorrectAsync(CoDmId, _tarn, e => e with { Purpose = "To sail", Adjustments = new Dictionary<CosmereNumber, int>() })).Should().BeNull();

        foreach (var (user, texts) in new[] { (PlayerId, 3), (ViewerId, 2) })
        {
            var entries = (await _w.AsAsync(user, () => _w.History.ListPageAsync(_campaign, null))).Entries
                .Where(e => e.Kind == HistoryKind.Correction).ToList();
            entries.Should().HaveCount(texts, "user {0}", user);
            var all = string.Join('\n', entries.Select(e => e.Body));
            all.Should().Contain("Health by hand: 0 → -5").And.Contain("To sail");
            all.Contains("Health by hand: -5 → 0").Should().Be(user == PlayerId, "a secret item could be the reason (user {0})", user);
        }
    }

    [Fact]
    public async Task A_dead_hero_is_given_nothing_and_not_corrected()
    {
        await _w.AsAsync(OwnerId, () => _places.MarkAsync(_campaign, _tarn, alive: false, Ct));
        var tarn = await SeenAsync(_tarn, OwnerId);

        using var scope = new AssertionScope();
        (await _w.AsAsync(OwnerId, () => _items.GiveAsync(_tarn, new("Lamp"), Ct))).Should().Be(GiftResult.NotAllowed);
        (await _w.AsAsync(OwnerId, () => _repo.CorrectAsync(
                tarn.Hero, tarn.Version.Id, tarn.Version.Sheet with { Purpose = "x" }, v => v, new CorrectionText("x", null), Day, Ct)))
            .Should().Be(CorrectionResult.Dead);
        // The DM still takes what it carried.
        (await HandAsync(OwnerId, _tarn, _mira, new("Rope", 3), 3)).Should().Be(HandOverResult.Given);
        (await _w.AsAsync(OwnerId, () => _items.HandOverMoneyAsync(_tarn, _mira, 10m, Ct))).Should().Be(HandOverResult.Given);
        (await HandAsync(PlayerId, _tarn, _mira, new("Rope", 2, Carried: false), 1)).Should().Be(HandOverResult.NotAllowed);
    }
}