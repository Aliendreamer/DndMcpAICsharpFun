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
    public async Task The_report_says_what_we_lack_and_under_which_licence_and_changes_no_input()
    {
        using var canonical = new TempFolder();
        using var foundry = new TempFolder();
        using var output = new TempFolder();
        canonical.Write("phb14.json", GapData.Book(Ours));
        FoundryFixtures.Write(foundry);
        var inputs = Snapshot(canonical.Path, foundry.Path);
        var report = Path.Combine(output.Path, "report.md");

        var exit = await Run("--canonical", canonical.Path, "--foundry", foundry.Path, "--out", report);

        exit.Should().Be(0);
        var text = await File.ReadAllTextAsync(report, TestContext.Current.CancellationToken);
        text.Should().Contain("CC-BY-4.0").And.Contain("| MagicItem | charges | 0 | 1 |").And.Contain("| Monster | cr | 0 | 1 |")
            .And.Contain("Test Bolt", "an entry we have no entity for is listed");
        text.Should().NotContain(canonical.Path).And.NotContain(foundry.Path);
        Snapshot(canonical.Path, foundry.Path).Should().Equal(inputs);
    }

    [Fact]
    public async Task Types_narrows_the_report_and_a_folder_without_entries_fails_without_one()
    {
        using var canonical = new TempFolder();
        using var foundry = new TempFolder();
        using var empty = new TempFolder();
        using var output = new TempFolder();
        canonical.Write("phb14.json", GapData.Book(Ours));
        FoundryFixtures.Write(foundry);
        var report = Path.Combine(output.Path, "report.md");

        (await Run("--canonical", canonical.Path, "--foundry", foundry.Path, "--types", "Spell", "--out", report)).Should().Be(0);
        var narrowed = await File.ReadAllTextAsync(report, TestContext.Current.CancellationToken);
        narrowed.Should().Contain("Test Bolt").And.NotContain("Monster");

        File.Delete(report);
        (await Run("--canonical", canonical.Path, "--foundry", empty.Path, "--out", report)).Should().Be(1);
        (await Run("--canonical", canonical.Path, "--foundry", Path.Combine(empty.Path, "gone"), "--out", report)).Should().Be(1);
        File.Exists(report).Should().BeFalse();
    }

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

    private static IEnumerable<string> Snapshot(params string[] folders) =>
        [.. folders.SelectMany(f => Directory.EnumerateFiles(f, "*", SearchOption.AllDirectories))
            .Order(StringComparer.Ordinal)
            .Select(p => p + "\n" + File.ReadAllText(p))];
}