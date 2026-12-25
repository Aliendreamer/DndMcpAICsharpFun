using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Features.Campaigns;

namespace DndMcpAICsharpFun.Tests.Campaign;

/// <summary>What becomes of the equipment when a sheet is saved over a version the editor did not start from.</summary>
public sealed class EquipmentEditTests
{
    private static CharacterSheet Sheet(params EquipmentLine[] equipment) => new() { Equipment = [.. equipment] };

    [Fact]
    public void Only_an_edit_that_left_the_equipment_alone_takes_what_was_saved_meanwhile()
    {
        EquipmentLine rope = new("Rope"), torch = new("Torch"), bow = new("Bow");
        EquipmentLine two = rope with { Quantity = 2 };

        (string Case, EquipmentLine[] Base, EquipmentLine[] Edited, EquipmentLine[] Newest, EquipmentLine[]? Saved)[] rows =
        [
            ("nothing happened meanwhile", [rope], [torch], [rope], [torch]),
            ("given away meanwhile", [rope, torch], [rope, torch], [rope], [rope]),
            ("given meanwhile", [rope], [rope], [rope, bow], [rope, bow]),
            ("the same lines written another way", [rope, rope], [two], [bow], [bow]),
            ("both changed", [rope], [rope, torch], [rope, bow], null),
            ("a number was typed over one given", [two], [rope with { Quantity = 3 }], [rope], null),
            ("stowed while one was given", [rope, torch], [rope with { Carried = false }, torch], [rope], null),
        ];

        using var _ = new AssertionScope();
        foreach (var row in rows)
        {
            var saved = EquipmentEdit.Over(Sheet(row.Base), Sheet(row.Edited), Sheet(row.Newest));
            if (row.Saved is null) saved.Should().BeNull(row.Case);
            else (saved?.Equipment).Should().Equal(row.Saved, row.Case);
        }
    }

    [Fact]
    public void An_edit_that_wears_what_was_given_away_meanwhile_is_not_saved()
    {
        (string Case, string Item, WornArmor Worn, bool Saved)[] rows =
        [
            ("the armour is gone", "Leather Armor", new() { ArmorName = "Leather" }, false),
            ("the shield is gone", "Shield", new() { ArmorName = "None", Shield = true }, false),
            ("nothing of it is worn", "Leather Armor", new() { ArmorName = "None" }, true),
        ];

        using var _ = new AssertionScope();
        foreach (var row in rows)
        {
            var basis = Sheet(new(row.Item, Secret: true), new("Rope"));
            var edited = Sheet(new(row.Item, Secret: true), new("Rope"));
            edited.WornArmor = row.Worn;
            (EquipmentEdit.Over(basis, edited, Sheet(new EquipmentLine("Rope"))) is not null).Should().Be(row.Saved, row.Case);
        }
    }

    [Fact]
    public void A_secret_item_given_meanwhile_is_not_named_again_by_the_older_edit()
    {
        var basis = Sheet(new("Tome of Thought", Secret: true), new("Rope"));
        basis.AttunedItems = ["Tome of Thought"];
        basis.Derived = new() { Breakdowns = new() { ["INT"] = "10 + 2 Tome of Thought", ["STR"] = "10 base" } };

        var saved = EquipmentEdit.Over(basis, basis, Sheet(new EquipmentLine("Rope")))!;

        using var _ = new AssertionScope();
        saved.Derived!.Breakdowns.Keys.Should().Equal("STR");
        saved.AttunedItems.Should().BeEmpty();
        basis.Derived!.Breakdowns.Should().HaveCount(2, "the edit itself is left as it was");
    }
}