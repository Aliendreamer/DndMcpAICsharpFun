using AwesomeAssertions;

namespace DndMcpAICsharpFun.Tests.Architecture;

/// <summary>Campaign writes use <c>CampaignWriter</c>: no new hand-written refusal handling, and the list of old ones only gets shorter.</summary>
public sealed class CampaignWriteGuardTests
{
    /// <summary>Hand-written refusal handling still under <c>Features</c>: file to count. Remove or lower an entry when a file is converted.</summary>
    private static readonly Dictionary<string, int> Listed = new(StringComparer.Ordinal)
    {
        ["Bastions/BastionRepository.cs"] = 3,
        ["Campaigns/CampaignLogRepository.cs"] = 1,
        ["Campaigns/CampaignRepository.cs"] = 3,
        ["Campaigns/HeroAuraRepository.cs"] = 1,
        ["Campaigns/HeroRepository.cs"] = 3,
        ["Campaigns/HeroSpellLoadoutRepository.cs"] = 2,
        ["Campaigns/HistoryRepository.cs"] = 3,
        ["Campaigns/NoteRepository.cs"] = 3,
        ["Combat/CombatRepository.cs"] = 1,
        ["Encounters/EncounterLibraryRepository.cs"] = 5,
    };

    [Fact]
    public void NoNewHandWrittenRefusals() =>
        CampaignWriteGuard.Compare(TestPaths.RepoFile("Features"), Listed).Should().BeEmpty();

    [Fact]
    public void Guard_FlagsANewFile_AndAStaleEntry_AndSkipsTheSharedSteps()
    {
        var root = Path.Combine(Path.GetTempPath(), "writeguard-" + Guid.NewGuid().ToString("N"));
        try
        {
            const string Handled = "catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.InsufficientPrivilege)";
            Write(root, "Maps/MapRepository.cs", $"// {Handled}\n/// {Handled}\n{Handled}\n");
            Write(root, "Maps/Twice.cs", $"{Handled}\n{Handled}\nconst string InsufficientPrivilege = \"42501\";\ntry {{ }} catch {{ }}\n");
            Write(root, "Maps/Done.cs", "class Done;\n");
            Write(root, "Campaigns/Writes/CampaignWriter.cs", $"{Handled}\n");

            CampaignWriteGuard.Compare(root, new Dictionary<string, int> { ["Maps/Twice.cs"] = 2, ["Maps/Done.cs"] = 1 })
                .Should().BeEquivalentTo(
                    "Maps/Done.cs: 0 hand-written refusals, listed 1",
                    "Maps/MapRepository.cs: 1 hand-written refusals, listed 0");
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

internal static class CampaignWriteGuard
{
    private const string SharedSteps = "Campaigns/Writes/";

    /// <summary>One line per file under <paramref name="root"/> (*.cs, comment lines ignored) whose count of lines that
    /// catch an insufficient privilege is not the listed one; empty when the list is exact.</summary>
    internal static IReadOnlyList<string> Compare(string root, IReadOnlyDictionary<string, int> listed)
    {
        var found = Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories)
            .Select(f => (Path: Path.GetRelativePath(root, f).Replace(Path.DirectorySeparatorChar, '/'), File: f))
            .Where(f => !f.Path.StartsWith(SharedSteps, StringComparison.Ordinal))
            .Select(f => (f.Path, Count: Count(f.File)))
            .Where(f => f.Count > 0)
            .ToDictionary(f => f.Path, f => f.Count, StringComparer.Ordinal);

        return found.Keys.Union(listed.Keys, StringComparer.Ordinal)
            .Where(path => found.GetValueOrDefault(path) != listed.GetValueOrDefault(path))
            .Order(StringComparer.Ordinal)
            .Select(path => $"{path}: {found.GetValueOrDefault(path)} hand-written refusals, listed {listed.GetValueOrDefault(path)}")
            .ToList();
    }

    private static int Count(string file) =>
        File.ReadLines(file)
            .Select(line => line.TrimStart())
            .Where(t => !t.StartsWith("//", StringComparison.Ordinal) && !t.StartsWith('*'))
            .Count(t => t.Contains("catch", StringComparison.Ordinal) && t.Contains("InsufficientPrivilege", StringComparison.Ordinal));
}
