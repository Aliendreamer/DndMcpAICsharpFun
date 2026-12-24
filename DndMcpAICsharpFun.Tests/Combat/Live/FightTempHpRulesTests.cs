using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Combat.Live;

namespace DndMcpAICsharpFun.Tests.Combat.Live;

/// <summary>Temporary hit points in the fight: the pure rules, and what players see.</summary>
public sealed class FightTempHpRulesTests
{
    private const long MiraUser = 7;
    private static readonly FightCaller Dm = new(1, CampaignRole.Owner);
    private static readonly FightCaller Mira = new(MiraUser, CampaignRole.Player);
    private static readonly FightCaller Other = new(8, CampaignRole.Player);
    private static readonly FightCaller Viewer = new(9, CampaignRole.Viewer);

    private static Fighter Hero(int hp = 20, int temp = 0, int max = 30, string? concentration = null) =>
        new(1, 100, MiraUser, "Mira", null, false, true, 10, 0, max, hp, null, [], 0, concentration, temp);

    private static Fighter Monster() => new(2, null, null, "Ogre", null, false, false, 5, 0, 40, 40, null, [], 1);

    private static FightState S(params Fighter[] fighters) =>
        new(10, 20, "Ambush", DndVersion.Edition2024, 1, null, false, false, fighters, new HashSet<long>());

    private static FightState Run(FightState state, FightCaller caller, FightCommand command)
    {
        var (refusal, change) = FightRules.Decide(state, caller, command);
        refusal.Should().Be(FightRefusal.None);
        change.Should().NotBeNull();
        return FightRules.Apply(state, change!);
    }

    private static Fighter First(FightState state) => state.Fighters.Single(f => f.Id == 1);

    [Fact]
    public void Damage_takes_temporary_hit_points_first_and_healing_leaves_them()
    {
        (int Hp, int Temp, int Delta, int HpAfter, int TempAfter)[] rows =
        [
            (20, 5, -24, 1, 0), (20, 5, -3, 20, 2), (20, 5, -5, 20, 0),
            (20, 0, -7, 13, 0), (20, 5, 6, 26, 5), (20, 5, int.MinValue, 0, 0),
        ];

        using var _ = new AssertionScope();
        foreach (var r in rows)
        {
            var after = First(Run(S(Hero(r.Hp, r.Temp)), Dm, new AdjustHp(1, r.Delta)));

            (after.CurrentHp, after.TempHp).Should().Be((r.HpAfter, r.TempAfter), $"row {r}");
        }
    }

    [Fact]
    public void A_hit_temporary_hit_points_take_whole_keeps_concentration_and_returns_a_step()
    {
        var before = S(Hero(temp: 5, concentration: "Bless"));
        var command = new AdjustHp(1, -4);
        var (_, change) = FightRules.Decide(before, Dm, command);

        var step = FightRules.StepOf(before, command, change!);

        step.Should().Be(new HpStep(1, 20, 20, "Bless", 5, 1));
        First(FightRules.Apply(before, change!)).Concentration.Should().Be("Bless");
    }

    [Fact]
    public void Undo_gives_back_both_numbers_until_the_temporary_hit_points_changed()
    {
        var hit = Run(S(Hero(temp: 5)), Dm, new AdjustHp(1, -7));

        var undone = First(Run(hit, Dm, new UndoHp(new HpStep(1, 20, 18, null, 5, 0))));

        (undone.CurrentHp, undone.TempHp).Should().Be((20, 5));

        var gained = S(Hero(hp: 20, temp: 9));

        var (refusal, change) = FightRules.Decide(gained, Dm, new UndoHp(new HpStep(1, 20, 20, null, 5, 1)));

        refusal.Should().Be(FightRefusal.HpChanged);
        change.Should().BeNull();
    }

    [Fact]
    public void Gaining_keeps_the_larger_number_on_the_players_own_hero_and_refuses_the_rest()
    {
        First(Run(S(Hero(temp: 3)), Dm, new GainTempHp(1, 8))).TempHp.Should().Be(8);

        var (refusal, change) = FightRules.Decide(S(Hero(temp: 8)), Dm, new GainTempHp(1, 5));
        refusal.Should().Be(FightRefusal.None);
        change.Should().BeNull("the hero keeps the 8 it has");

        First(Run(S(Hero()), Mira, new GainTempHp(1, HeroStateRules.MaxAmount))).TempHp.Should().Be(HeroStateRules.MaxAmount);
        FightRules.Decide(S(Hero()), Other, new GainTempHp(1, 5)).Refusal.Should().Be(FightRefusal.NotAllowed);
        FightRules.Decide(S(Hero()), Viewer, new GainTempHp(1, 5)).Refusal.Should().Be(FightRefusal.NotAllowed);
        FightRules.Decide(S(Hero()), Mira, new GainTempHp(9, 5)).Refusal.Should().Be(FightRefusal.NotAllowed);

        (long Fighter, int Amount)[] rows = [(1, 0), (1, -1), (1, HeroStateRules.MaxAmount + 1), (2, 5), (9, 5)];

        using var _ = new AssertionScope();
        foreach (var (fighter, amount) in rows)
        {
            var (answer, written) = FightRules.Decide(S(Hero(), Monster()), Dm, new GainTempHp(fighter, amount));

            answer.Should().Be(FightRefusal.Invalid, $"fighter {fighter}, amount {amount}");
            written.Should().BeNull($"fighter {fighter}, amount {amount}");
        }
    }

    [Fact]
    public void Players_see_temporary_hit_points_where_they_see_hit_points()
    {
        var monster = Monster() with { TempHp = 4 };

        var masked = PlayerFightViews.For(S(Hero(temp: 5), monster), Other).Fighters;
        var all = PlayerFightViews.For(S(Hero(temp: 5), monster) with { ShowAll = true }, Other).Fighters;

        masked.Select(f => f.TempHp).Should().Equal(5, 0);
        all.Select(f => f.TempHp).Should().Equal(5, 4);
    }
}
