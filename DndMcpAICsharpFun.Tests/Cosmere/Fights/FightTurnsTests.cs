using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Cosmere.Fights;

namespace DndMcpAICsharpFun.Tests.Cosmere.Fights;

/// <summary>A round and its turns, and what players see of them.</summary>
public sealed class FightTurnsTests
{
    private const int Tarn = 1, Mira = 2, Wolf = 3, Keeper = 4, Rat = 5;

    private static FoeNumbers Numbers(AdversaryRole role) => new("a.record", role, 10, 10, 3, 3, 0, 0, 1, null, 12, 12, 12);

    private static FightState Fight() => FightState.Begin(
    [
        new(0, FightSide.Hero, "Tarn", HeroId: 71), new(0, FightSide.Hero, "Mira", HeroId: 72, Surprised: true, Reaction: false),
        new(0, FightSide.Enemy, "Wolf", Foe: Numbers(AdversaryRole.Rival)), new(0, FightSide.Enemy, "Keeper", Foe: Numbers(AdversaryRole.Boss)),
        new(0, FightSide.Enemy, "Rat", Foe: Numbers(AdversaryRole.Minion), Hidden: true),
    ]);

    private static FightState Do(FightState fight, params FightStep[] steps) => steps.Aggregate(fight, FightTurns.Apply);

    private static FightState Next(FightState fight, bool back = false) => Do(fight, new MovePhase(fight.Round, fight.Phase, back));

    private static Fighter Of(FightState fight, int id) => fight.Fighters.Single(f => f.Id == id);

    [Fact]
    public void A_round_has_its_four_phases_and_everyone_acts_once_but_a_boss_twice()
    {
        using var scope = new AssertionScope();
        var fight = Do(Fight(), new TakeTurn(Tarn));
        (Of(fight, Tarn).Actions, fight.Acting).Should().Be((2, Tarn));

        fight = Next(fight);
        (fight.Phase, fight.Acting, Of(fight, Tarn).Actions).Should().Be((FightPhase.FastEnemies, null, 0), "what is left of a turn is lost");
        fight = Do(fight, new TakeTurn(Keeper));

        fight = Next(fight);
        FightTurns.MayAct(fight, Of(fight, Tarn)).Should().BeFalse("it acted fast");
        FightTurns.MayAct(fight, Of(fight, Mira)).Should().BeTrue();
        Of(Do(fight, new TakeTurn(Mira)), Mira).Actions.Should().Be(3);

        fight = Next(fight);
        FightTurns.MayAct(fight, Of(fight, Keeper)).Should().BeTrue("a boss has a fast and a slow turn");
        FightTurns.MayAct(fight, Of(fight, Wolf)).Should().BeTrue();
        fight = Do(fight, new TakeTurn(Keeper), new EndTurn(Keeper));
        FightTurns.MayAct(fight, Of(fight, Keeper)).Should().BeFalse();

        fight = Next(fight);
        (fight.Round, fight.Phase).Should().Be((2, FightPhase.FastHeroes));
        fight.Fighters.Should().OnlyContain(f => f.Took == null);
    }

    [Fact]
    public void A_phase_moved_from_an_older_view_moves_once_and_goes_back_within_the_round()
    {
        var first = Fight();
        var twice = Do(first, new MovePhase(1, FightPhase.FastHeroes), new MovePhase(1, FightPhase.FastHeroes));

        using var scope = new AssertionScope();
        twice.Phase.Should().Be(FightPhase.FastEnemies);
        Next(twice, back: true).Phase.Should().Be(FightPhase.FastHeroes);
        Next(first, back: true).Should().Be(first, "there is nothing before the round");
    }

    [Fact]
    public void Surprise_ends_after_the_first_turn_and_a_turn_brings_a_reaction()
    {
        var fight = Do(Fight(), new SetReaction(Tarn, false), new TakeTurn(Mira));
        using var scope = new AssertionScope();
        (Of(fight, Mira).Reaction, Of(fight, Mira).Surprised, Of(fight, Tarn).Reaction).Should().Be((true, true, false));
        Of(Do(fight, new EndTurn(Mira)), Mira).Surprised.Should().BeFalse();
        Of(Do(fight, new TakeTurn(Tarn)), Mira).Surprised.Should().BeFalse("another turn ends the one before");
    }

    [Fact]
    public void At_no_health_a_minion_is_defeated_and_the_DM_decides_about_the_others()
    {
        var fight = Do(Fight(), new ChangeNumber(Rat, CosmereNumber.Health, -99), new ChangeNumber(Wolf, CosmereNumber.Health, -99),
            new ChangeNumber(Keeper, CosmereNumber.Focus, 5));

        using var scope = new AssertionScope();
        (Of(fight, Rat).Defeated, Of(fight, Wolf).Defeated, Of(fight, Wolf).Foe!.Health, Of(fight, Keeper).Foe!.Focus).Should().Be((true, false, 0, 3));
        fight.Lines.Should().ContainSingle().Which.Should().Be(new FightNote(1, "Rat is defeated.", Secret: true));
        Of(Do(fight, new TakeTurn(Rat)), Rat).Took.Should().BeNull();
    }

    [Fact]
    public void Those_who_join_get_numbers_and_a_hero_joins_once()
    {
        var wolf = new Fighter(0, FightSide.Enemy, "Wolf", Foe: Numbers(AdversaryRole.Rival));
        var fight = Do(Fight(), new Join([wolf, new(0, FightSide.Hero, "Tarn", HeroId: 71), new(0, FightSide.Hero, "Ossa", HeroId: 73)]));
        var more = Do(fight, new Leave(Wolf), new Join([wolf]));

        using var scope = new AssertionScope();
        fight.Fighters.Select(f => f.Name).Should().Equal("Tarn", "Mira", "Wolf 1", "Keeper", "Rat", "Wolf 2", "Ossa");
        fight.Fighters.Select(f => f.Id).Should().OnlyHaveUniqueItems();
        more.Fighters.Select(f => f.Name).Should().Contain("Wolf 2").And.OnlyHaveUniqueItems();
    }

    [Fact]
    public void A_player_acts_with_their_own_hero_in_its_phase_only()
    {
        var own = new HashSet<long> { 71 };
        var fight = Fight();
        var acting = Do(fight, new TakeTurn(Tarn));
        var other = Do(fight, new TakeTurn(Mira));

        using var scope = new AssertionScope();
        foreach (var (at, step, may) in new (FightState, FightStep, bool)[]
                 {
                     (fight, new TakeTurn(Tarn), true), (fight, new TakeTurn(Mira), false), (fight, new TakeTurn(Wolf), false),
                     (Next(fight), new TakeTurn(Tarn), false), (other, new TakeTurn(Tarn), false),
                     (Next(Next(acting)), new TakeTurn(Tarn), false),
                     (acting, new UseActions(Tarn, 1), true), (fight, new UseActions(Tarn, 1), false), (acting, new EndTurn(Tarn), true),
                     (fight, new SetReaction(Tarn, false), true), (fight, new SetReaction(Mira, true), false),
                     (fight, new MovePhase(1, FightPhase.FastHeroes), false), (fight, new ChangeNumber(Wolf, CosmereNumber.Health, -1), false),
                     (fight, new SetHidden(Rat, false), false), (fight, new SetSurprised(Tarn, false), false), (fight, new Leave(Wolf), false),
                     (fight, new SetDefeated(Wolf, true), false), (fight, new Join([]), false),
                 })
            FightTurns.PlayerMay(at, step, own).Should().Be(may, "{0} at {1}", step, at.Phase);
    }

    [Fact]
    public void Players_get_no_number_of_an_adversary_and_no_trace_of_a_hidden_one()
    {
        var fight = Do(Next(Fight()), new TakeTurn(Rat));

        var seen = PlayerFight.Of(1, "Ford", fight, new HashSet<long> { 71 });

        using var scope = new AssertionScope();
        seen.Fighters.Select(f => f.Name).Should().Equal("Tarn", "Mira", "Wolf", "Keeper");
        seen.Fighters.Should().OnlyContain(f => !f.Acting && (f.Mine != null) == (f.Name == "Tarn"));
        seen.Fighters[0].Mine!.MayAct.Should().BeFalse();
        // The words a page or a tool could get out of it.
        JsonSerializer.Serialize(seen).Should().NotContainAny("Rat", "Health", "Focus", "Deflect", "Physical", "Role", "a.record", "Hidden");
    }
}