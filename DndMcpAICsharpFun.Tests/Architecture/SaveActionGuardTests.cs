using System.Text.RegularExpressions;

using AwesomeAssertions;

namespace DndMcpAICsharpFun.Tests.Architecture;

/// <summary>Buttons that save use <c>UiAction</c>: no new hand-written busy flag, and the list of old ones only gets shorter.</summary>
public sealed class SaveActionGuardTests
{
    /// <summary>Hand-written locks still in <c>CompanionUI</c>: file to count. Remove or lower an entry when a file is converted.</summary>
    private static readonly Dictionary<string, int> Listed = new(StringComparer.Ordinal)
    {
        ["Components/AuraPanel.razor"] = 1,
        ["Components/BuildLinkPanel.razor"] = 2,
        ["Components/CampaignEncountersPanel.razor"] = 1,
        ["Components/DiceBox.razor"] = 1,
        ["Components/EncounterLibraryPanel.razor"] = 1,
        ["Components/EncounterPanel.razor"] = 1,
        ["Components/EncounterSaveBar.razor"] = 1,
        ["Components/InitiativeTracker.razor"] = 2,
        ["Components/LevelUpWizard.razor"] = 5,
        ["Components/PlayerFightPanel.razor"] = 1,
        ["Components/SpellLoadoutsPanel.razor"] = 1,
        ["Pages/Admin/AdminEval.razor"] = 3,
        ["Pages/Admin/AdminUsers.razor"] = 1,
        ["Pages/Bastions/BastionDetail.razor"] = 3,
        ["Pages/Bastions/BastionTurnsTab.razor"] = 3,
        ["Pages/Bastions/Bastions.razor"] = 2, // one of them is not a save: "New Bastion" opens a form
        ["Pages/Builds.razor"] = 2,
        ["Pages/Campaigns/CampaignDetail.razor"] = 1,
        ["Pages/Campaigns/Campaigns.razor"] = 1,
        ["Pages/Campaigns/HeroDetail.razor"] = 5,
        ["Pages/Campaigns/HistoryTab.razor"] = 4,
        ["Pages/HeroCreate.razor"] = 1,
        ["Pages/McpAccess.razor"] = 1,
        ["Pages/Review/Review.razor"] = 1,
    };

    [Fact]
    public void NoNewHandWrittenLocks() =>
        SaveActionGuard.Compare(TestPaths.RepoFile("CompanionUI"), Listed).Should().BeEmpty();

    [Fact]
    public void Guard_FlagsANewFile_AndAStaleEntry()
    {
        var root = Path.Combine(Path.GetTempPath(), "saveguard-" + Guid.NewGuid().ToString("N"));
        try
        {
            Write(root, "Components/New.razor", "@code {\n    // _busy = true;\n    void Go() => _busy = true;\n}\n");
            Write(root, "Pages/Twice.cs", "class A\n{\n    void Go() { _saving = true; _reviewing=true; }\n    bool x_busy = true;\n}\n");
            Write(root, "Pages/Done.razor", "@code { private bool _busy; }\n");

            SaveActionGuard.Compare(root, new Dictionary<string, int> { ["Pages/Twice.cs"] = 2, ["Pages/Done.razor"] = 1 })
                .Should().BeEquivalentTo(
                    "Components/New.razor: 1 hand-written locks, listed 0",
                    "Pages/Done.razor: 0 hand-written locks, listed 1");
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

internal static class SaveActionGuard
{
    private static readonly Regex Lock = new(@"(?<![A-Za-z0-9_])_(busy|saving|creating|reviewing)\s*=\s*true", RegexOptions.Compiled);

    /// <summary>One line per file under <paramref name="root"/> (*.cs, *.razor, comment lines ignored) whose count of
    /// hand-written locks is not the listed one; empty when the list is exact.</summary>
    internal static IReadOnlyList<string> Compare(string root, IReadOnlyDictionary<string, int> listed)
    {
        var found = Directory.EnumerateFiles(root, "*.*", SearchOption.AllDirectories)
            .Where(f => f.EndsWith(".cs", StringComparison.Ordinal) || f.EndsWith(".razor", StringComparison.Ordinal))
            .Select(f => (Path: Path.GetRelativePath(root, f).Replace(Path.DirectorySeparatorChar, '/'), Count: Count(f)))
            .Where(f => f.Count > 0)
            .ToDictionary(f => f.Path, f => f.Count, StringComparer.Ordinal);

        return found.Keys.Union(listed.Keys, StringComparer.Ordinal)
            .Where(path => found.GetValueOrDefault(path) != listed.GetValueOrDefault(path))
            .Order(StringComparer.Ordinal)
            .Select(path => $"{path}: {found.GetValueOrDefault(path)} hand-written locks, listed {listed.GetValueOrDefault(path)}")
            .ToList();
    }

    private static int Count(string file) =>
        File.ReadLines(file)
            .Select(line => line.TrimStart())
            .Where(t => !t.StartsWith("//", StringComparison.Ordinal) && !t.StartsWith('*') && !t.StartsWith("@*", StringComparison.Ordinal))
            .Sum(t => Lock.Count(t));
}
