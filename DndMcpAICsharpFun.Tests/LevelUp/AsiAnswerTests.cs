using AwesomeAssertions;
using AwesomeAssertions.Execution;

using DndMcpAICsharpFun.Features.CharacterAdvice;
using DndMcpAICsharpFun.Features.LevelUp;

namespace DndMcpAICsharpFun.Tests.LevelUp;

/// <summary>The abilities picked at a level-up, from the fields on the page to the answer the hero keeps.</summary>
public sealed class AsiAnswerTests
{
    private static readonly IReadOnlyDictionary<string, int> None = new Dictionary<string, int>();

    private static readonly CitedOption[] Options =
    [
        new("a", "Alert", "PHB"),
        new("r", "Resilient", "PHB", Abilities: [new(None, ["STR", "CON", "WIS"], 1)]),
        new("t", "Twofold", "PHB", Abilities: [new(None, ["STR", "DEX", "CON"], 1, 2)]),
        new("e", "Either", "PHB", Abilities: [new(new Dictionary<string, int> { ["STR"] = 1 }, [], 1), new(None, ["INT", "WIS"], 2)]),
    ];

    [Fact]
    public void An_answer_stands_only_when_every_pick_is_made()
    {
        (string Key, AsiFields Fields, string? Answer)[] rows =
        [
            (ChoiceKeys.Asi, new(AsiValue.ModeAbilities2, First: "CHA"), "CHA+2"),
            (ChoiceKeys.Asi, new(AsiValue.ModeAbilities2), null),
            (ChoiceKeys.Asi, new(AsiValue.ModeAbilities11, "CHA", "CON"), "CHA+1,CON+1"),
            (ChoiceKeys.Asi, new(AsiValue.ModeAbilities11, "CHA"), null),
            (ChoiceKeys.Asi, new(AsiValue.ModeAbilities11, "CHA", "CHA"), null),
            (ChoiceKeys.Asi, new(AsiValue.ModeFeat), null),
            (ChoiceKeys.Asi, new(AsiValue.ModeFeat, Feat: " Alert "), "feat:Alert"),
            (ChoiceKeys.Asi, new(AsiValue.ModeFeat, Feat: "Homebrew", FeatAbility: "DEX"), "feat:Homebrew|DEX+1"),
            (ChoiceKeys.Asi, new(AsiValue.ModeFeat, Feat: "Resilient"), null),
            (ChoiceKeys.Asi, new(AsiValue.ModeFeat, Feat: "resilient", Picks: ["CON"]), "feat:resilient|CON+1"),
            (ChoiceKeys.Asi, new(AsiValue.ModeFeat, Feat: "Resilient", Picks: ["INT"]), null),
            (ChoiceKeys.Asi, new(AsiValue.ModeFeat, Feat: "Twofold", Picks: ["STR", ""]), null),
            (ChoiceKeys.Asi, new(AsiValue.ModeFeat, Feat: "Twofold", Picks: ["STR", "STR"]), null),
            (ChoiceKeys.Asi, new(AsiValue.ModeFeat, Feat: "Twofold", Picks: ["STR", "CON"]), "feat:Twofold|STR+1,CON+1"),
            (ChoiceKeys.Asi, new(AsiValue.ModeFeat, Feat: "Either"), "feat:Either|#1:"),
            (ChoiceKeys.Asi, new(AsiValue.ModeFeat, Feat: "Either", Alternative: 2), null),
            (ChoiceKeys.Asi, new(AsiValue.ModeFeat, Feat: "Either", Alternative: 2, Picks: ["WIS"]), "feat:Either|#2:WIS+2"),
            (ChoiceKeys.EpicBoon, new(AsiValue.ModeFeat, Feat: "Resilient", Picks: ["CON"]), "Resilient|CON+1"),
        ];

        using var _ = new AssertionScope();
        foreach (var (key, fields, answer) in rows)
            AsiAnswer.Of(key, fields, Options).Should().Be(answer, $"{key}: {fields}, {string.Join('/', fields.Picks ?? [])}");
    }
}