using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Campaigns.Rests;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Resolution;

using static DndMcpAICsharpFun.Tests.Components.HeroPageData;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The Bastion on the hero page: its bonuses, and "Rested in the Bastion" on a rest.</summary>
public sealed class HeroBoonModelTests
{
    private static CancellationToken Ct => Xunit.TestContext.Current.CancellationToken;

    private readonly FakeHeroPageSource _source = new();

    private async Task<HeroPageModel> OpenedAsync(HeroNowRead now, long reader = Owner, long heroOwner = Owner)
    {
        _source.Access = AccessFor(reader);
        _source.Reads[HeroId] = Task.FromResult<HeroRead?>(Read(HeroId, heroOwner, AccessFor(reader), sheet: 1));
        _source.Nows[HeroId] = Task.FromResult<HeroNowRead?>(now);
        var model = new HeroPageModel(_source, new FakeHeroPagePanels(), reader, new ListLogger());
        await model.OpenAsync(HeroId, Ct);
        return model;
    }

    private static ActiveBoon Boon(
        BonusEffect effect, int? uses = null, int? daysLeft = null, IReadOnlyList<string>? picks = null,
        string key = "charm", int level = 5) =>
        new(
            new Boon(key, 1, daysLeft is null ? null : 8, uses, level, [.. picks ?? []]),
            new BastionBonus("Hall", key, key, BonusWhen.Order, null, 7, uses, effect, false, false, "The book's words."),
            daysLeft);

    private static readonly BonusEffect Spell = new(BonusEffectKind.Spell, Spell: "Bless");
    private static readonly BonusEffect Slot = new(BonusEffectKind.Slot, MaxSlotLevel: 2, Count: 1);

    private static HeroNowRead With(HeroNow now, params ActiveBoon[] boons) =>
        RestData.Read(now: now with { Boons = boons });

    [Fact]
    public void A_bonus_says_what_it_does_how_long_and_how_often()
    {
        var effects = new (ActiveBoon Boon, string Effect)[]
        {
            (Boon(Spell), "Cast Bless"),
            (Boon(new(BonusEffectKind.Saves, Count: 2), picks: ["Wisdom", "Dexterity"]),
                "Advantage on Wisdom and Dexterity saving throws"),
            (Boon(new(BonusEffectKind.Skill, Count: 1), picks: ["Stealth"]), "Proficient in Stealth"),
            (Boon(Slot), "Get back a used spell slot of level 2 or lower"),
            (Boon(new(BonusEffectKind.TempHp, PerLevel: 5, OnlyInBastion: true)),
                "5 temporary HP per level on a long rest in the Bastion"),
            (Boon(new(BonusEffectKind.TempHp, PerLevel: 2, GiversLevel: true), level: 5),
                "10 temporary HP on a long rest"),
            (Boon(new(BonusEffectKind.Text)), "The book's words."),
        };
        var days = new (int? Left, string? Text)[]
        {
            (null, null), (0, "last day"), (1, "1 day left"), (5, "5 days left"),
        };
        var uses = new (int? Left, string? Text)[] { (null, null), (1, "1 use left"), (3, "3 uses left") };

        using var _ = new AssertionScope();
        foreach (var (boon, text) in effects) BoonTexts.Effect(boon).Should().Be(text);
        foreach (var (left, text) in days) BoonTexts.Days(left).Should().Be(text);
        foreach (var (left, text) in uses) BoonTexts.Uses(left).Should().Be(text);
    }

    [Fact]
    public async Task Who_is_offered_Use_and_Take_away()
    {
        var charm = Boon(Spell, uses: 1);
        var forever = Boon(new(BonusEffectKind.Text), key: "words");
        var rows = new (long Reader, long HeroOwner, bool Fight, bool Use, bool Drop)[]
        {
            (Player, Player, false, true, false),
            (Owner, Player, false, true, true),
            (CoDm, Player, false, true, true),
            (Player, Owner, false, false, false),
            (Viewer, Player, false, false, false),
            (Player, Player, true, false, false),
        };
        using var _ = new AssertionScope();
        foreach (var row in rows)
        {
            var model = await OpenedAsync(
                With(RestData.Hero(), charm, forever) with { InFight = row.Fight }, row.Reader, row.HeroOwner);

            var who = $"{row.Reader} on the hero of {row.HeroOwner}, fight {row.Fight}";
            model.CanUseBoon(charm).Should().Be(row.Use, who);
            model.CanUseBoon(forever).Should().BeFalse("it has no uses");
            model.CanDropBoons.Should().Be(row.Drop, who);
        }
    }

    [Fact]
    public async Task A_slot_bonus_asks_which_used_slot_of_a_level_it_reaches()
    {
        var sacred = Boon(Slot, uses: 1, key: "sacred");
        var now = RestData.Hero() with
        {
            Slots = [new SlotsLeft(1, 1, 4), new SlotsLeft(2, 2, 2), new SlotsLeft(3, 0, 2)],
            Pact = new SlotsLeft(2, 0, 1),
        };
        var model = await OpenedAsync(With(now, sacred));

        await model.UseBoonAsync(sacred);

        model.SlotAsked.Should().Be("sacred");
        _source.Steps.Should().BeEmpty("the slot is asked for first");
        // Level 2 has nothing used and level 3 is above the bonus.
        model.BoonSlots(sacred).Should().Equal(new BoonSlot(1), new BoonSlot(2, Pact: true));

        await model.UseBoonSlotAsync(new BoonSlot(2, Pact: true));

        _source.Steps.Should().Equal((HeroId, new HeroStep.UseBoon("sacred", 2, true)));
        model.SlotAsked.Should().BeNull();
    }

    [Fact]
    public async Task Taking_a_bonus_away_is_asked_first()
    {
        var model = await OpenedAsync(With(RestData.Hero(), Boon(Spell, uses: 1)));

        await model.DropBoonAsync();
        model.AskDropBoon("charm");
        var asked = model.DropAsked;
        var before = _source.Steps.Count;
        await model.DropBoonAsync();

        using var _ = new AssertionScope();
        (asked, before).Should().Be(("charm", 0));
        _source.Steps.Should().Equal((HeroId, new HeroStep.DropBoon("charm")));
    }

    [Fact]
    public async Task Rested_in_the_Bastion_is_asked_when_it_gives_something_and_goes_with_the_long_rest()
    {
        var there = RestData.Gains(hp: 10) with { TempHp = 25, Boons = ["Sanctuary Charm"] };
        var model = await OpenedAsync(RestData.Read(RestData.Rest(RestData.Gains(hp: 10))));
        model.OpenLongForm();
        model.AsksLongInBastion.Should().BeFalse();
        model.SetLongInBastion(true);
        await model.TakeLongRestAsync();
        _source.LongRests[^1].Options.InBastion.Should().BeFalse("nothing was asked");

        _source.Nows[HeroId] = Task.FromResult<HeroNowRead?>(RestData.Read(
            RestData.Rest(RestData.Gains(hp: 10)) with { BastionGivesLong = true, LongThere = there }));
        model = await OpenedAsync((await _source.Nows[HeroId])!);
        model.OpenLongForm();

        model.AsksLongInBastion.Should().BeTrue();
        model.LongInBastion.Should().BeFalse("off at first");
        RestTexts.Gains(model.LongGains!).Should().Equal("+10 HP");
        model.SetLongInBastion(true);
        RestTexts.Gains(model.LongGains!).Should().Equal("+10 HP", "25 temporary HP", "Sanctuary Charm");
        await model.TakeLongRestAsync();
        _source.LongRests[^1].Options.InBastion.Should().BeTrue();
    }

    [Fact]
    public async Task Rested_in_the_Bastion_goes_with_finishing_a_short_rest()
    {
        var there = RestData.Gains() with { Boons = ["Sacred Refreshment"] };
        var rest = RestData.Rest(open: RestData.Open());
        var model = await OpenedAsync(RestData.Read(rest));
        model.AsksShortInBastion.Should().BeFalse();

        model = await OpenedAsync(RestData.Read(rest with { BastionGivesShort = true, ShortThere = there }));
        model.AsksShortInBastion.Should().BeTrue();
        model.ShortInBastion.Should().BeFalse("off at first");
        model.SetShortInBastion(true);

        model.ShortGains.Should().Be(there);
        await model.FinishShortRestAsync();
        _source.Finishes.Single().InBastion.Should().BeTrue();
    }
}