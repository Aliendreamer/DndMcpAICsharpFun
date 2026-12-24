using System.Text;

using Akka.Actor;

using AwesomeAssertions;

using DndMcpAICsharpFun.CompanionUI.Live;
using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.State;
using DndMcpAICsharpFun.Features.Combat.Live;

namespace DndMcpAICsharpFun.Tests.Combat.Live;

/// <summary>Temporary hit points in the fight: the pure rules, what players see, and fights stored before them.</summary>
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

    [Theory]
    [InlineData(20, 5, -24, 1, 0)]
    [InlineData(20, 5, -3, 20, 2)]
    [InlineData(20, 5, -5, 20, 0)]
    [InlineData(20, 0, -7, 13, 0)]
    [InlineData(20, 5, 6, 26, 5)]
    [InlineData(20, 5, int.MinValue, 0, 0)]
    public void Damage_takes_temporary_hit_points_first_and_healing_leaves_them(
        int hp, int temp, int delta, int hpAfter, int tempAfter)
    {
        var after = First(Run(S(Hero(hp, temp)), Dm, new AdjustHp(1, delta)));

        (after.CurrentHp, after.TempHp).Should().Be((hpAfter, tempAfter));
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
    public void Undo_gives_back_both_numbers()
    {
        var hit = Run(S(Hero(temp: 5)), Dm, new AdjustHp(1, -7));

        var undone = First(Run(hit, Dm, new UndoHp(new HpStep(1, 20, 18, null, 5, 0))));

        (undone.CurrentHp, undone.TempHp).Should().Be((20, 5));
    }

    [Fact]
    public void Undo_is_refused_once_the_temporary_hit_points_changed()
    {
        var gained = S(Hero(hp: 20, temp: 9));

        var (refusal, change) = FightRules.Decide(gained, Dm, new UndoHp(new HpStep(1, 20, 20, null, 5, 1)));

        refusal.Should().Be(FightRefusal.HpChanged);
        change.Should().BeNull();
    }

    [Fact]
    public void The_larger_number_of_temporary_hit_points_counts()
    {
        First(Run(S(Hero(temp: 3)), Dm, new GainTempHp(1, 8))).TempHp.Should().Be(8);

        var (refusal, change) = FightRules.Decide(S(Hero(temp: 8)), Dm, new GainTempHp(1, 5));
        refusal.Should().Be(FightRefusal.None);
        change.Should().BeNull("the hero keeps the 8 it has");
    }

    [Fact]
    public void A_player_gains_temporary_hit_points_for_their_own_hero_only()
    {
        First(Run(S(Hero()), Mira, new GainTempHp(1, HeroStateRules.MaxAmount))).TempHp.Should().Be(HeroStateRules.MaxAmount);
        FightRules.Decide(S(Hero()), Other, new GainTempHp(1, 5)).Refusal.Should().Be(FightRefusal.NotAllowed);
        FightRules.Decide(S(Hero()), Viewer, new GainTempHp(1, 5)).Refusal.Should().Be(FightRefusal.NotAllowed);
        FightRules.Decide(S(Hero()), Mira, new GainTempHp(9, 5)).Refusal.Should().Be(FightRefusal.NotAllowed);
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(1, -1)]
    [InlineData(1, HeroStateRules.MaxAmount + 1)]
    [InlineData(2, 5)]
    [InlineData(9, 5)]
    public void Other_amounts_monsters_and_unknown_fighters_are_refused(long fighter, int amount)
    {
        var (refusal, change) = FightRules.Decide(S(Hero(), Monster()), Dm, new GainTempHp(fighter, amount));

        refusal.Should().Be(FightRefusal.Invalid);
        change.Should().BeNull();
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

    [Fact]
    public void The_undo_line_names_what_is_left_of_both()
    {
        FightTrackerRules.UndoText("Mira", -24, 1, 5, 0).Should().Be("Mira: Hit 24, now 1 HP, 0 temporary");
        FightTrackerRules.UndoText("Mira", -3, 20, 5, 2).Should().Be("Mira: Hit 3, now 20 HP, 2 temporary");
        FightTrackerRules.UndoText("Mira", -3, 17, 0, 0).Should().Be("Mira: Hit 3, now 17 HP");
    }

    // ---- fights stored before temporary hit points ----

    private const string OldFighter = """
        {"Id":1,"HeroId":100,"HeroOwnerId":7,"Name":"Mira","PlayerName":null,"Hidden":false,"IsPlayer":true,"InitiativeRoll":10,
         "InitiativeModifier":0,"MaxHp":30,"CurrentHp":20,"Ac":15,"Conditions":[],"AddedOrder":0,"Concentration":"Bless"}
        """;

    private const string OldState = """
        {"CombatId":1,"CampaignId":2,"Name":"Ambush","Edition":"Edition2014","Round":3,"CurrentTurnId":null,
         "FirstTurnPassed":false,"ShowAll":false,"RemovedIds":[],"CampaignEncounterId":null,"Fighters":[FIGHTER]}
        """;

    private static object Read(string json, string manifest)
    {
        using var system = ActorSystem.Create("old-temp-journal");
        var serializer = new FightSerializer((ExtendedActorSystem)system);
        return serializer.FromBinary(Encoding.UTF8.GetBytes(json.Replace("FIGHTER", OldFighter)), manifest);
    }

    [Fact]
    public void A_journaled_start_without_temporary_hit_points_still_loads()
    {
        var started = (FightStarted)Read($$"""{"State":{{OldState}}}""", FightSerializer.StartedManifest);

        First(started.State).Should().Match<Fighter>(f => f.TempHp == 0 && f.CurrentHp == 20 && f.Concentration == "Bless");
    }

    [Fact]
    public void A_journaled_change_without_temporary_hit_points_still_loads()
    {
        var changed = (FightChanged)Read(
            """{"Set":[FIGHTER],"Removed":null,"Turn":null,"ShowAll":null}""", FightSerializer.ChangedManifest);

        changed.Set!.Single().Should().Match<Fighter>(f => f.TempHp == 0 && f.CurrentHp == 20);
    }

    [Fact]
    public void A_fight_snapshot_without_temporary_hit_points_still_loads()
    {
        var state = (FightState)Read(OldState, FightSerializer.StateManifest);

        First(state).TempHp.Should().Be(0);
    }
}
