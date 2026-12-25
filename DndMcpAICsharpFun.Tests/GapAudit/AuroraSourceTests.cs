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
                <description><p>Prose that is never read.</p></description>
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
        (entries["Test Cloak"].Edition, entries["Test Cloak"].BookSlug).Should().Be((DndVersion.Edition2014, "phb14"));
        Text(entries["Test Spell"]).Should().BeEquivalentTo("level=2", "school=\"V\"", "ritual=false", "concentration=true");
        (entries["Test Spell"].Edition, entries["Test Spell"].BookSlug).Should().Be((DndVersion.Edition2024, "phb24"));
        entries["Test Beast"].Type.Should().Be(EntityType.Monster);
        entries["Test Beast"].BookSlug.Should().Be("mm24");
        Text(entries["Test Beast"]).Should().BeEquivalentTo(
            "hp={\"average\":19,\"formula\":\"3d8\\u002B6\"}", "ac=[12]", "cr=\"1/2\"", "str=16");
        Text(entries["Test Drake"]).Should().BeEmpty();
    }

    private static IEnumerable<string> Text(SourceEntry entry) => entry.Fields.Select(f => $"{f.Key}={f.Value.GetRawText()}");
}