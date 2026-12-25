using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Domain.Entities;
using DndMcpAICsharpFun.Tools.GapAudit;
using DndMcpAICsharpFun.Tools.GapAudit.Sources;

using Xunit;

namespace DndMcpAICsharpFun.Tests.GapAudit;

public sealed class FoundrySourceTests
{
    [Fact]
    public void Items_spells_monsters_and_classes_are_read_in_our_shape()
    {
        using var folder = new TempFolder();
        FoundryFixtures.Write(folder);

        var entries = FoundrySource.Read(folder.Path).Entries.ToDictionary(e => e.Name);

        using var scope = new AssertionScope();
        entries.Keys.Should().BeEquivalentTo(["Test Wand", "Test Bolt", "Test Beast", "Test Class"], "only CC-BY-4.0 content is read");

        var wand = entries["Test Wand"];
        wand.Type.Should().Be(EntityType.MagicItem);
        wand.Edition.Should().Be(DndVersion.Edition2014);
        Text(wand).Should().BeEquivalentTo(
            "weight=1", "value=400000", "rarity=\"very rare\"", "reqAttune=true", "charges=7", "recharge=\"dawn\"");

        entries["Test Bolt"].Edition.Should().Be(DndVersion.Edition2024);
        Text(entries["Test Bolt"]).Should().BeEquivalentTo("level=3", "school=\"V\"");
        entries["Test Bolt"].NotCompared.Should().Contain("range");

        Text(entries["Test Beast"]).Should().BeEquivalentTo(
            "hp={\"average\":13,\"formula\":\"3d8\"}", "ac=[12]", "cr=\"1/4\"", "str=10", "dex=14");
        Text(entries["Test Class"]).Should().BeEquivalentTo("hd={\"number\":1,\"faces\":12}");
    }

    [Fact]
    public void An_empty_packs_weight_a_copy_inside_it_and_a_mundane_use_are_no_values()
    {
        using var folder = new TempFolder();
        const string Source = "  source:\n    license: CC-BY-4.0\n    rules: '2014'\n";
        const string Lamp = "name: Lamp\ntype: equipment\nsystem:\n" + Source + "  uses:\n    max: '1'\n";
        folder.Write("items/packs/test-pack/_container.yml",
            "name: Test Pack\ntype: container\nsystem:\n" + Source + "  weight:\n    value: 5\n    units: lb\n");
        folder.Write("items/packs/test-pack/lamp.yml", Lamp);
        folder.Write("items/trinket/lamp.yml", Lamp);

        var entries = FoundrySource.Read(folder.Path).Entries;

        entries.Select(e => e.Name).Should().BeEquivalentTo(["Test Pack", "Lamp"]);
        entries.SelectMany(Text).Should().BeEmpty();
    }

    [Fact]
    public void Uses_without_charges_filler_and_what_leaves_out_a_shield_or_a_summoner_are_not_read_as_facts()
    {
        using var folder = new TempFolder();
        const string Source = "  source:\n    license: CC-BY-4.0\n    rules: '2014'\n";
        folder.Write("items/wondrous/boots.yml",
            "name: Test Boots\ntype: equipment\nsystem:\n" + Source
            + "  description:\n    value: <p>Once per dawn you may recharge your step.</p>\n  rarity: rare\n"
            + "  weight:\n    value: 0.1\n    units: lb\n  uses:\n    max: '1'\n    recovery:\n      - period: dawn\n");
        folder.Write("monsters/guard.yml",
            "name: Test Guard\ntype: npc\nsystem:\n" + Source
            + "  attributes:\n    ac:\n      flat: 15\n      calc: natural\n    hp:\n      max: 5\n      formula: 0d10 + 5\n"
            + "items:\n  - name: Shield\n    type: equipment\n    system:\n      type:\n        value: shield\n");

        var entries = FoundrySource.Read(folder.Path).Entries.ToDictionary(e => e.Name);

        using var scope = new AssertionScope();
        Text(entries["Test Boots"]).Should().BeEquivalentTo("rarity=\"rare\"", "uses=\"1 per dawn\"");
        Text(entries["Test Guard"]).Should().BeEmpty();
    }

    private static IEnumerable<string> Text(SourceEntry entry) => entry.Fields.Select(f => $"{f.Key}={f.Value.GetRawText()}");
}

internal static class FoundryFixtures
{
    public static void Write(TempFolder folder)
    {
        folder.Write("items/wand/test-wand.yml",
            """
            name: Test Wand
            type: equipment
            system:
              source:
                license: CC-BY-4.0
                rules: '2014'
              weight:
                value: 1
                units: lb
              price:
                value: 4000
                denomination: gp
              description:
                value: <p>This wand has 7 charges.</p>
              attunement: required
              rarity: veryRare
              uses:
                max: '7'
                recovery:
                  - period: dawn
              type:
                value: wand
            """);
        folder.Write("spells24/test-bolt.yml",
            """
            name: Test Bolt
            type: spell
            system:
              source:
                license: CC-BY-4.0
                rules: '2024'
              level: 3
              school: evo
              range:
                value: '150'
            """);
        folder.Write("monsters/test-beast.yml",
            """
            name: Test Beast
            type: npc
            system:
              source:
                license: CC-BY-4.0
                rules: '2014'
              abilities:
                str:
                  value: 10
                dex:
                  value: 14
              attributes:
                ac:
                  flat: 12
                  calc: natural
                hp:
                  value: 13
                  max: 13
                  formula: 3d8
              details:
                cr: 0.25
            """);
        folder.Write("classes/test-class.yml",
            """
            name: Test Class
            type: class
            system:
              source:
                license: CC-BY-4.0
                rules: '2014'
              hitDice: d12
            """);
        folder.Write("monsters/closed.yml",
            """
            name: Closed Beast
            type: npc
            system:
              source:
                license: ''
                rules: '2014'
              details:
                cr: 1
            """);
    }
}