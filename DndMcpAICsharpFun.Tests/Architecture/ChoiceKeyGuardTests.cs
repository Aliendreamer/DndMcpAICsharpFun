using System.Text.RegularExpressions;

using AwesomeAssertions;

namespace DndMcpAICsharpFun.Tests.Architecture;

/// <summary>The level-up choice keys are stored in saved heroes, so each is written once, in <c>ChoiceKeys</c>.</summary>
public sealed class ChoiceKeyGuardTests
{
    private static readonly string[] Files =
    [
        "Features/LevelUp/LevelUpEngine.cs",
        "Features/LevelUp/HeroLevelUpService.cs",
        "Features/LevelUp/MysticArcanum.cs",
        "CompanionUI/Components/LevelStepPanel.razor",
        "CompanionUI/Components/LevelUpWizard.razor",
        "CompanionUI/Pages/HeroCreate.razor",
    ];

    // A property of the book data may be spelled like a key ("skills"): reading it is not a choice.
    private static readonly Regex Key = new(
        "(?<!TryGetProperty\\()\"(skills|multiclassSkills|multiclassTools|maneuvers|fightingStyle|subclass|asi|epicBoon|"
        + "metamagic|expertise|invocations|weaponMastery|cantrips|spells|mysticArcanum|swapOut|swapIn|hpRoll)\"",
        RegexOptions.Compiled);

    [Fact]
    public void NoChoiceKeyIsWrittenAsText()
    {
        var choices = TestPaths.RepoFile("Features/LevelUp/Choices");
        var files = Files.Select(TestPaths.RepoFile)
            .Concat(Directory.Exists(choices) ? Directory.EnumerateFiles(choices, "*.cs", SearchOption.AllDirectories) : []);

        var found = from file in files
                    from line in File.ReadLines(file).Select((text, i) => (Text: text, Number: i + 1))
                    where !line.Text.TrimStart().StartsWith("//", StringComparison.Ordinal)
                    from Match match in Key.Matches(line.Text)
                    select $"{Path.GetFileName(file)}:{line.Number} {match.Value}";

        found.Should().BeEmpty("use the constants in ChoiceKeys");
    }
}
