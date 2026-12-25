using System.Text.RegularExpressions;

using AwesomeAssertions;

namespace DndMcpAICsharpFun.Tests.Architecture;

/// <summary>App wall-clock time comes from the injected <see cref="TimeProvider"/>; direct clock reads are forbidden.</summary>
public sealed class ClockGuardTests
{
    [Fact]
    public void AppCode_HasNoDirectClockReads()
    {
        var scanned = new List<string>();

        ClockGuard.FindDirectClockReads(TestPaths.RepoFile("."), scanned).Should().BeEmpty();

        // Positive control: a wrong root must fail, not pass vacuously with 0 files.
        scanned.Should().Contain("Program.cs");
        scanned.Should().Contain(f => f.StartsWith("Features" + Path.DirectorySeparatorChar, StringComparison.Ordinal));
    }

    [Fact]
    public void Guard_FlagsRazorAndCs_IgnoresComments()
    {
        var root = Path.Combine(Path.GetTempPath(), "clockguard-" + Guid.NewGuid().ToString("N"));
        try
        {
            Write(root, "Features/A.cs", "class A\n{\n    var t = DateTime.UtcNow;\n    // DateTime.UtcNow\n    /// DateTime.Now\n}\n");
            Write(root, "Pages/B.razor", "@{ var t = DateTimeOffset.Now; }\n@* DateTime.Today *@\n");
            Write(root, "Tools/C.cs", "var t = DateTime.UtcNow;\n");
            Write(root, "Features/X/Tools/D.cs", "var t = DateTime.UtcNow;\n");
            Write(root, "Features/X/Y.cs", "var t = TimeProvider.System.GetUtcNow();\n");
            Write(root, "Extensions/ServiceCollectionExtensions.cs", "var t = TimeProvider.System.GetUtcNow();\n");

            ClockGuard.FindDirectClockReads(root).Should().BeEquivalentTo(
                [Path.Combine("Features", "A.cs") + ":3", Path.Combine("Pages", "B.razor") + ":1", Path.Combine("Features", "X", "Tools", "D.cs") + ":1", Path.Combine("Features", "X", "Y.cs") + ":1"]);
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

internal static class ClockGuard
{
    private static readonly string[] RootExcluded = ["Tools", "DndMcpAICsharpFun.Tests"];
    private static readonly string[] AnyDepthExcluded = ["bin", "obj", "node_modules", ".git", ".wt"];
    private static readonly Regex Clock = new(@"\bDate(Time|TimeOffset)\.(UtcNow|Now|Today)\b|\bTimeProvider\.System\b", RegexOptions.Compiled);

    /// <summary>The single place allowed to name <c>TimeProvider.System</c> (the DI registration).</summary>
    private static readonly string AllowedSystemClockFile = Path.Combine("Extensions", "ServiceCollectionExtensions.cs");

    /// <summary>"relative path:line" of every direct clock read in app code (*.cs, *.razor), comments ignored.
    /// When <paramref name="scanned"/> is given, it receives the relative path of every file visited.</summary>
    internal static IReadOnlyList<string> FindDirectClockReads(string repoRoot, List<string>? scanned = null)
    {
        var hits = new List<string>();
        foreach (var file in Directory.EnumerateFiles(repoRoot, "*.*", SearchOption.AllDirectories)
                     .Where(f => f.EndsWith(".cs", StringComparison.Ordinal) || f.EndsWith(".razor", StringComparison.Ordinal)))
        {
            var rel = Path.GetRelativePath(repoRoot, file);
            var segments = rel.Split(Path.DirectorySeparatorChar);
            if (RootExcluded.Contains(segments[0]) || segments.Any(seg => AnyDepthExcluded.Contains(seg))) continue;
            scanned?.Add(rel);
            var allowSystem = rel == AllowedSystemClockFile;
            var lines = File.ReadAllLines(file);
            for (var i = 0; i < lines.Length; i++)
            {
                var t = lines[i].TrimStart();
                if (t.StartsWith("//", StringComparison.Ordinal) || t.StartsWith('*') || t.StartsWith("@*", StringComparison.Ordinal))
                    continue;
                var m = Clock.Match(lines[i]);
                while (m.Success)
                {
                    if (!(allowSystem && m.Value == "TimeProvider.System")) { hits.Add($"{rel}:{i + 1}"); break; }
                    m = m.NextMatch();
                }
            }
        }
        return hits;
    }
}