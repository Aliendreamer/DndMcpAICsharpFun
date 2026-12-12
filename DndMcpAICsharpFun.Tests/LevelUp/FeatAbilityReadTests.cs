using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.CharacterAdvice;

using Xunit;

namespace DndMcpAICsharpFun.Tests.LevelUp;

/// <summary>The feat <c>ability</c> field as the books store it, read into alternatives.</summary>
public sealed class FeatAbilityReadTests
{
    private static IReadOnlyList<FeatAbility>? Read(string abilityJson)
    {
        using var doc = JsonDocument.Parse($$"""{"ability": {{abilityJson}}}""");
        return EntityOptionProvider.FeatAbilityOf(doc.RootElement.Clone());
    }

    [Fact]
    public void GreatWeaponMasterXphb_FixedStrength()
    {
        var a = Read("""[{"str": 1}]""")!.Single();
        a.Fixed.Should().BeEquivalentTo(new Dictionary<string, int> { ["STR"] = 1 });
        a.ChooseFrom.Should().BeEmpty();
    }

    [Fact]
    public void AthletePhb_ChooseAmountOne_AndAthleteXphb_AmountDefaultsToOne()
    {
        var phb = Read("""[{"choose": {"from": ["str", "dex"], "amount": 1}}]""")!.Single();
        var xphb = Read("""[{"choose": {"from": ["str", "dex"]}}]""")!.Single();
        phb.Should().BeEquivalentTo(xphb);
        xphb.ChooseFrom.Should().Equal("STR", "DEX");
        (xphb.ChooseAmount, xphb.ChooseCount).Should().Be((1, 1));
    }

    [Fact]
    public void BoonOfTerrorFrhof_FixedWithMaxKeyIgnored()
    {
        var a = Read("""[{"cha": 1, "max": 30}]""")!.Single();
        a.Fixed.Should().BeEquivalentTo(new Dictionary<string, int> { ["CHA"] = 1 });
    }

    [Fact]
    public void ChooseAmountTwo_AndChooseCountTwo_AreRead()
    {
        // Shapes from tce.json (amount 2) and phb14.json (fixed + count 2); no feat has them in 5etools today.
        var two = Read("""[{"choose": {"from": ["str", "dex"], "count": 1, "amount": 2}}]""")!.Single();
        (two.ChooseAmount, two.ChooseCount).Should().Be((2, 1));
        var count = Read("""[{"cha": 2, "choose": {"from": ["str", "dex", "con", "int", "wis"], "count": 2}}]""")!.Single();
        (count.ChooseCount, count.Fixed["CHA"]).Should().Be((2, 2));
    }

    [Fact]
    public void SeveralVisibleEntries_AreAlternatives_AndHiddenOnesAreIgnored()
    {
        Read("""[{"str": 1}, {"choose": {"from": ["int", "wis"]}}]""")!.Should().HaveCount(2);
        // Ability Score Improvement (XPHB) is hidden entirely.
        Read("""[{"choose": {"from": ["str"], "amount": 2}, "hidden": true}, {"choose": {"from": ["str"], "count": 2}, "hidden": true}]""")
            .Should().BeNull();
    }
}
