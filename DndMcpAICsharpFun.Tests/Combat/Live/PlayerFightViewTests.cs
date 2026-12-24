using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Combat;
using DndMcpAICsharpFun.Features.Combat.Live;

namespace DndMcpAICsharpFun.Tests.Combat.Live;

/// <summary>What players and viewers may see of the DM's fight: the one masking function.</summary>
public sealed class PlayerFightViewTests
{
    private const long MiraUser = 7;
    private static readonly FightCaller Dm = new(1, CampaignRole.Owner);
    private static readonly FightCaller Mira = new(MiraUser, CampaignRole.Player);
    private static readonly FightCaller Viewer = new(9, CampaignRole.Viewer);

    private static Fighter Monster(long id, int hp, int max, string name = "Real Dragon", string? playerName = null,
        bool hidden = false, int? ac = 23, int? roll = 10, int added = 0, params ConditionTimer[] conditions) =>
        new(id, null, null, name, playerName, hidden, false, roll, 0, max, hp, ac, conditions, added);

    private static Fighter Hero(long id, int hp, int max, long owner = MiraUser, long? heroId = 100, int? roll = 10, int added = 0,
        bool hidden = false, string name = "Mira", string? playerName = null, int? ac = 16) =>
        new(id, heroId, heroId is null ? null : owner, name, playerName, hidden, true, roll, 0, max, hp, ac, [], added);

    private static FightState S(bool showAll, long? current, params Fighter[] fighters) =>
        new(10, 20, "Ambush", DndVersion.Edition2024, 3, current, true, showAll, fighters, new HashSet<long>());

    private static PlayerFighter One(FightState s, FightCaller caller, long id) =>
        PlayerFightViews.For(s, caller).Fighters.Single(f => f.Id == id);

    [Fact]
    public void Monster_states()
    {
        (int Hp, int Max, HealthState? Expected)[] rows =
        [
            (20, 20, HealthState.Unhurt), (19, 20, HealthState.Hurt), (11, 20, HealthState.Hurt),
            (10, 20, HealthState.Bloodied), (1, 20, HealthState.Bloodied), (0, 20, HealthState.Down),
            (int.MaxValue, int.MaxValue, HealthState.Unhurt), (1_100_000_000, int.MaxValue, HealthState.Hurt),
            (1_073_741_823, int.MaxValue, HealthState.Bloodied),
            (0, 0, null),
        ];

        using var _ = new AssertionScope();
        foreach (var r in rows)
            One(S(false, null, Monster(1, r.Hp, r.Max)), Viewer, 1).State.Should().Be(r.Expected, $"{r.Hp} of {r.Max}");
    }

    [Fact]
    public void Exhaustion_is_on_a_shown_heros_fighter_only()
    {
        var state = S(false, null, Hero(1, 20, 20), Hero(2, 20, 20, heroId: 101, hidden: true, name: "Secret"),
            Monster(3, 10, 10));
        var levels = new Dictionary<long, int> { [100] = 2, [101] = 3 };

        var view = PlayerFightViews.For(state, Viewer, levels);

        view.Fighters.Single(f => f.Id == 1).Exhaustion.Should().Be(2);
        view.Fighters.Single(f => f.Id == 3).Exhaustion.Should().Be(0);
        view.Fighters.Should().HaveCount(2, "the hidden hero is left out with its level");
        PlayerFightViews.For(state, Viewer).Fighters.Should().OnlyContain(f => f.Exhaustion == 0);
    }

    [Fact]
    public void Monster_numbers_are_null_until_show_all()
    {
        var hidden = One(S(false, null, Monster(1, 137, 200)), Viewer, 1);
        hidden.CurrentHp.Should().BeNull();
        hidden.MaxHp.Should().BeNull();
        hidden.Ac.Should().BeNull();

        var shown = One(S(true, null, Monster(1, 137, 200)), Viewer, 1);
        shown.CurrentHp.Should().Be(137);
        shown.MaxHp.Should().Be(200);
        shown.Ac.Should().Be(23);
        shown.State.Should().Be(HealthState.Hurt);
    }

    [Fact]
    public void Show_all_keeps_hidden_fighters_and_player_names()
    {
        var state = S(true, null,
            Monster(1, 10, 10, name: "Ancient Red Dragon", playerName: "Cloaked figure"),
            Monster(2, 10, 10, name: "Ambusher", hidden: true));
        var view = PlayerFightViews.For(state, Viewer);
        view.Fighters.Should().ContainSingle().Which.Name.Should().Be("Cloaked figure");
        JsonSerializer.Serialize(view).Should().NotContain("Ancient Red Dragon").And.NotContain("Ambusher");
    }

    [Fact]
    public void Hidden_fighter_is_absent_and_its_turn_says_dm_is_acting()
    {
        var state = S(false, 2, Monster(1, 10, 10, roll: 5), Monster(2, 10, 10, hidden: true, roll: 20), Hero(3, 5, 9, roll: 1));
        foreach (var caller in new[] { Viewer, Mira, Dm })
        {
            var view = PlayerFightViews.For(state, caller);
            view.DmIsActing.Should().BeTrue();
            view.Fighters.Select(f => f.Id).Should().Equal(1, 3);
            view.Fighters.Should().OnlyContain(f => !f.IsCurrent);
        }
    }

    [Fact]
    public void A_hidden_fighter_of_the_callers_own_is_absent_and_the_current_one_is_marked_in_initiative_order()
    {
        var own = S(false, null, Hero(1, 5, 9, hidden: true), Hero(2, 5, 9, owner: 99, heroId: 101));
        PlayerFightViews.For(own, Mira).Fighters.Select(f => f.Id).Should().Equal(2);

        var current = PlayerFightViews.For(
            S(false, 1, Monster(1, 10, 10, roll: 5), Monster(2, 10, 10, hidden: true, roll: 20)), Viewer);
        current.DmIsActing.Should().BeFalse();
        current.Fighters.Single().IsCurrent.Should().BeTrue();

        // Before the first turn is passed the top of the order acts, hidden or not.
        var first = S(false, null, Monster(1, 10, 10, roll: 5), Monster(2, 10, 10, hidden: true, roll: 20));
        PlayerFightViews.For(first, Viewer).DmIsActing.Should().BeTrue();

        var order = S(false, null, Monster(1, 10, 10, roll: 5), Monster(2, 10, 10, roll: 20), Monster(3, 10, 10, roll: null));
        PlayerFightViews.For(order, Viewer).Fighters.Select(f => f.Id).Should().Equal(2, 1, 3);
    }

    [Fact]
    public void Heroes_and_heroless_players_show_hp()
    {
        var state = S(false, null, Hero(1, 24, 31), Hero(2, 9, 40, heroId: null));
        foreach (var id in new long[] { 1, 2 })
        {
            var f = One(state, Viewer, id);
            f.CurrentHp.Should().NotBeNull();
            f.MaxHp.Should().NotBeNull();
            f.State.Should().BeNull();
            f.Ac.Should().BeNull();
        }
        One(state, Viewer, 1).CurrentHp.Should().Be(24);
        One(S(true, null, Hero(1, 24, 31)), Viewer, 1).Ac.Should().Be(16);
    }

    [Fact]
    public void Player_name_also_masks_a_player_style_fighter()
    {
        var state = S(false, null, Hero(1, 5, 9, name: "Mira Real", playerName: "The stranger"), Hero(2, 5, 9, heroId: null, name: "Bob"));
        One(state, Viewer, 1).Name.Should().Be("The stranger");
        One(state, Viewer, 2).Name.Should().Be("Bob");
        JsonSerializer.Serialize(PlayerFightViews.For(state, Viewer)).Should().NotContain("Mira Real");
    }

    [Fact]
    public void Only_my_fighter_on_its_turn_has_actions_and_viewers_and_the_dm_have_none()
    {
        var state = S(false, 1, Hero(1, 5, 9, roll: null), Hero(2, 5, 9, owner: 99, heroId: 101, roll: null, added: 1), Monster(3, 5, 9, roll: null, added: 2));
        var mine = One(state, Mira, 1);
        mine.IsMine.Should().BeTrue();
        mine.CanSetInitiative.Should().BeTrue();
        mine.CanChangeHp.Should().BeTrue();
        mine.CanEndTurn.Should().BeTrue();
        foreach (var id in new long[] { 2, 3 })
        {
            var other = One(state, Mira, id);
            other.IsMine.Should().BeFalse();
            other.CanSetInitiative.Should().BeFalse();
            other.CanChangeHp.Should().BeFalse();
            other.CanEndTurn.Should().BeFalse();
        }

        var theirTurn = S(false, 2, Hero(1, 5, 9), Hero(2, 5, 9, owner: 99, heroId: 101, roll: 1));
        One(theirTurn, Mira, 1).CanEndTurn.Should().BeFalse();

        var watched = S(false, 1, Hero(1, 5, 9));
        foreach (var caller in new[] { Viewer, new FightCaller(MiraUser, null), new FightCaller(MiraUser, CampaignRole.Viewer) })
        {
            var f = One(state, caller, 1);
            f.IsMine.Should().BeFalse();
            f.CanSetInitiative.Should().BeFalse();
            f.CanChangeHp.Should().BeFalse();
            f.CanEndTurn.Should().BeFalse();
        }

        var masked = S(false, null, Monster(1, 137, 200), Hero(2, 5, 9, owner: 1));
        var asDm = One(masked, Dm, 1);
        asDm.CurrentHp.Should().BeNull();
        asDm.Ac.Should().BeNull();
        One(masked, Dm, 2).IsMine.Should().BeFalse();
        One(masked, Dm, 2).CanChangeHp.Should().BeFalse();

        var passed = S(false, null, Monster(1, 5, 9, roll: 14, conditions: new ConditionTimer(Condition.Prone, 2)));
        var seen = One(passed, Viewer, 1);
        seen.Initiative.Should().Be(14);
        seen.Conditions.Should().ContainSingle().Which.Should().Be(new ConditionTimer(Condition.Prone, 2));
    }

    [Fact]
    public void No_secret_in_the_serialized_view()
    {
        var state = S(false, 1,
            Monster(1, 137, 137, name: "Adult Red Dragon", playerName: "Cloaked figure"),
            Monster(2, 5, 5, name: "Secret Assassin", hidden: true),
            Hero(3, 24, 31));
        foreach (var caller in new[] { Viewer, Mira, Dm })
        {
            var json = JsonSerializer.Serialize(PlayerFightViews.For(state, caller));
            json.Should().NotContain("Adult Red Dragon").And.NotContain("137").And.NotContain("23").And.NotContain("Secret Assassin");
        }
    }
}