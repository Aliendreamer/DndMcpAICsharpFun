using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>What a secret item is on a sheet, and what someone who may not see it gets.</summary>
public sealed class SecretGiftRulesTests
{
    private const string Ring = "Ring of Mind Shielding";

    private static CharacterSheet Sheet()
    {
        var sheet = new CharacterSheet
        {
            MaxHitPoints = 20,
            Strength = 10,
            Dexterity = 10,
            Constitution = 10,
            Intelligence = 10,
            Wisdom = 10,
            Charisma = 10,
            ArmorClass = 14,
            Equipment =
            [
                new EquipmentLine("Rope"), new EquipmentLine(Ring, Secret: true), new EquipmentLine("Leather +1", Secret: true),
                new EquipmentLine("Cloak of Protection", Secret: true), new EquipmentLine("cloak of protection"),
            ],
            AttunedItems = [Ring, "Cloak of Protection"],
            WornArmor = new WornArmor { ArmorName = "Leather +1" },
            Derived = new DerivedValues
            {
                Breakdowns = new() { ["ac"] = "AC 14 = Leather +1 13 + 1", ["maxHp"] = "Max HP 20 = 20" },
            },
        };
        sheet.SetSingleClass("Rogue", "", 3);
        return sheet;
    }

    [Fact]
    public void The_mark_survives_the_sheet_the_file_and_a_copy()
    {
        var sheet = Sheet();

        var stored = JsonSerializer.Deserialize<CharacterSheet>(JsonSerializer.Serialize(sheet))!;
        var file = HeroJson.Read(HeroJson.Write("Aria", DndVersion.Edition2014, sheet));

        using var _ = new AssertionScope();
        stored.Equipment.Should().Equal(sheet.Equipment);
        file.Error.Should().BeNull();
        file.Sheet!.Equipment.Should().Equal(sheet.Equipment);
        HeroJson.Read(HeroJson.Write("Aria", DndVersion.Edition2014, sheet).Replace("\"Secret\": true", "\"Secret\": 7"))
            .Error.Should().NotBeNull("a file's mark is a yes or a no");
    }

    [Fact]
    public void A_secret_item_never_joins_an_open_line_nor_an_open_one_a_secret_line()
    {
        List<EquipmentLine> lines = [new("Torch"), new("Dagger", Secret: true)];

        EquipmentLines.Add(lines, "Torch", secret: true);
        EquipmentLines.Add(lines, "Dagger");
        EquipmentLines.Add(lines, "Dagger", secret: true);

        lines.Should().Equal(
            new EquipmentLine("Torch"), new EquipmentLine("Dagger", 2, Secret: true),
            new EquipmentLine("Torch", Secret: true), new EquipmentLine("Dagger"));
    }

    [Fact]
    public void Without_the_right_to_see_it_a_secret_line_and_what_names_it_are_gone_and_open_lines_stay()
    {
        var sheet = Sheet();
        sheet.Baseline = Sheet();

        var seen = SecretItems.For(sheet, seesSecrets: false);

        using var _ = new AssertionScope();
        seen.Equipment.Select(l => l.Name).Should().Equal("Rope", "cloak of protection");
        seen.AttunedItems.Should().Equal(["Cloak of Protection"], "the open cloak is attuned as far as anyone can tell");
        seen.WornArmor.ArmorName.Should().BeEmpty();
        seen.ArmorClass.Should().Be(14, "the numbers stay");
        seen.Derived!.Breakdowns.Keys.Should().Equal("maxHp");
        seen.Baseline!.Equipment.Select(l => l.Name).Should().Equal("Rope", "cloak of protection");
        seen.Filtered.Should().BeTrue();
        sheet.Equipment.Should().HaveCount(5, "the sheet itself is left alone");
        SecretItems.For(sheet, seesSecrets: true).Should().BeSameAs(sheet);
        SecretItems.For(new CharacterSheet { Equipment = ["Rope"] }, seesSecrets: false).Filtered.Should().BeFalse();
    }
}