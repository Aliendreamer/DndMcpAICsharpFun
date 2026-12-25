using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Dice;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Dice;

public sealed class AuraRulesTests
{
    private static CharacterSheet Paladin(int cha, int level = 6)
    {
        var s = new CharacterSheet { Charisma = cha };
        s.SetSingleClass("Paladin", "", level);
        s.Features.Add(new CharacterFeature { Name = "Aura of Protection" });
        return s;
    }

    private static CharacterSheet Fighter()
    {
        var s = new CharacterSheet();
        s.SetSingleClass("Fighter", "", 6);
        return s;
    }

    private static readonly IReadOnlyDictionary<long, AuraState> NoStates = new Dictionary<long, AuraState>();

    [Fact]
    public void Ally_in_aura_gets_paladin_cha()
    {
        var party = new[] { new AuraMember(1, "Pal", Paladin(16)), new AuraMember(2, "Fig", Fighter()) };
        var states = new Dictionary<long, AuraState> { [2] = new(true, true) };
        AuraRules.Covering(2, party, states).Should().Be(new AuraSource("Pal", 3));
    }

    [Fact]
    public void Ally_outside_aura_gets_none()
    {
        var party = new[] { new AuraMember(1, "Pal", Paladin(16)), new AuraMember(2, "Fig", Fighter()) };
        AuraRules.Covering(2, party, NoStates).Should().BeNull();
    }

    [Fact]
    public void Paladin_covers_self_when_on()
    {
        var party = new[] { new AuraMember(1, "Pal", Paladin(16)) };
        AuraRules.Covering(1, party, NoStates).Should().Be(new AuraSource("Pal", 3));
    }

    [Fact]
    public void Paladin_with_aura_off_covers_nobody()
    {
        var party = new[] { new AuraMember(1, "Pal", Paladin(16)), new AuraMember(2, "Fig", Fighter()) };
        var states = new Dictionary<long, AuraState> { [1] = new(false, false), [2] = new(true, true) };
        AuraRules.Covering(1, party, states).Should().BeNull();
        AuraRules.Covering(2, party, states).Should().BeNull();
    }

    [Fact]
    public void An_incapacitated_paladin_covers_nobody_and_the_next_one_counts()
    {
        var party = new[]
        {
            new AuraMember(1, "Down", Paladin(18), Incapacitated: true), new AuraMember(2, "Up", Paladin(14)),
            new AuraMember(3, "Fig", Fighter()),
        };
        var states = new Dictionary<long, AuraState> { [3] = new(true, true) };

        AuraRules.Covering(3, party, states).Should().Be(new AuraSource("Up", 2));
        AuraRules.Covering(1, party, NoStates).Should().BeNull("not even itself");
    }

    [Fact]
    public void Two_paladins_take_highest()
    {
        var party = new[]
        {
            new AuraMember(1, "Low", Paladin(14)), new AuraMember(2, "High", Paladin(18)), new AuraMember(3, "Fig", Fighter()),
        };
        var states = new Dictionary<long, AuraState> { [3] = new(true, true) };
        AuraRules.Covering(3, party, states).Should().Be(new AuraSource("High", 4));
    }

    [Fact]
    public void Range_label_is_30_ft_from_level_18()
    {
        foreach (var (level, label) in new[] { (6, "10 ft"), (17, "10 ft"), (18, "30 ft"), (20, "30 ft") })
            AuraRules.RangeLabel(Paladin(16, level)).Should().Be(label, $"level {level}");
    }
}
