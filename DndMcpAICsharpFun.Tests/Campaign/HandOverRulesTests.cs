using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns.Gifts;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>Which pieces a hero in armour, with a shield or attuned may hand on.</summary>
public sealed class HandOverRulesTests
{
    private static CharacterSheet Sheet(
        List<EquipmentLine> equipment, string armor = "", bool shield = false, params string[] attuned) => new()
        {
            Equipment = equipment,
            WornArmor = new WornArmor { ArmorName = armor, Shield = shield },
            AttunedItems = [.. attuned],
        };

    [Fact]
    public void The_last_piece_in_use_stays()
    {
        EquipmentLine mail = new("Chain Mail"), shield = new("Shield"), magic = new("Shield +1"), ring = new("Ring");
        EquipmentLine stowed = new("Chain Mail", Carried: false), heavy = new("Chain Mail", Weight: 50);
        EquipmentLine hidden = new("Chain Mail", Secret: true), charm = new("Ring", Secret: true);

        // The sheet keeps the armour catalog's name, the equipment the book's.
        EquipmentLine leather = new("Leather Armor"), plate = new("Plate Armor +2"), faces = new("Shield of Expression");

        (string Case, CharacterSheet Sheet, EquipmentLine Line, int Quantity, HandOverResult? Expected)[] rows =
        [
            ("worn under the catalog's name", Sheet([leather], "Leather"), leather, 1, HandOverResult.Worn),
            ("worn magic armour", Sheet([plate], "Plate +2"), plate, 1, HandOverResult.Worn),
            ("one of two under the catalog's name", Sheet([leather with { Quantity = 2 }], "Leather"), leather, 1, null),
            ("another shield by its name", Sheet([faces], shield: true), faces, 1, HandOverResult.Worn),
            ("a shield written with a comma", Sheet([new("Shield, Wooden")], shield: true), new("Shield, Wooden"), 1,
                HandOverResult.Worn),
            ("the only worn armour", Sheet([mail], "Chain Mail"), mail, 1, HandOverResult.Worn),
            ("one of two", Sheet([mail with { Quantity = 2 }], "Chain Mail"), mail, 1, null),
            ("both of two", Sheet([mail with { Quantity = 2 }], "Chain Mail"), mail, 2, HandOverResult.Worn),
            ("the other line stays", Sheet([mail, stowed], "Chain Mail"), stowed, 1, null),
            ("a second line that goes along", Sheet([mail, mail], "Chain Mail"), mail, 2, HandOverResult.Worn),
            ("a line of another weight stays", Sheet([mail, heavy], "Chain Mail"), mail, 1, null),
            ("the plain one beside the worn +1", Sheet([mail, new("Chain Mail +1")], "Chain Mail +1"), mail, 1, null),
            ("armour not worn", Sheet([mail]), mail, 1, null),
            ("names in another case", Sheet([new("chain mail ")], "CHAIN MAIL"), new("Chain mail"), 1,
                HandOverResult.Worn),
            ("secret worn armour", Sheet([hidden], "Chain Mail"), hidden, 1, HandOverResult.Worn),
            ("the only shield in use", Sheet([shield], shield: true), shield, 1, HandOverResult.Worn),
            ("both of two shields", Sheet([shield with { Quantity = 2 }], shield: true), shield, 2, HandOverResult.Worn),
            ("the plain shield beside a +1", Sheet([shield, magic], shield: true), shield, 1, null),
            ("the shield that counts", Sheet([shield, magic], shield: true), magic, 1, HandOverResult.Worn),
            ("one of two +1 shields", Sheet([magic with { Quantity = 2 }], shield: true), magic, 1, null),
            ("a shield not in use", Sheet([magic]), magic, 1, null),
            ("attuned, the only one", Sheet([ring], attuned: "ring"), ring, 1, HandOverResult.Attuned),
            ("attuned, one of two", Sheet([ring with { Quantity = 2 }], attuned: "Ring"), ring, 1, null),
            ("secret and attuned", Sheet([charm], attuned: "Ring"), charm, 1, HandOverResult.Attuned),
        ];

        using var _ = new AssertionScope();
        foreach (var row in rows)
            HandOverRules.Refusal(row.Sheet, row.Line, row.Quantity).Should().Be(row.Expected, row.Case);
    }
}