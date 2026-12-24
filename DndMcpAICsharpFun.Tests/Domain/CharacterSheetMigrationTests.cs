using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Tests.Domain;

public sealed class CharacterSheetMigrationTests
{
    [Fact]
    public void Legacy_flat_snapshot_loads_as_one_class_character()
    {
        // A pre-multiclass row: flat Class/Level, no "Classes" array.
        const string legacy = """
        { "Race": "Human", "Class": "Wizard", "Subclass": "Evocation", "Level": 5,
          "Constitution": 14 }
        """;

        var sheet = JsonSerializer.Deserialize<CharacterSheet>(legacy)!;

        sheet.Classes.Should().ContainSingle();
        sheet.Class.Should().Be("Wizard");
        sheet.Subclass.Should().Be("Evocation");
        sheet.Level.Should().Be(5);
    }

    [Fact]
    public void Legacy_sheet_without_worn_armor_deserializes_to_unarmored_default()
    {
        const string json = """{ "Race": "Elf", "Strength": 10, "Dexterity": 14 }""";
        var sheet = JsonSerializer.Deserialize<CharacterSheet>(json)!;
        sheet.WornArmor.Should().NotBeNull();
        sheet.WornArmor.ArmorName.Should().BeEmpty();
        sheet.WornArmor.Shield.Should().BeFalse();
    }
}