using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Features.Equipment;
using DndMcpAICsharpFun.Features.LevelUp;

using Xunit;

namespace DndMcpAICsharpFun.Tests.LevelUp;

public sealed class WeaponMasteryOptionsTests
{
    private static readonly CatalogItem[] Items =
    [
        new("Club", "Melee Weapon", "Mundane", "XPHB", "simple", HasMastery: true),
        new("Longsword", "Melee Weapon", "Mundane", "XPHB", "martial", HasMastery: true),
        new("Longbow", "Ranged Weapon", "Mundane", "XPHB", "martial", HasMastery: true),
        new("Net", "Ranged Weapon", "Mundane", "XPHB", "martial"),
        new("Longsword +1", "Melee Weapon", "Uncommon", "XDMG", "martial", Magic: true, HasMastery: true),
    ];

    private static JsonElement Starting(string weaponsJson) =>
        JsonDocument.Parse($$"""{"weapons":{{weaponsJson}}}""").RootElement.Clone();

    [Fact]
    public void SimpleAndMartial_TakeEveryMasteryWeaponOfThoseCategories() =>
        WeaponMasteryOptions.For(Items, Starting("""["simple","martial"]"""), []).Should().Equal("Club", "Longbow", "Longsword");

    [Fact]
    public void ProseEntry_CountsByItsLeadingCategory() =>
        WeaponMasteryOptions.For(Items, Starting("""["simple","martial weapons that have the finesse or light property"]"""), [])
            .Should().Equal("Club", "Longbow", "Longsword");

    [Fact]
    public void SimpleOnly_LeavesMartialOut() =>
        WeaponMasteryOptions.For(Items, Starting("""["simple"]"""), []).Should().Equal("Club");

    [Fact]
    public void KnownMasteries_AreLeftOut() =>
        WeaponMasteryOptions.For(Items, Starting("""["simple","martial"]"""), ["longsword"]).Should().Equal("Club", "Longbow");

    [Fact]
    public void NoProficiencyData_GivesNothing() =>
        WeaponMasteryOptions.For(Items, null, []).Should().BeEmpty();
}
