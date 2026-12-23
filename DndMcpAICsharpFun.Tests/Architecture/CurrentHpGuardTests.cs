using AwesomeAssertions;

namespace DndMcpAICsharpFun.Tests.Architecture;

/// <summary>A hero's current hit points and used slots live in its state (<c>HeroState</c>); the sheet's fields are only
/// copies written at save time, so no new code may read them.</summary>
public sealed class CurrentHpGuardTests
{
    /// <summary>The files that may name the sheet's fields: the sheet itself, the hero file, the two that write the copy,
    /// and the hero page until the "Now" panel replaces its fields.</summary>
    private static readonly string[] Listed =
    [
        "CompanionUI/Pages/Campaigns/HeroDetail.razor",
        "Domain/CharacterSheet.cs",
        "Features/Campaigns/HeroJson.cs",
        "Features/Campaigns/HeroRepository.cs",
        "Features/LevelUp/HeroCreationService.cs",
    ];

    private static readonly string[] Roots = ["CompanionUI", "Domain", "Features"];

    [Fact]
    public void NoNewReadsOfTheSheetsCurrentValues() =>
        CurrentHpGuard.Compare(TestPaths.RepoFile("."), Roots, Listed).Should().BeEmpty();

    [Fact]
    public void Guard_FlagsANewFile_AndAStaleEntry_AndSkipsComments()
    {
        var root = Path.Combine(Path.GetTempPath(), "hpguard-" + Guid.NewGuid().ToString("N"));
        try
        {
            Write(root, "Features/New.cs", "var hp = sheet.CurrentHitPoints;\n");
            Write(root, "CompanionUI/Card.razor", "@sheet.UsedSpellSlots[0]\n");
            Write(root, "Domain/Quiet.cs", "// CurrentHitPoints\n/// <c>UsedSpellSlots</c>\n");
            Write(root, "Domain/Sheet.cs", "int CurrentHitPoints;\n");

            CurrentHpGuard.Compare(root, Roots, ["Domain/Sheet.cs", "Domain/Gone.cs"]).Should().BeEquivalentTo(
                "CompanionUI/Card.razor: names the sheet's current values and is not listed",
                "Domain/Gone.cs: listed, but names them no more",
                "Features/New.cs: names the sheet's current values and is not listed");
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }
    }

    private static void Write(string root, string rel, string text)
    {
        var path = Path.Combine(root, rel);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text);
    }
}

internal static class CurrentHpGuard
{
    private static readonly string[] Names = ["CurrentHitPoints", "UsedSpellSlots"];

    /// <summary>One line per file under <paramref name="roots"/> (*.cs and *.razor, comment lines ignored) that names a
    /// field without being listed, and per listed file that names none; empty when the list is exact.</summary>
    internal static IReadOnlyList<string> Compare(string repo, IReadOnlyList<string> roots, IReadOnlyList<string> listed)
    {
        var found = roots
            .SelectMany(r => Directory.EnumerateFiles(Path.Combine(repo, r), "*", SearchOption.AllDirectories))
            .Where(f => f.EndsWith(".cs", StringComparison.Ordinal) || f.EndsWith(".razor", StringComparison.Ordinal))
            .Where(NamesAField)
            .Select(f => Path.GetRelativePath(repo, f).Replace(Path.DirectorySeparatorChar, '/'))
            .ToHashSet(StringComparer.Ordinal);

        return found.Except(listed, StringComparer.Ordinal)
            .Select(p => $"{p}: names the sheet's current values and is not listed")
            .Concat(listed.Except(found, StringComparer.Ordinal).Select(p => $"{p}: listed, but names them no more"))
            .Order(StringComparer.Ordinal)
            .ToList();
    }

    private static bool NamesAField(string file) =>
        File.ReadLines(file)
            .Select(line => line.TrimStart())
            .Where(t => !t.StartsWith("//", StringComparison.Ordinal) && !t.StartsWith('*'))
            .Any(t => Names.Any(n => t.Contains(n, StringComparison.Ordinal)));
}
