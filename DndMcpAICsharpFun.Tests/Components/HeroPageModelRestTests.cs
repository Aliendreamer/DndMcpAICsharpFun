using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Live;

using static DndMcpAICsharpFun.Tests.Components.HeroPageData;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The rest states the model's and the panel's tests are told in.</summary>
internal static class RestData
{
    public static readonly DateTime Stamp = new(2026, 12, 24, 10, 0, 0, DateTimeKind.Utc);

    public static RestGains Gains(
        int hp = 0, int tempLost = 0, IReadOnlyList<SlotsLeft>? slots = null, int pact = 0,
        Dictionary<int, int>? dice = null, int exhaustion = 0, IReadOnlyList<CounterBack>? uses = null, int extraHp = 0) =>
        new(hp, tempLost, slots ?? [], pact, dice ?? [], exhaustion, uses ?? [], extraHp);

    public static HeroRestRead Rest(
        RestGains? longPreview = null, RestGains? shortPreview = null, OpenShortRest? open = null, int diceBack = 0,
        DndVersion edition = DndVersion.Edition2014, RestRefusal longRefusal = RestRefusal.None,
        RestRefusal shortRefusal = RestRefusal.None, DateTime? stamp = null, DateTime? lastLong = null,
        IReadOnlyList<SlotChoice>? slotChoices = null, IReadOnlyList<PointChoice>? pointChoices = null,
        ExtraDieChoice? extraDie = null) =>
        new(open, lastLong, stamp ?? Stamp, diceBack, edition, longPreview ?? Gains(), shortPreview ?? Gains(),
            longRefusal, shortRefusal, slotChoices ?? [], pointChoices ?? [], extraDie);

    public static HeroNow Hero(
        int hp = 21, int exhaustion = 0, IReadOnlyList<HitDiceLeft>? dice = null,
        IReadOnlyList<string>? unknown = null) =>
        new(hp, 44, 0, [], null, dice ?? [new HitDiceLeft(10, 4, 5)], unknown ?? [], exhaustion, new([], []));

    public static HeroNowRead Read(HeroRestRead? rest = null, HeroNow? now = null, bool inFight = false) =>
        new(now ?? Hero(), inFight, CampaignId, false, rest ?? Rest());

    public static OpenShortRest Open(params RolledHitDie[] rolls) => new(Stamp, rolls, null);
}

/// <summary>The hero page's rests: which form is open, what it sends, and what a change from elsewhere does.</summary>
public sealed class HeroPageModelRestTests
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private static readonly LiveChange Party = new(CampaignPart.Party, HeroId);
    private static readonly LiveChange Combat = new(CampaignPart.Combat, null);

    private readonly FakeHeroPageSource _source = new();
    private readonly ListLogger _log = new();

    private async Task<HeroPageModel> OpenedAsync(HeroNowRead? now = null, long reader = Owner)
    {
        _source.Access = AccessFor(reader);
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Read(HeroId, Owner, AccessFor(reader), sheet: 1));
        Answer(now ?? RestData.Read());
        var model = new HeroPageModel(_source, new FakeHeroPagePanels(), reader, _log);
        await model.OpenAsync(HeroId, Ct);
        return model;
    }

    private void Answer(HeroNowRead now) => _source.Nows[HeroId] = Task.FromResult<HeroNowRead?>(now);

    // 2014, exhausted, 3 spent d10 and 3 spent d6 of which 4 come back.
    private static HeroNowRead Choosing(int spentBigLeft = 2, DateTime? stamp = null) => RestData.Read(
        RestData.Rest(RestData.Gains(hp: 23, dice: new() { [10] = 3, [6] = 1 }, exhaustion: 1), diceBack: 4, stamp: stamp),
        RestData.Hero(exhaustion: 2, dice: [new HitDiceLeft(10, spentBigLeft, 5), new HitDiceLeft(6, 0, 3)]));

    [Fact]
    public async Task Opening_a_form_changes_nothing()
    {
        var model = await OpenedAsync();

        model.OpenShortForm();
        model.RestForm.Should().Be(RestKind.Short);
        model.OpenLongForm();
        model.RestForm.Should().Be(RestKind.Long);
        model.CloseRestForm();

        model.RestForm.Should().BeNull();
        _source.RestCalls.Should().BeEmpty();
    }

    [Theory]
    [InlineData(Owner, false, true)]
    [InlineData(Viewer, false, false)]
    [InlineData(Owner, true, false)]
    public async Task A_rest_is_offered_to_who_may_change_the_hero_and_not_in_a_fight(long reader, bool fight, bool may)
    {
        var model = await OpenedAsync(RestData.Read(inFight: fight), reader);

        model.CanRest.Should().Be(may);
    }

    [Fact]
    public async Task A_long_rest_sends_the_stamp_of_the_list_shown_and_says_what_came_back()
    {
        var model = await OpenedAsync();
        model.OpenLongForm();
        var gains = RestData.Gains(hp: 23, pact: 1);
        _source.Rested = Task.FromResult(new RestResult(null, RestRefusal.None, Gains: gains));

        await model.TakeLongRestAsync();

        _source.LongRests.Should().ContainSingle().Which.Stamp.Should().Be(RestData.Stamp);
        _source.LongRests[0].Options.HitDice.Should().BeEmpty();
        model.RestForm.Should().BeNull();
        model.RestDone.Should().Be("Long rest taken: +23 HP, 1 warlock slot.");
    }

    [Fact]
    public async Task A_hero_changed_under_the_page_keeps_the_form_with_the_new_list()
    {
        var model = await OpenedAsync();
        model.OpenLongForm();
        _source.Rested = Task.FromResult(new RestResult(null, RestRefusal.Changed));
        Answer(RestData.Read(RestData.Rest(RestData.Gains(hp: 5), stamp: RestData.Stamp.AddMinutes(1))));

        await model.TakeLongRestAsync();

        model.RestForm.Should().Be(RestKind.Long);
        model.LongRead!.LongPreview.Hp.Should().Be(5);
        model.RestAction.Message.Should().Be("This hero changed meanwhile. Look again.");
        model.RestDone.Should().BeNull();
    }

    [Fact]
    public async Task A_second_press_while_the_first_is_saving_does_nothing()
    {
        var model = await OpenedAsync();
        model.OpenLongForm();
        var held = new TaskCompletionSource<RestResult>();
        _source.Rested = held.Task;

        var first = model.TakeLongRestAsync();
        await model.TakeLongRestAsync();
        await model.StartShortRestAsync();

        _source.RestCalls.Should().Equal($"long {HeroId}");
        held.SetResult(new RestResult(null, RestRefusal.None, Gains: RestData.Gains()));
        await first;
    }

    [Fact]
    public async Task Another_hero_opened_while_a_rest_saves_hears_nothing_of_it()
    {
        var model = await OpenedAsync();
        model.OpenLongForm();
        var held = new TaskCompletionSource<RestResult>();
        _source.Rested = held.Task;
        var first = model.TakeLongRestAsync();
        _source.Reads[OtherHeroId] = Task.FromResult<HeroRead?>(Read(OtherHeroId, Owner, AccessFor(Owner)));
        _source.Nows[OtherHeroId] = Task.FromResult<HeroNowRead?>(RestData.Read());
        await model.OpenAsync(OtherHeroId, Ct);
        model.OpenLongForm();
        var reads = _source.NowReads;

        held.SetResult(new RestResult(null, RestRefusal.None, Gains: RestData.Gains(hp: 9)));
        await first;

        model.RestForm.Should().Be(RestKind.Long);
        model.RestDone.Should().BeNull();
        model.RestAction.Busy.Should().BeFalse();
        model.RestAction.Message.Should().BeNull();
        _source.NowReads.Should().Be(reads);
    }

    [Fact]
    public async Task A_new_hero_starts_with_no_form_and_the_first_choices()
    {
        var model = await OpenedAsync(Choosing());
        model.OpenLongForm();
        model.SetAteAndDrank(false);
        model.ChooseDice(10, -1);
        _source.Reads[OtherHeroId] = Task.FromResult<HeroRead?>(Read(OtherHeroId, Owner, AccessFor(Owner)));

        await model.OpenAsync(OtherHeroId, Ct);

        model.RestForm.Should().BeNull();
        model.AteAndDrank.Should().BeTrue();
    }

    [Fact]
    public async Task The_dice_choice_starts_largest_first_stays_within_what_is_spent_and_must_add_up()
    {
        var model = await OpenedAsync(Choosing());
        model.OpenLongForm();

        model.ChoosesDice.Should().BeTrue();
        model.DiceChoice.Should().BeEquivalentTo(new Dictionary<int, int> { [10] = 3, [6] = 1 });
        model.ChooseDice(10, 1); // only 3 d10 are spent
        model.DiceChoice[10].Should().Be(3);
        model.CanTakeLongRest.Should().BeTrue();

        model.ChooseDice(10, -1);

        model.CanTakeLongRest.Should().BeFalse();
        await model.TakeLongRestAsync();
        _source.RestCalls.Should().BeEmpty();

        model.ChooseDice(6, 1);
        model.ChooseDice(6, -1);
        model.ChooseDice(6, 1);
        model.CanTakeLongRest.Should().BeTrue();
        await model.TakeLongRestAsync();
        _source.LongRests.Single().Options.HitDice.Should().BeEquivalentTo(new Dictionary<int, int> { [10] = 2, [6] = 2 });
    }

    [Fact]
    public async Task A_die_count_never_goes_below_zero()
    {
        var model = await OpenedAsync(Choosing());
        model.OpenLongForm();

        model.ChooseDice(6, -1);
        model.ChooseDice(6, -1);

        model.DiceChoice[6].Should().Be(0);
    }

    [Theory]
    [InlineData(2, false)] // one size spent
    [InlineData(4, true)] // two sizes, but all come back
    public async Task No_choice_is_asked_when_there_is_nothing_to_choose(int diceBack, bool both)
    {
        var dice = new[] { new HitDiceLeft(10, 2, 5), new HitDiceLeft(6, both ? 2 : 3, 3) };
        var model = await OpenedAsync(RestData.Read(RestData.Rest(diceBack: diceBack), RestData.Hero(dice: dice)));
        model.OpenLongForm();

        model.ChoosesDice.Should().BeFalse();
        model.CanTakeLongRest.Should().BeTrue();
    }

    [Fact]
    public async Task Without_food_the_list_read_that_way_is_shown_and_sent()
    {
        var unfed = RestData.Rest(RestData.Gains(hp: 23), stamp: RestData.Stamp.AddSeconds(1));
        _source.Rest = options => options.AteAndDrank ? null : unfed;
        var fed = RestData.Rest(RestData.Gains(hp: 23, exhaustion: 1));
        var model = await OpenedAsync(RestData.Read(fed, RestData.Hero(exhaustion: 2)));
        model.OpenLongForm();
        model.AsksAboutFood.Should().BeTrue();

        model.SetAteAndDrank(false);

        model.LongRead.Should().Be(unfed);
        await model.TakeLongRestAsync();
        _source.LongRests.Single().Options.AteAndDrank.Should().BeFalse();
        _source.LongRests.Single().Stamp.Should().Be(unfed.StateStamp);
    }

    [Theory]
    [InlineData(0, DndVersion.Edition2014)]
    [InlineData(2, DndVersion.Edition2024)]
    public async Task Food_is_asked_only_of_an_exhausted_2014_hero(int exhaustion, DndVersion edition)
    {
        var model = await OpenedAsync(
            RestData.Read(RestData.Rest(edition: edition), RestData.Hero(exhaustion: exhaustion)));
        model.OpenLongForm();

        model.AsksAboutFood.Should().BeFalse();
    }

    [Fact]
    public async Task A_live_change_keeps_the_form_and_the_choices_and_refreshes_the_list()
    {
        _source.Rest = _ => RestData.Rest(
            RestData.Gains(hp: 7, dice: new() { [10] = 3, [6] = 1 }), diceBack: 4, stamp: RestData.Stamp.AddMinutes(1));
        var model = await OpenedAsync(Choosing());
        model.OpenLongForm();
        model.SetAteAndDrank(false);
        model.ChooseDice(10, -1);
        model.ChooseDice(6, 1);
        Answer(Choosing(stamp: RestData.Stamp.AddMinutes(1)));

        await model.OnLiveAsync(Party);

        model.RestForm.Should().Be(RestKind.Long);
        model.AteAndDrank.Should().BeFalse();
        model.DiceChoice.Should().BeEquivalentTo(new Dictionary<int, int> { [10] = 2, [6] = 2 });
        model.LongRead!.LongPreview.Hp.Should().Be(7);
    }

    [Fact]
    public async Task The_DMs_short_rest_shows_by_itself_and_stands_in_for_the_start_form()
    {
        var model = await OpenedAsync();
        model.OpenShortForm();
        Answer(RestData.Read(RestData.Rest(open: RestData.Open())));

        await model.OnLiveAsync(Party);

        model.Now!.Rest!.Open.Should().NotBeNull();
        model.RestForm.Should().BeNull();
    }

    [Fact]
    public async Task A_fight_reads_the_rest_again()
    {
        var model = await OpenedAsync(RestData.Read(RestData.Rest(open: RestData.Open())));
        Answer(RestData.Read(inFight: true));

        await model.OnLiveAsync(Combat);

        model.Now!.Rest!.Open.Should().BeNull();
        model.CanRest.Should().BeFalse();
    }

    [Fact]
    public async Task Rolling_finishing_and_cancelling_go_to_the_open_hero_and_the_state_is_read_again()
    {
        var model = await OpenedAsync(RestData.Read(RestData.Rest(open: RestData.Open())));
        var reads = _source.NowReads;

        await model.RollHitDieAsync(10);
        await model.CancelShortRestAsync();
        _source.Rested = Task.FromResult(
            new RestResult(null, RestRefusal.None, Gains: RestData.Gains(hp: 9, pact: 2)));
        Answer(RestData.Read()); // finished, so none is open any more
        await model.FinishShortRestAsync();

        _source.RestCalls.Should().Equal($"roll {HeroId} d10", $"cancel {HeroId}", $"finish {HeroId}");
        _source.NowReads.Should().Be(reads + 3);
        model.RestDone.Should().Be("Short rest finished: +9 HP, 2 warlock slots.");
    }

    [Fact]
    public async Task A_refused_roll_shows_its_sentence()
    {
        var model = await OpenedAsync(RestData.Read(RestData.Rest(open: RestData.Open())));
        _source.Rested = Task.FromResult(new RestResult(null, RestRefusal.NoDiceLeft));

        await model.RollHitDieAsync(10);

        model.RestAction.Message.Should().Be("No Hit Die of that size is left.");
        model.RestAction.Failed.Should().BeTrue();
    }

    [Fact]
    public async Task The_previewed_dice_are_sent_and_a_mismatch_says_they_changed()
    {
        var dice = new Dictionary<int, int> { [10] = 1 };
        var model = await OpenedAsync(RestData.Read(RestData.Rest(RestData.Gains(dice: dice), diceBack: 1)));
        model.OpenLongForm();
        _source.Rested = Task.FromResult(new RestResult(null, RestRefusal.WrongDice));

        await model.TakeLongRestAsync();

        _source.LongRests.Single().Options.HitDice.Should().BeEquivalentTo(dice);
        model.RestAction.Message.Should().Be("The Hit Dice changed meanwhile. Look again.");
    }

    [Fact]
    public async Task A_failed_read_of_the_rest_without_food_hides_the_state_and_its_rests()
    {
        _source.Rest = _ => throw new InvalidOperationException("down");

        var model = await OpenedAsync(RestData.Read(now: RestData.Hero(exhaustion: 2)));

        model.NowFailed.Should().BeTrue();
        model.Now.Should().BeNull();
        model.CanRest.Should().BeFalse();
    }

    [Fact]
    public async Task A_fight_drops_the_open_form_and_the_line_of_the_last_rest()
    {
        var model = await OpenedAsync();
        model.OpenLongForm();
        Answer(RestData.Read(inFight: true));
        await model.OnLiveAsync(Combat);
        Answer(RestData.Read());
        await model.OnLiveAsync(Combat);

        model.RestForm.Should().BeNull();

        _source.Rested = Task.FromResult(new RestResult(null, RestRefusal.None, Gains: RestData.Gains(hp: 9)));
        model.OpenLongForm();
        await model.TakeLongRestAsync();
        model.RestDone.Should().NotBeNull();
        Answer(RestData.Read(inFight: true));
        await model.OnLiveAsync(Combat);

        model.RestDone.Should().BeNull();
    }

    [Fact]
    public async Task A_rest_that_fails_is_logged_with_the_heros_id()
    {
        var model = await OpenedAsync();
        _source.Rested = Task.FromException<RestResult>(new InvalidOperationException("down"));

        await model.StartShortRestAsync();

        model.RestAction.Message.Should().Be(RestTexts.FailedText);
        _log.Entries.Single().Text.Should().Be($"Resting hero {HeroId} failed");
    }
}
