using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Tools.GapAudit;
using DndMcpAICsharpFun.Tools.GapAudit.Sources;

using Xunit;

namespace DndMcpAICsharpFun.Tests.GapAudit;

public sealed class AuroraSourceTests
{
    [Fact]
    public void Setters_are_read_in_our_shape_with_their_edition_and_book()
    {
        using var folder = new TempFolder();
        folder.Write("core/players-handbook/items.xml",
            """
            <?xml version="1.0" encoding="utf-8"?>
            <elements>
              <element name="Test Cloak" type="Magic Item" source="Player’s Handbook" id="1">
                <description><p>This cloak has 3 charges.</p></description>
                <setters>
                  <set name="weight" lb="0.5">½ lb.</set>
                  <set name="cost" currency="sp">5</set>
                  <set name="rarity">Very Rare</set>
                  <set name="attunement" addition="by a wizard">true</set>
                  <set name="charges">3</set>
                  <set name="slot">misc</set>
                </setters>
              </element>
              <element name="Test Spell" type="Spell" source="Player’s Handbook (2024)" id="2">
                <setters>
                  <set name="level">2</set>
                  <set name="school">Evocation</set>
                  <set name="isRitual">false</set>
                  <set name="isConcentration">true</set>
                </setters>
              </element>
              <element name="Test Beast" type="Companion" source="Monster Manual (2025)" id="3">
                <setters>
                  <set name="hp">19 (3d8+6)</set>
                  <set name="ac">12 (natural armor)</set>
                  <set name="challenge">1/2</set>
                  <set name="strength">16</set>
                </setters>
              </element>
              <element name="Test Drake" type="Companion" source="Some Other Book" id="4">
                <setters><set name="hp">5 + five times your level</set><set name="challenge">—</set></setters>
              </element>
            </elements>
            """);
        folder.Write("unearthed-arcana/ua.xml",
            """<elements><element name="Playtest" type="Spell" source="Unearthed Arcana" id="5" /></elements>""");

        var entries = AuroraSource.Read(folder.Path).Entries.ToDictionary(e => e.Name);

        using var scope = new AssertionScope();
        entries.Keys.Should().BeEquivalentTo(["Test Cloak", "Test Spell", "Test Beast", "Test Drake"]);
        Text(entries["Test Cloak"]).Should().BeEquivalentTo(
            "weight=0.5", "value=50", "rarity=\"very rare\"", "reqAttune=true", "charges=3");
        entries["Test Cloak"].NotCompared.Should().Equal("slot");
        entries["Test Cloak"].Edition.Should().Be(DndVersion.Edition2014);
        entries["Test Cloak"].Books.Should().Equal("Player's Handbook");
        Text(entries["Test Spell"]).Should().BeEquivalentTo("level=2", "school=\"V\"", "ritual=false", "concentration=true");
        entries["Test Spell"].Edition.Should().Be(DndVersion.Edition2024);
        entries["Test Beast"].Type.Should().Be(EntityType.Monster);
        Text(entries["Test Beast"]).Should().BeEquivalentTo(
            "hp={\"average\":19,\"formula\":\"3d8\\u002B6\"}", "ac=[12]", "cr=\"1/2\"", "str=16");
        Text(entries["Test Drake"]).Should().BeEmpty();
    }

    [Fact]
    public void A_use_without_charges_and_one_weight_for_every_pack_are_not_read_as_facts_and_a_dtd_is_refused()
    {
        using var folder = new TempFolder();
        static string Pack(string name, string book, string pounds) =>
            $"""<element name="{name}" type="Item" source="{book}" id="{name}"><setters><set name="category">Equipment Packs</set><set name="weight" lb="{pounds}">x</set></setters></element>""";
        folder.Write("core/packs.xml",
            "<elements>"
            + Pack("Filler A", "Old Book", "10") + Pack("Filler B", "Old Book", "10") + Pack("Filler C", "Old Book", "10")
            + Pack("Real A", "New Book", "42") + Pack("Real B", "New Book", "39") + Pack("Real C", "New Book", "55")
            + """<element name="Test Boots" type="Magic Item" source="Old Book" id="b"><description>Once a day.</description><setters><set name="charges">1</set></setters></element>"""
            + "</elements>");
        folder.Write("core/dtd.xml",
            """<?xml version="1.0"?><!DOCTYPE elements [<!ENTITY x SYSTEM "file:///etc/hostname">]><elements><element name="&x;" type="Item" source="Old Book" id="z" /></elements>""");

        var read = AuroraSource.Read(folder.Path);
        var entries = read.Entries.ToDictionary(e => e.Name);

        using var scope = new AssertionScope();
        entries.Should().HaveCount(7, "the file with a DTD is not read");
        read.Skipped["file that is not readable XML, or has a DTD"].Should().Be(1);
        Text(entries["Filler A"]).Should().BeEmpty();
        Text(entries["Real A"]).Should().BeEquivalentTo("weight=42");
        Text(entries["Test Boots"]).Should().BeEquivalentTo("uses=\"1\"");
    }

    private static IEnumerable<string> Text(SourceEntry entry) => entry.Fields.Select(f => $"{f.Key}={f.Value.GetRawText()}");
}