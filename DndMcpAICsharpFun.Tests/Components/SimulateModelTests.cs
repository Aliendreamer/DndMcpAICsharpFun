using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.CompanionUI.Pages.Campaigns;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Dice;

namespace DndMcpAICsharpFun.Tests.Components;

/// <summary>The Simulate tab's choices and its line about the roll, without a page.</summary>
public sealed class SimulateModelTests
{
    private readonly List<(RollRequest Request, SimulatedHero Hero, TaskCompletionSource<RollPreview?> Answer)> _asked = [];

    private SimulateModel Model() => new(
        (request, hero) =>
        {
            var answer = new TaskCompletionSource<RollPreview?>();
            _asked.Add((request, hero, answer));
            return answer.Task;
        },
        _ => { });

    private static HeroNow Now(int hp, int max, int exhaustion = 0, params Condition[] conditions) =>
        new(hp, max, 0, [], null, [], [], exhaustion, new HeroFeatures([], [])) { Conditions = conditions };

    private static RollRequest Request(RollPurposeKind kind, string? name = null, RollMode mode = RollMode.Normal,
        params (int Size, int Count)[] dice) =>
        new(dice.ToDictionary(d => d.Size, d => d.Count), mode, new RollPurpose(kind, name), 1);

    private static RollPreview Preview(int? bonus, RollMode mode = RollMode.Normal, Condition[]? advantage = null,
        Condition[]? disadvantage = null, Condition[]? fails = null, ExhaustionOnRoll? exhaustion = null, params string[] reminders) =>
        new(bonus, mode, new ConditionsOnRoll(advantage ?? [], disadvantage ?? [], fails ?? []), exhaustion, reminders);

    [Fact]
    public async Task It_opens_as_the_hero_is_now_and_a_later_read_changes_nothing_until_asked()
    {
        var model = Model();
        model.Follow(null); // not read yet: nothing to take
        model.Follow(Now(0, 20, 2, Condition.Poisoned));

        model.Conditions.Should().BeEquivalentTo([Condition.Poisoned, Condition.Unconscious], "0 hit points");
        model.Exhaustion.Should().Be(2);

        await model.ToggleAsync(Condition.Unconscious);
        await model.ToggleAsync(Condition.Blinded);
        model.Follow(Now(20, 20, 0, Condition.Prone));

        model.Conditions.Should().BeEquivalentTo([Condition.Poisoned, Condition.Blinded]);
        model.Exhaustion.Should().Be(2);

        await model.AsNowAsync();

        model.Conditions.Should().BeEquivalentTo([Condition.Prone]);
        model.Exhaustion.Should().Be(0);
    }

    [Fact]
    public async Task A_hero_without_a_maximum_is_not_unconscious_at_0()
    {
        var model = Model();
        model.Follow(Now(0, 0));

        model.Conditions.Should().BeEmpty();
        await model.SetExhaustionAsync(9);
        model.Exhaustion.Should().Be(HeroStateRules.MaxExhaustion);
    }

    [Fact]
    public async Task The_preview_follows_the_choices_and_a_late_answer_does_not_replace_a_newer_one()
    {
        var model = Model();
        model.Follow(Now(20, 20));
        var first = model.PickedAsync(Request(RollPurposeKind.Initiative));
        var second = model.ToggleAsync(Condition.Poisoned);
        _asked[^1].Hero.Conditions.Should().Contain(Condition.Poisoned);

        _asked[1].Answer.SetResult(Preview(3, RollMode.Disadvantage, disadvantage: [Condition.Poisoned]));
        await second;
        _asked[0].Answer.SetResult(Preview(3));
        await first;

        model.Lines.Should().ContainSingle().Which.Should().Contain("disadvantage").And.Contain("Poisoned");
    }

    [Fact]
    public void The_line_says_what_the_roll_would_be_and_why()
    {
        static string Line(RollRequest request, RollPreview preview) => SimulateModel.Describe(request, preview)[0];

        var attack = Request(RollPurposeKind.WeaponAttack, "Longsword");
        using var scope = new AssertionScope();
        Line(attack, Preview(5, RollMode.Disadvantage, disadvantage: [Condition.Poisoned]))
            .Should().Be("d20 + 5 with disadvantage: Poisoned");
        Line(attack, Preview(-1)).Should().Be("d20 - 1");
        Line(attack, Preview(null)).Should().Be("d20, bonus unknown");
        Line(Request(RollPurposeKind.Save, "Dexterity"), Preview(2, fails: [Condition.Paralyzed]))
            .Should().Be("fails: Paralyzed");
        Line(attack, Preview(5, advantage: [Condition.Invisible], disadvantage: [Condition.Poisoned]))
            .Should().Be("d20 + 5, advantage and disadvantage cancel: Invisible and Poisoned");
        Line(attack, Preview(5, exhaustion: new ExhaustionOnRoll(2, false, 4))).Should().Be("d20 + 5 - 4: Exhaustion 2");
        Line(attack, Preview(5, RollMode.Disadvantage, exhaustion: new ExhaustionOnRoll(3, true, 0)))
            .Should().Be("d20 + 5 with disadvantage: Exhaustion 3");
        Line(attack, Preview(5, RollMode.Disadvantage) with { HeavyLoad = true })
            .Should().Be("d20 + 5 with disadvantage: Heavily encumbered");
        Line(Request(RollPurposeKind.WeaponDamage, "Longsword", dice: (8, 1)), Preview(3)).Should().Be("d8 + 3");
        Line(attack with { Buffs = new HashSet<RollBuff> { RollBuff.Bane, RollBuff.Hex } }, Preview(5))
            .Should().Be("d20 + 5 - d4 (Bane)", "a ticked die is rolled too; Hex does not touch an attack");
        SimulateModel.Describe(Request(RollPurposeKind.Free), Preview(0)).Should().BeEmpty("nothing is picked yet");
        SimulateModel.Describe(attack, Preview(5, reminders: "Frightened: in sight."))
            .Should().Equal("d20 + 5", "Frightened: in sight.");
    }
}