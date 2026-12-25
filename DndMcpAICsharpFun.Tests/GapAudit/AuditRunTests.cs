using System.Text.Json;

using AwesomeAssertions;
using AwesomeAssertions.Execution;

using Xunit;

namespace DndMcpAICsharpFun.Tests.GapAudit;

public sealed class AuditRunTests
{
    private const string Ours =
        """
        {"id":"phb14.magicitem.test-wand","type":"MagicItem","name":"Test Wand","fields":{}},
        {"id":"phb14.monster.test-beast","type":"Monster","name":"Test Beast","fields":{}}
        """;

    [Fact]
    public async Task The_report_is_open_about_what_it_left_out_and_shows_only_short_facts()
    {
        using var canonical = new TempFolder();
        using var foundry = new TempFolder();
        using var output = new TempFolder();
        const string Long = "a text far too long to be a fact that may be shown in public";
        canonical.Write("phb14.json", GapData.Book(
            Ours + ","
            + """{"id":"phb14.magicitem.odd","type":"MagicItem","name":"Test Odd","fields":{"rarity":"LONG"} },""".Replace("LONG", Long)
            + """
            {"id":"phb14.monster.printed","type":"Monster","name":"Test Printed","canonicalText":"Hit Points 20 (3d8)","fields":{"hp":{"average":20}} },
            {"id":"phb14.spell.laugh","type":"Spell","name":"Tasha's Laughter","fields":{}}
            """));
        FoundryFixtures.Write(foundry);
        const string Source = "  source:\n    license: CC-BY-4.0\n    rules: '2014'\n";
        foundry.Write("items/odd.yml",
            "name: Test Odd\ntype: equipment\nsystem:\n" + Source + "  rarity: rare\n  price:\n    value: 5\n    denomination: gp\n");
        foundry.Write("tradegoods/odd-again.yml",
            "name: Test Odd\ntype: equipment\nsystem:\n" + Source + "  rarity: rare\n");
        foundry.Write("monsters/printed.yml",
            "name: Test Printed\ntype: npc\nsystem:\n" + Source + "  attributes:\n    hp:\n      max: 13\n      formula: 3d8\n");
        foundry.Write("spells/laughter.yml", "name: Laughter\ntype: spell\nsystem:\n" + Source + "  level: 1\n");
        foundry.Write("classfeatures/rage.yml", "name: Rage\ntype: feat\n");
        foundry.Write("items/broken.yml", "name: [unclosed\n");
        var report = Path.Combine(output.Path, "report.md");

        (await Run("--canonical", canonical.Path, "--foundry", foundry.Path, "--out", report)).Should().Be(0);

        var text = await File.ReadAllTextAsync(report, TestContext.Current.CancellationToken);
        using var scope = new AssertionScope();
        text.Should().NotContain(Long, "a sample is at most 40 characters");
        text.Should().Contain("| MagicItem | rarity | 0 | 1 | 1 |", "two entries of one thing are one row");
        text.Should().NotContain("| MagicItem | value |").And.Contain("value for 2 magic items", "the two entries of one item count once");
        text.Should().Contain("file that is not readable YAML: 1");
        text.Should().Contain("folder classfeatures: 1");
        text.Should().Contain("(our book prints it so)");
        text.Should().Contain("| Spell | 1 | we have the name with its maker's name in front |");
    }

    private static Task<int> Run(params string[] args) =>
        Tools.GapAudit.Program.RunAsync(args, TextWriter.Null, TestContext.Current.CancellationToken);
}

internal static class GapData
{
    public static string Book(string entities) =>
        $$"""
        {"schemaVersion":"2","book":{"sourceBook":"PHB","edition":"Edition2014","fileHash":"x","displayName":"Test"},
        "entities":[{{Entities(entities)}}]}
        """;

    // Fills in the members every entity must have, so a fixture shows only what its test is about.
    private static string Entities(string entities)
    {
        var rows = JsonSerializer.Deserialize<List<Dictionary<string, object>>>($"[{entities}]")!;
        foreach (var row in rows)
        {
            row.TryAdd("sourceBook", "PHB");
            row.TryAdd("edition", "Edition2014");
            row.TryAdd("firstAppearedIn", new { book = "PHB", edition = "Edition2014" });
            row.TryAdd("revisedIn", Array.Empty<string>());
            row.TryAdd("settingTags", Array.Empty<string>());
            row.TryAdd("canonicalText", "");
        }

        return string.Join(",", rows.Select(r => JsonSerializer.Serialize(r)));
    }
}

internal sealed class TempFolder : IDisposable
{
    public string Path { get; } = Directory.CreateTempSubdirectory("gap-").FullName;

    public string Write(string name, string content)
    {
        var path = System.IO.Path.Combine(Path, name);
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content);
        return path;
    }

    public void Dispose() => Directory.Delete(Path, recursive: true);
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
