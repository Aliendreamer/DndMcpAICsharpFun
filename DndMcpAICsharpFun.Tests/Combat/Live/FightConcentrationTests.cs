using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;

namespace DndMcpAICsharpFun.Tests.Combat.Live;

/// <summary>Concentration on a fighter: who sets it, when it ends by itself, the save DC and what players see.</summary>
public sealed class FightConcentrationTests
{
    private const long MiraUser = 7;
    private static readonly FightCaller Dm = new(1, CampaignRole.Owner);
    private static readonly FightCaller CoDm = new(2, CampaignRole.CoDm);
    private static readonly FightCaller Mira = new(MiraUser, CampaignRole.Player);
    private static readonly FightCaller Viewer = new(9, CampaignRole.Viewer);

    private static Fighter Hero(long id, long owner = MiraUser, string? concentration = null, int hp = 30, params ConditionTimer[] conditions) =>
        new(id, 100 + id, owner, $"H{id}", null, false, true, 10, 0, 30, hp, 15, conditions, 0, concentration);

    private static Fighter Monster(long id, string? concentration = null) =>
        new(id, null, null, $"M{id}", null, false, false, 10, 0, 30, 30, 15, [], 0, concentration);

    private static FightState S(params Fighter[] fighters) =>
        new(10, 20, "Ambush", DndVersion.Edition2024, 1, null, true, true, fighters, new HashSet<long>());

    private static FightState Run(FightState state, FightCaller caller, FightCommand command)
    {
        var (refusal, change) = FightRules.Decide(state, caller, command);
        refusal.Should().Be(FightRefusal.None);
        change.Should().NotBeNull();
        return FightRules.Apply(state, change!);
    }

    private static Fighter Of(FightState s, long id) => s.Fighters.Single(f => f.Id == id);

    [Fact]
    public void A_name_is_trimmed_blank_clears_it_and_101_characters_are_refused()
    {
        var s = Run(S(Hero(1)), Dm, new SetConcentration(1, "  Bless  "));
        Of(s, 1).Concentration.Should().Be("Bless");
        Of(Run(s, Dm, new SetConcentration(1, "   ")), 1).Concentration.Should().BeNull();
        Of(Run(s, Dm, new SetConcentration(1, null)), 1).Concentration.Should().BeNull();

        Of(Run(S(Hero(1)), Dm, new SetConcentration(1, new string('a', 100))), 1).Concentration.Should().HaveLength(100);
        FightRules.Decide(S(Hero(1)), Dm, new SetConcentration(1, new string('a', 101))).Refusal.Should().Be(FightRefusal.Invalid);
    }

    [Fact]
    public void The_DMs_set_any_fighter_a_player_their_own_hero_and_a_viewer_none()
    {
        var s = S(Hero(1), Hero(2, owner: 99), Monster(3));
        Of(Run(s, Dm, new SetConcentration(3, "Hex")), 3).Concentration.Should().Be("Hex");
        Of(Run(s, CoDm, new SetConcentration(1, "Bless")), 1).Concentration.Should().Be("Bless");
        Of(Run(s, Mira, new SetConcentration(1, "Bless")), 1).Concentration.Should().Be("Bless");
        foreach (var id in new long[] { 2, 3 })
            FightRules.Decide(s, Mira, new SetConcentration(id, "Bless")).Refusal.Should().Be(FightRefusal.NotAllowed);

        // An unknown fighter is not revealed to a player.
        FightRules.Decide(s, Viewer, new SetConcentration(1, "Bless")).Refusal.Should().Be(FightRefusal.NotAllowed);
        FightRules.Decide(s, Mira, new SetConcentration(99, "Bless")).Refusal.Should().Be(FightRefusal.NotAllowed);
        FightRules.Decide(s, Dm, new SetConcentration(99, "Bless")).Refusal.Should().Be(FightRefusal.Invalid);
    }

    [Fact]
    public void Hp_reaching_zero_ends_it_but_a_hit_that_leaves_hp_does_not()
    {
        var s = S(Hero(1, concentration: "Bless", hp: 10));
        Of(Run(s, Dm, new AdjustHp(1, -4)), 1).Concentration.Should().Be("Bless");
        Of(Run(s, Mira, new AdjustHp(1, -10)), 1).Concentration.Should().BeNull();
        Of(Run(s, Dm, new AdjustHp(1, -99)), 1).Concentration.Should().BeNull();
    }

    [Fact]
    public void Only_gaining_an_incapacitating_condition_or_giving_it_rounds_ends_it()
    {
        using var _ = new AssertionScope();
        foreach (var condition in new[] { Condition.Incapacitated, Condition.Paralyzed, Condition.Petrified, Condition.Stunned, Condition.Unconscious })
        {
            var s = S(Hero(1, concentration: "Bless"));
            Of(Run(s, Dm, new ToggleCondition(1, condition)), 1).Concentration.Should().BeNull($"{condition} ends it");
        }

        foreach (var condition in new[] { Condition.Prone, Condition.Poisoned, Condition.Blinded })
            Of(Run(S(Hero(1, concentration: "Bless")), Dm, new ToggleCondition(1, condition)), 1).Concentration.Should().Be("Bless", $"{condition}");

        // Removing such a condition does not clear a spell set afterwards.
        var stunned = S(Hero(1, concentration: "Bless", conditions: new ConditionTimer(Condition.Stunned, null)));
        Of(Run(stunned, Dm, new ToggleCondition(1, Condition.Stunned)), 1).Concentration.Should().Be("Bless");

        var both = S(Hero(1, concentration: "Bless", conditions: [new ConditionTimer(Condition.Stunned, null), new ConditionTimer(Condition.Prone, null)]));
        Of(Run(both, Dm, new SetConditionRounds(1, Condition.Stunned, 2)), 1).Concentration.Should().BeNull();
        Of(Run(both, Dm, new SetConditionRounds(1, Condition.Prone, 2)), 1).Concentration.Should().Be("Bless");
        FightRules.Decide(S(Hero(1, concentration: "Bless")), Dm, new SetConditionRounds(1, Condition.Stunned, 2)).Change.Should().BeNull();
    }

    [Fact]
    public void Save_dc()
    {
        (int Damage, DndVersion Edition, int Expected)[] rows =
        [
            (5, DndVersion.Edition2014, 10), (24, DndVersion.Edition2014, 12), (70, DndVersion.Edition2014, 35),
            (70, DndVersion.Edition2024, 30), (60, DndVersion.Edition2024, 30), (0, DndVersion.Edition2024, 10),
        ];

        using var _ = new AssertionScope();
        foreach (var (damage, edition, expected) in rows)
            FightRules.ConcentrationSaveDc(damage, edition).Should().Be(expected, $"{damage} damage in {edition}");
    }

    [Fact]
    public void Players_see_it_on_player_fighters_and_never_on_monsters()
    {
        var s = S(Hero(1, concentration: "Bless"), Monster(2, "Hex"));
        foreach (var caller in new[] { Mira, Viewer, Dm })
        {
            var view = PlayerFightViews.For(s, caller);
            view.Fighters.Single(f => f.Id == 1).Concentration.Should().Be("Bless");
            view.Fighters.Single(f => f.Id == 2).Concentration.Should().BeNull();
            JsonSerializer.Serialize(view).Should().NotContain("Hex");
        }
    }
}
