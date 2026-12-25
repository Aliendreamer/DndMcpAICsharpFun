using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;

namespace DndMcpAICsharpFun.Tests.Equipment;

public sealed class EquipmentLineTests
{
    private static CharacterSheet Read(string equipment) =>
        JsonSerializer.Deserialize<CharacterSheet>($$"""{"Equipment":{{equipment}}}""")!;

    private static string Write(CharacterSheet sheet)
    {
        using var doc = JsonDocument.Parse(JsonSerializer.Serialize(sheet));
        return doc.RootElement.GetProperty("Equipment").GetRawText();
    }

    [Fact]
    public void Every_shape_a_saved_sheet_can_have_is_read_as_lines()
    {
        (string Row, string Json, EquipmentLine[] Expected)[] rows =
        [
            ("plain names", """["Dagger","Rope"]""", [new("Dagger"), new("Rope")]),
            ("equal names become one line", """["Dagger","Rope"," dagger "]""", [new("Dagger", 2), new("Rope")]),
            ("objects", """[{"Name":"Arrow","Quantity":20,"Carried":false,"Weight":0.05}]""", [new("Arrow", 20, false, 0.05m)]),
            ("mixed: an object stays its own line", """["Dagger",{"Name":"Dagger","Carried":false},"Dagger"]""",
                [new("Dagger", 2), new("Dagger", 1, false)]),
            ("other letter case in keys", """[{"name":"Rope","quantity":3}]""", [new("Rope", 3)]),
            ("quantity 0 and below", """[{"Name":"A","Quantity":0},{"Name":"B","Quantity":-5}]""", [new("A"), new("B")]),
            ("quantity too high", """[{"Name":"A","Quantity":10000},{"Name":"B","Quantity":1e40}]""",
                [new("A", EquipmentLine.MaxQuantity), new("B", EquipmentLine.MaxQuantity)]),
            ("quantity of a wrong type", """[{"Name":"A","Quantity":"two"},{"Name":"B","Quantity":null},{"Name":"C","Quantity":2.7}]""",
                [new("A"), new("B"), new("C", 2)]),
            ("weight out of range or of a wrong type",
                """[{"Name":"A","Weight":-1},{"Name":"B","Weight":1e40},{"Name":"C","Weight":"heavy"},{"Name":"D","Weight":200000}]""",
                [new("A"), new("B", Weight: EquipmentLine.MaxWeight), new("C"), new("D", Weight: EquipmentLine.MaxWeight)]),
            ("carried of a wrong type", """[{"Name":"A","Carried":"no"}]""", [new("A")]),
            ("lines without a name are dropped",
                """[null,"","  ",{"Name":null},{"Quantity":2},{"Name":7},12,true,["x"],{"Name":"Rope","Extra":{"a":[1]}}]""",
                [new("Rope")]),
            ("no list", "null", []),
        ];

        using var _ = new AssertionScope();
        foreach (var (row, json, expected) in rows)
        {
            var sheet = Read(json);
            sheet.Equipment.Should().Equal(expected, row);
            Read(Write(sheet)).Equipment.Should().Equal(expected, $"round trip of {row}");
        }
    }

    [Fact]
    public void A_plain_line_is_written_as_its_name_so_an_old_sheet_stays_as_it_was()
    {
        Write(Read("""["Dagger","Plate Armor +1"]""")).Should().Be(JsonSerializer.Serialize(new[] { "Dagger", "Plate Armor +1" }));
    }

    [Fact]
    public void Adding_raises_the_carried_line_without_an_own_weight_else_adds_one()
    {
        List<EquipmentLine> lines = [new("Dagger", 1, false), new("Dagger", Weight: 2m), new("Rope", EquipmentLine.MaxQuantity)];

        EquipmentLines.Add(lines, "Dagger");
        EquipmentLines.Add(lines, " dagger ", 2);
        EquipmentLines.Add(lines, "Rope");

        lines.Should().Equal(
            new EquipmentLine("Dagger", 1, false), new EquipmentLine("Dagger", Weight: 2m),
            new EquipmentLine("Rope", EquipmentLine.MaxQuantity), new EquipmentLine("Dagger", 3));
    }

    [Fact]
    public void The_names_are_trimmed_and_listed_once()
    {
        var sheet = new CharacterSheet { Equipment = [" Dagger ", new EquipmentLine("dagger", 2, false), "", "Rope"] };

        sheet.EquipmentNames.Should().Equal("Dagger", "Rope");
    }
}