using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Tools.GapAudit;
using DndMcpAICsharpFun.Tools.GapAudit.Sources;

using Xunit;

namespace DndMcpAICsharpFun.Tests.GapAudit;

public sealed class MpmbSourceTests
{
    [Fact]
    public void Literal_values_are_read_and_code_is_counted_without_running()
    {
        using var folder = new TempFolder();
        folder.Write("WotC 5e/pub_20140819_PHB.js",
            """
            SpellsList["test bolt"] = { name: "Test Bolt", source: [["SRD", 1], ["P", 2]], level: 3, school: "Conj" };
            GearList["test lamp"] = {
                name: "Test Lamp",
                regExpSearch: /lamp/i,
                weight: 1.5,
                description: "Never " + "shown",
                eval: function () { throw new Error("run"); },
            };
            MagicItemsList["test hammer"] = function () { return {}; };
            FeatsList["test feat"] = { name: "Test Feat" };
            """);
        folder.Write("WotC 5e/pub_20171121_XGtE.js",
            """SourceList["P"] = { name: "Player's Handbook", url: "x" + "y" };""");
        folder.Write("WotC 2024/pub_20250218_MM.js",
            """
            CreatureList["test beast"] = {
                name: "Test Beast", source: [["MM24", 3]], ac: 13, hp: 11, challengeRating: "1/4", scores: [12, 15, 12, 3, 12, 6],
            };
            MagicItemsList["test ring"] = { name: "Test Ring", source: ["EFA", 4], rarity: "Very Rare", weight: -1 };
            """);
        folder.Write("WotC 5e/all_WotC_5e_published.js", """SpellsList["x"] = { name: "Combined", level: 1 };""");

        var read = MpmbSource.ReadImports(folder.Path);
        var entries = read.Entries.ToDictionary(e => e.Name);

        using var scope = new AssertionScope();
        entries.Keys.Should().BeEquivalentTo(["Test Bolt", "Test Lamp", "Test Beast", "Test Ring"]);
        entries["Test Bolt"].Edition.Should().Be(DndVersion.Edition2014);
        entries["Test Bolt"].Books.Should().Equal("SRD", "P");
        read.BookTitles["P"].Should().Be("Player's Handbook");
        read.NotRead.Should().Contain("entries of FeatsList", 1);
        Text(entries["Test Bolt"]).Should().BeEquivalentTo("level=3", "school=\"C\"");
        entries["Test Lamp"].Type.Should().Be(EntityType.Item);
        Text(entries["Test Lamp"]).Should().BeEquivalentTo("weight=1.5");
        entries["Test Beast"].Edition.Should().Be(DndVersion.Edition2024);
        Text(entries["Test Beast"]).Should().BeEquivalentTo(
            "hp={\"average\":11}", "ac=[13]", "cr=\"1/4\"", "str=12", "dex=15", "con=12", "int=3", "wis=12", "cha=6");
        entries["Test Ring"].Edition.Should().Be(DndVersion.Edition2024);
        Text(entries["Test Ring"]).Should().BeEquivalentTo("rarity=\"very rare\"");
        read.Skipped["value that is code, a pattern or worked out"].Should().Be(3);
        read.Skipped["entry that is not an object of values"].Should().Be(1);
    }

    [Fact]
    public void The_record_sheets_lists_are_read()
    {
        using var folder = new TempFolder();
        folder.Write("_variables/ListsClasses.js",
            """var Base_ClassList = { "test": { name: "Test Class", source: [["P", 1]], die: 12 } };""");
        folder.Write("_variables/ListsGear.js",
            """
            var Base_ArmourList = { "a": { name: "Test Armour", weight: 8 } };
            var Base_ToolsList = { "t": { name: "Test Tool", weight: 1 } };
            """);

        var entries = MpmbSource.ReadSheet(folder.Path).Entries.ToDictionary(e => e.Name);

        using var scope = new AssertionScope();
        entries.Keys.Should().BeEquivalentTo(["Test Class", "Test Armour"]);
        entries["Test Armour"].Type.Should().Be(EntityType.Armor);
        Text(entries["Test Class"]).Should().BeEquivalentTo("hd={\"number\":1,\"faces\":12}");
    }

    private static IEnumerable<string> Text(SourceEntry entry) => entry.Fields.Select(f => $"{f.Key}={f.Value.GetRawText()}");
}