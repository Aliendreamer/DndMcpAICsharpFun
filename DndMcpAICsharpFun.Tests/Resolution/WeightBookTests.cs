using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Features.Resolution;

namespace DndMcpAICsharpFun.Tests.Resolution;

public sealed class WeightBookTests
{
    private const string E14 = nameof(DndVersion.Edition2014);
    private const string E24 = nameof(DndVersion.Edition2024);

    private static ItemWeightRow Row(string edition, string book, string name, int? pounds, ItemWeightOrigin? origin = ItemWeightOrigin.Entry) =>
        new() { Edition = edition, SourceBook = book, Name = name, Pounds = pounds, Origin = pounds is null ? null : origin };

    [Fact]
    public void A_weight_comes_from_the_edition_then_the_other_then_the_plain_item()
    {
        var book = new WeightBook(
        [
            Row(E14, "PHB", "Rope", 10), Row(E24, "XPHB", "Rope", 5),
            Row(E14, "PHB", "Old Lantern", 2),
            Row(E14, "DMG", "Demon Armor", 65), Row(E24, "XDMG", "Demon Armor", null),
            Row(E14, "DMG", "Cloak", null), Row(E14, "TCE", "Cloak", 3, ItemWeightOrigin.Foundry),
            Row(E14, "DMG", "Belt", 9, ItemWeightOrigin.Foundry), Row(E14, "TCE", "Belt", 1, ItemWeightOrigin.BookText),
            Row(E14, "PHB", "Plate Armor", 65), Row(E14, "DMG", "Feather", 0),
            Row(E14, "DMG", "Plate Armor +3", null),
            Row(E24, "XPHB", "Shield", 6),
            Row(E14, "GGR", "Spyglass", 2), Row(E14, "PHB", "Spyglass", 1),
        ]);

        using var _ = new AssertionScope();
        foreach (var (name, edition, pounds) in new (string, DndVersion, int?)[]
        {
            ("Rope", DndVersion.Edition2014, 10),
            ("  rOPE ", DndVersion.Edition2024, 5),
            ("Old Lantern", DndVersion.Edition2024, 2),
            // The edition has the item without a weight: the other edition's doesn't stand in.
            ("Demon Armor", DndVersion.Edition2024, null),
            ("Demon Armor", DndVersion.Edition2014, 65),
            ("Cloak", DndVersion.Edition2014, 3),
            ("Belt", DndVersion.Edition2014, 1),
            // Two books that disagree: the core book, whatever order the rows come in.
            ("Spyglass", DndVersion.Edition2014, 1),
            ("Feather", DndVersion.Edition2014, 0),
            ("Plate Armor +1", DndVersion.Edition2014, 65),
            ("plate armor +2", DndVersion.Edition2024, 65),
            ("Plate Armor +3", DndVersion.Edition2014, null),
            ("Shield +1", DndVersion.Edition2014, 6),
            ("Nothing", DndVersion.Edition2014, null),
            ("Nothing +1", DndVersion.Edition2014, null),
            ("", DndVersion.Edition2014, null),
        })
            book.Of(name, edition).Should().Be(pounds, $"{name} in {edition}");
    }
}