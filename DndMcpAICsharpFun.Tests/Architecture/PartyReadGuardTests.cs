using System.Text.RegularExpressions;

using AwesomeAssertions;

namespace DndMcpAICsharpFun.Tests.Architecture;

/// <summary>Dead and former heroes are not of the party. <c>HeroRepository.GetByCampaignAsync</c> returns them, so what
/// means the party calls <c>GetPartyAsync</c>.</summary>
public sealed partial class PartyReadGuardTests
{
    /// <summary>Who may read every hero, and how often: the campaign page, the Game table's "Hero" tab (it leaves the
    /// former ones out itself) and the end of a fight.</summary>
    private static readonly Dictionary<string, int> Listed = new(StringComparer.Ordinal)
    {
        ["CompanionUI/Components/TableHeroPanel.razor"] = 1,
        ["CompanionUI/Pages/Campaigns/CampaignDetail.razor"] = 1,
        ["Features/Combat/CombatService.cs"] = 1,
    };

    private static readonly string[] Roots = ["CompanionUI", "Features"];

    [Fact]
    public void Only_the_listed_places_read_every_hero_of_a_campaign()
    {
        var repo = TestPaths.RepoFile(".");
        var found = Roots
            .SelectMany(r => Directory.EnumerateFiles(Path.Combine(repo, r), "*", SearchOption.AllDirectories))
            .Where(f => f.EndsWith(".cs", StringComparison.Ordinal) || f.EndsWith(".razor", StringComparison.Ordinal))
            .Select(f => (Path: Path.GetRelativePath(repo, f).Replace(Path.DirectorySeparatorChar, '/'),
                Calls: Calls(File.ReadAllText(f))))
            .Where(f => f.Calls > 0)
            .ToDictionary(f => f.Path, f => f.Calls);

        found.Should().BeEquivalentTo(Listed);
    }

    // The calls on anything the file declares as a HeroRepository; other repositories have the same method name.
    private static int Calls(string text) =>
        Declared().Matches(text).Select(m => m.Groups[1].Value).Distinct()
            .Sum(name => Regex.Count(text, $@"\b{name}\s*\.\s*GetByCampaignAsync\b"));

    [GeneratedRegex(@"\bHeroRepository\??\s+(\w+)")]
    private static partial Regex Declared();
}