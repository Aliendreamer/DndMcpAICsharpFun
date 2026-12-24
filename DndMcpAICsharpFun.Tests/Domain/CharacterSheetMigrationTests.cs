using System.Text.Json;

using AwesomeAssertions;

using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Tests.Domain;

public sealed class CharacterSheetMigrationTests
{
    [Fact]
    public void Legacy_snapshots_still_load()
    {
        // Legacy flat snapshot loads as one class character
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

        // Legacy sheet without worn armor deserializes to unarmored default
        {
            const string json = """{ "Race": "Elf", "Strength": 10, "Dexterity": 14 }""";
            var sheet = JsonSerializer.Deserialize<CharacterSheet>(json)!;
            sheet.WornArmor.Should().NotBeNull();
            sheet.WornArmor.ArmorName.Should().BeEmpty();
            sheet.WornArmor.Shield.Should().BeFalse();
        }
    }
}