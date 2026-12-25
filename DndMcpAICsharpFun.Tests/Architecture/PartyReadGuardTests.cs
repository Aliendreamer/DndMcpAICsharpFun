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
        var files = Roots
            .SelectMany(r => Directory.EnumerateFiles(Path.Combine(repo, r), "*", SearchOption.AllDirectories))
            .Where(f => f.EndsWith(".cs", StringComparison.Ordinal) || f.EndsWith(".razor", StringComparison.Ordinal))
            .Select(f => (Path.GetRelativePath(repo, f).Replace(Path.DirectorySeparatorChar, '/'), File.ReadAllText(f)));

        Found(files).Should().BeEquivalentTo(Listed);
    }

    [Fact]
    public void The_guard_sees_a_conditional_call_and_one_in_another_file_of_the_same_class()
    {
        var found = Found(
        [
            ("a/Conditional.cs", "HeroRepository? heroes; await heroes?.GetByCampaignAsync(1, 2);"),
            ("a/Page.razor", "@inject HeroRepository HeroRepo"),
            ("a/Page.razor.cs", "await HeroRepo.GetByCampaignAsync(1, 2);"),
            ("a/Model.cs", "partial class Model(HeroRepository repo);"),
            ("a/Model.Rests.cs", "await repo.GetByCampaignAsync(1, 2);"),
            ("b/Model.cs", "await repo.GetByCampaignAsync(1, 2); // another class, another repository"),
        ]);

        found.Should().BeEquivalentTo(new Dictionary<string, int>
        {
            ["a/Conditional.cs"] = 1,
            ["a/Page.razor.cs"] = 1,
            ["a/Model.Rests.cs"] = 1,
        });
    }

    // The calls on anything declared as a HeroRepository (other repositories have the same method name). Files of one
    // folder with the same name up to the first dot are one class: code-behind and partial files.
    private static Dictionary<string, int> Found(IEnumerable<(string Path, string Text)> files) =>
        files.GroupBy(f => f.Path[..f.Path.IndexOf('.', f.Path.LastIndexOf('/') + 1)])
            .SelectMany(group =>
            {
                var names = group.SelectMany(f => Declared().Matches(f.Text)).Select(m => m.Groups[1].Value)
                    .Distinct().ToList();
                return group.Select(f => (f.Path, Calls: Calls(f.Text, names)));
            })
            .Where(f => f.Calls > 0)
            .ToDictionary(f => f.Path, f => f.Calls);

    private static int Calls(string text, IEnumerable<string> names) =>
        names.Sum(name => Regex.Count(text, $@"\b{name}\s*\??\s*\.\s*GetByCampaignAsync\b"));

    [GeneratedRegex(@"\bHeroRepository\??\s+(\w+)")]
    private static partial Regex Declared();
}