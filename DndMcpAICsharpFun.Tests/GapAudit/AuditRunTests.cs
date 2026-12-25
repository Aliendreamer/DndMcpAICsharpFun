using AwesomeAssertions;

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

    private static Task<int> Run(params string[] args) =>
        Tools.GapAudit.Program.RunAsync(args, TextWriter.Null, TestContext.Current.CancellationToken);

    private static IEnumerable<string> Snapshot(params string[] folders) =>
        [.. folders.SelectMany(f => Directory.EnumerateFiles(f, "*", SearchOption.AllDirectories))
            .Order(StringComparer.Ordinal)
            .Select(p => p + "\n" + File.ReadAllText(p))];
}