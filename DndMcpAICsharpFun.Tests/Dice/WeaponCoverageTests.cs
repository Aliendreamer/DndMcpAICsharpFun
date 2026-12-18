using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Dice;

using Xunit;

namespace DndMcpAICsharpFun.Tests.Dice;

public sealed class WeaponCoverageTests
{
    // A Net deals no damage, so it has no WeaponInfo.
    private static readonly string[] NoDamage = ["Net"];

    public static TheoryData<string> Books => ["phb14", "phb24"];

    private static List<EntityEnvelope> Weapons(string book)
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(TestPaths.RepoFile($"books/canonical/{book}.json")));
        return [.. doc.RootElement.GetProperty("entities").EnumerateArray()
            .Where(e => e.GetProperty("type").GetString() == "Weapon")
            .Select(e => new EntityEnvelope(
                e.GetProperty("id").GetString()!, EntityType.Weapon, e.GetProperty("name").GetString()!, "PHB", "",
                null, new FirstAppearance("PHB", "", 0), [], [], "", e.GetProperty("fields").Clone()))];
    }

    [Theory]
    [MemberData(nameof(Books))]
    public void Every_phb_weapon_parses_with_a_damage_die(string book)
    {
        var weapons = Weapons(book);
        weapons.Should().NotBeEmpty();
        foreach (var w in weapons.Where(w => !NoDamage.Contains(w.Name)))
        {
            var info = WeaponLookup.Parse(w);
            info.Should().NotBeNull(w.Name);
            info!.DamageDice.Should().NotBeNullOrWhiteSpace(w.Name);
            info.Category.Should().BeOneOf("Simple", "Martial");
        }
    }

    [Theory]
    [MemberData(nameof(Books))]
    public void Known_weapons_read_right(string book)
    {
        var byName = Weapons(book).Select(WeaponLookup.Parse).OfType<WeaponInfo>().ToDictionary(w => w.Name);
        byName["Dart"].Finesse.Should().BeTrue();
        byName["Dart"].Ranged.Should().BeTrue();
        byName["Dagger"].Ranged.Should().BeFalse();
        byName["Blowgun"].DamageDice.Should().Be("1");
        byName["Rapier"].Finesse.Should().BeTrue();
        byName["Longsword"].Ranged.Should().BeFalse();
        byName["Handaxe"].Ranged.Should().BeFalse();
        byName["Shortbow"].Ranged.Should().BeTrue();
        byName["Light Crossbow"].Ranged.Should().BeTrue();
        byName["Hand Crossbow"].Ranged.Should().BeTrue();
        byName["Heavy Crossbow"].Ranged.Should().BeTrue();
    }
}